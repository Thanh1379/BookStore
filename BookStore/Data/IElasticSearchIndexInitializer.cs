namespace BookStore.Data
{
    public interface IElasticSearchIndexInitializer
    {
        Task InitializeAsync();
    }
}
