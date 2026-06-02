using BookStore.Models.Wrappers;
using BookStore.Service.Interfaces;
using Elastic.Clients.Elasticsearch;
using Elastic.Clients.Elasticsearch.Core.Bulk;
using Microsoft.Extensions.Logging;

namespace BookStore.Service.Implementations
{
    public class ElasticSearchService<TDocument> : IElasticSearchService<TDocument> where TDocument : class
    {
        private readonly ElasticsearchClient _client;
        private readonly ILogger<ElasticSearchService<TDocument>> _logger;

        public ElasticSearchService(ElasticsearchClient client, ILogger<ElasticSearchService<TDocument>> logger)
        {
            _client = client;
            _logger = logger;
        }

        public async Task<bool> IndexDocumentAsync(TDocument document)
        {
            try
            {
                var response = await _client.IndexAsync(document);
                if (!response.IsValidResponse)
                {
                    _logger.LogError("Failed to index document: {Error}", response.DebugInformation);
                }
                return response.IsValidResponse;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception while indexing document");
                return false;
            }
        }

        public async Task<bool> IndexDocumentsBulkAsync(IEnumerable<TDocument> documents)
        {
            if (documents == null || !documents.Any()) return true;

            try
            {
                var response = await _client.BulkAsync(b => b.IndexMany(documents));
                if (!response.IsValidResponse)
                {
                    _logger.LogError("Failed to bulk index documents: {Error}", response.DebugInformation);
                }
                return response.IsValidResponse;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception while bulk indexing documents");
                return false;
            }
        }

        public async Task<bool> UpdateDocumentAsync(string id, TDocument document)
        {
            try
            {
                var request = new Elastic.Clients.Elasticsearch.UpdateRequest<TDocument, TDocument>(typeof(TDocument), id)
                {
                    Doc = document
                };
                var response = await _client.UpdateAsync(request);
                if (!response.IsValidResponse)
                {
                    _logger.LogError("Failed to update document {Id}: {Error}", id, response.DebugInformation);
                }
                return response.IsValidResponse;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception while updating document {Id}", id);
                return false;
            }
        }

        public async Task<bool> DeleteDocumentAsync(string id)
        {
            try
            {
                var response = await _client.DeleteAsync<TDocument>(id);
                if (!response.IsValidResponse)
                {
                    _logger.LogError("Failed to delete document {Id}: {Error}", id, response.DebugInformation);
                }
                return response.IsValidResponse;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception while deleting document {Id}", id);
                return false;
            }
        }

        public async Task<PagedResult<TDocument>> SearchAsync(string keyword, int pageIndex, int pageSize, string[] searchFields)
        {
            try
            {
                var response = await _client.SearchAsync<TDocument>(s => s
                    .From((pageIndex - 1) * pageSize)
                    .Size(pageSize)
                    .Query(q => q
                        .MultiMatch(m => m
                            .Query(keyword)
                            .Fields(searchFields)
                            .Fuzziness(new Elastic.Clients.Elasticsearch.Fuzziness("AUTO"))
                        )
                    )
                );

                if (!response.IsValidResponse)
                {
                    _logger.LogError("Failed to search documents: {Error}", response.DebugInformation);
                    return new PagedResult<TDocument>(new List<TDocument>(), 0, pageIndex, pageSize);
                }

                var totalCount = (int)response.Total;
                var documents = response.Documents.ToList();

                return new PagedResult<TDocument>(documents, totalCount, pageIndex, pageSize);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception while searching documents with keyword {Keyword}", keyword);
                return new PagedResult<TDocument>(new List<TDocument>(), 0, pageIndex, pageSize);
            }
        }

        public async Task<PagedResult<TDocument>> SearchAdvancedAsync(
            string? keyword, 
            string[]? searchFields, 
            Dictionary<string, object>? termFilters, 
            string? sortField, 
            bool sortDescending, 
            int pageIndex, 
            int pageSize)
        {
            try
            {
                var response = await _client.SearchAsync<TDocument>(s =>
                {
                    s.From((pageIndex - 1) * pageSize)
                     .Size(pageSize);

                    s.Query(q => q.Bool(b =>
                    {
                        var mustQueries = new List<Action<Elastic.Clients.Elasticsearch.QueryDsl.QueryDescriptor<TDocument>>>();
                        var filterQueries = new List<Action<Elastic.Clients.Elasticsearch.QueryDsl.QueryDescriptor<TDocument>>>();

                        if (!string.IsNullOrWhiteSpace(keyword) && searchFields != null && searchFields.Any())
                        {
                            mustQueries.Add(mq => mq.MultiMatch(m => m
                                .Query(keyword)
                                .Fields(searchFields)
                                .Fuzziness(new Elastic.Clients.Elasticsearch.Fuzziness("AUTO"))
                            ));
                        }
                        else
                        {
                            mustQueries.Add(mq => mq.MatchAll(m => { }));
                        }

                        if (termFilters != null && termFilters.Any())
                        {
                            foreach (var filter in termFilters)
                            {
                                if (filter.Value is bool boolValue)
                                {
                                    filterQueries.Add(fq => fq.Term(t => t
                                        .Field(filter.Key!)
                                        .Value(Elastic.Clients.Elasticsearch.FieldValue.Boolean(boolValue))
                                    ));
                                }
                                else
                                {
                                    filterQueries.Add(fq => fq.Term(t => t
                                        .Field(filter.Key!)
                                        .Value(Elastic.Clients.Elasticsearch.FieldValue.String(filter.Value.ToString() ?? ""))
                                    ));
                                }
                            }
                        }

                        b.Must(mustQueries.ToArray());
                        
                        if (filterQueries.Any())
                        {
                            b.Filter(filterQueries.ToArray());
                        }
                    }));

                    if (!string.IsNullOrWhiteSpace(sortField))
                    {
                        s.Sort(so => so.Field(sortField!, new Elastic.Clients.Elasticsearch.FieldSort { Order = sortDescending ? Elastic.Clients.Elasticsearch.SortOrder.Desc : Elastic.Clients.Elasticsearch.SortOrder.Asc }));
                    }

                });

                if (!response.IsValidResponse)
                {
                    _logger.LogError("Failed to search documents advanced: {Error}", response.DebugInformation);
                    return new PagedResult<TDocument>(new List<TDocument>(), 0, pageIndex, pageSize);
                }

                var totalCount = (int)response.Total;
                var documents = response.Documents.ToList();

                return new PagedResult<TDocument>(documents, totalCount, pageIndex, pageSize);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception while searching advanced");
                return new PagedResult<TDocument>(new List<TDocument>(), 0, pageIndex, pageSize);
            }
        }

        public async Task<List<TDocument>> GetRelatedDocumentsAsync(string fieldName, List<string> values, string excludeIdField, string excludeIdValue, int top = 5)
        {
            if (values == null || !values.Any())
            {
                return new List<TDocument>();
            }

            try
            {
                var shouldClauses = values.Select(v => new Action<Elastic.Clients.Elasticsearch.QueryDsl.QueryDescriptor<TDocument>>(q => q
                    .Match(m => m
                        .Field(fieldName!)
                        .Query(v)
                    )
                )).ToArray();

                var response = await _client.SearchAsync<TDocument>(s => s
                    .Size(top)
                    .Query(q => q
                        .Bool(b => b
                            .Should(shouldClauses)
                            .MinimumShouldMatch(1)
                            .MustNot(mn => mn
                                .Match(m => m
                                    .Field(excludeIdField!)
                                    .Query(excludeIdValue)
                                )
                            )
                        )
                    )
                );

                if (!response.IsValidResponse)
                {
                    _logger.LogError("Failed to get related documents: {Error}", response.DebugInformation);
                    return new List<TDocument>();
                }

                return response.Documents.ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception while getting related documents for field {FieldName}", fieldName);
                return new List<TDocument>();
            }
        }
    }
}
