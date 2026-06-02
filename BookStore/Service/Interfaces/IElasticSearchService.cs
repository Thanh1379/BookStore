using BookStore.Models.Wrappers;

namespace BookStore.Service.Interfaces
{
    public interface IElasticSearchService<TDocument> where TDocument : class
    {
        Task<bool> IndexDocumentAsync(TDocument document);
        Task<bool> IndexDocumentsBulkAsync(IEnumerable<TDocument> documents);
        Task<bool> UpdateDocumentAsync(string id, TDocument document);
        Task<bool> DeleteDocumentAsync(string id);
        Task<PagedResult<TDocument>> SearchAsync(string keyword, int pageIndex, int pageSize, string[] searchFields);
        Task<PagedResult<TDocument>> SearchAdvancedAsync(string? keyword, string[]? searchFields, Dictionary<string, object>? termFilters, string? sortField, bool sortDescending, int pageIndex, int pageSize);
        Task<List<TDocument>> GetRelatedDocumentsAsync(string fieldName, List<string> values, string excludeIdField, string excludeIdValue, int top = 5);
    }
}
