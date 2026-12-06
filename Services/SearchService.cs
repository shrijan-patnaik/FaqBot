using Azure;
using Azure.Search.Documents;
using Azure.Search.Documents.Models;
using Faqbot.Models;

namespace Faqbot.Services
{
    public class SearchService
    {
       private readonly SearchClient _client;

       public SearchService(string endpoint, string indexName, string apiKey)
       {
            _client = new SearchClient(new Uri(endpoint), indexName, new AzureKeyCredential(apiKey));
       }

       public  async Task UploadAsync<T>(IEnumerable<T> documents)
        {
            await _client.UploadDocumentsAsync(documents);
        }

        public async Task<bool> IndexHasDocumentsAsync()
        {
           var results = await _client.SearchAsync<SearchDocument>("*"); 
           await foreach (var result in results.Value.GetResultsAsync())
           {
                return true; // If we get at least one result, the index has documents
           }
           return false; // No results found, the index is empty
        }

        public async Task<List<string>> SearchAsync(float[] questionVector)
        {
            var options = new SearchOptions();

            options.VectorSearch = new ()
            {
                Queries =
                {
                    new VectorizedQuery(questionVector)
                    {
                        KNearestNeighborsCount = 3,
                        Fields = { "contentVector" }
                    }
                }
            };

            var response = await _client.SearchAsync<FaqDocument>(null, options);

            var results = new List<string>();

            await foreach (var result in response.Value.GetResultsAsync())
            {
                results.Add(result.Document.content);
            }

            return results; 
        }
    }
}