using BookStore.Service.DTO;
using Elastic.Clients.Elasticsearch;
using Microsoft.Extensions.Logging;

namespace BookStore.Data
{
    public class BookIndexInitializer : IElasticSearchIndexInitializer
    {
        private readonly ElasticsearchClient _client;
        private readonly ILogger<BookIndexInitializer> _logger;

        public BookIndexInitializer(ElasticsearchClient client, ILogger<BookIndexInitializer> logger)
        {
            _client = client;
            _logger = logger;
        }

        public async Task InitializeAsync()
        {
            try
            {
                var indexExistsResponse = await _client.Indices.ExistsAsync("books");
                
                if (!indexExistsResponse.Exists)
                {
                    _logger.LogInformation("Elasticsearch index 'books' does not exist. Creating new index...");
                    var createIndexResponse = await _client.Indices.CreateAsync("books", c => c
                        .Mappings(m => m
                            .Properties<BookSearchDTO>(p => p
                                .Keyword(k => k.Id)
                                .Text(t => t.Title)
                                .Text(t => t.Description)
                                .Keyword(k => k.CategoryNames)
                                .Keyword(k => k.CategoryIds)
                                .Boolean(b => b.Trending)
                                .DoubleNumber(d => d.NewPrice)
                                .Keyword(k => k.CoverImage)
                            )
                        )
                    );
                    if (createIndexResponse.IsValidResponse)
                    {
                        _logger.LogInformation("Elasticsearch index 'books' created successfully.");
                    }
                    else
                    {
                        _logger.LogError("Failed to create Elasticsearch index 'books': {Error}", createIndexResponse.DebugInformation);
                    }
                }
                else
                {
                    _logger.LogInformation("Elasticsearch index 'books' already exists. Skipping creation.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while initializing Elasticsearch index 'books'.");
            }
        }
    }
}
