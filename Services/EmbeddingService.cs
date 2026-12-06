using System.ClientModel;
using Microsoft.Extensions.Options;
using OpenAI;
using OpenAI.Embeddings;
using Azure;
using Azure.AI.OpenAI;


namespace Faqbot.Services
{
    public class EmbeddingService
    {
      private readonly EmbeddingClient _embeddingclient;

      public EmbeddingService(string endpoint,string apikey, string deployment)
      {
        
        var azureClient = new AzureOpenAIClient(
            new Uri(endpoint),
            new AzureKeyCredential(apikey)
        );

        _embeddingclient = azureClient.GetEmbeddingClient(deployment);
      }

      public async Task<float[]> CreateEmbeddingAsync(string text)
      {
        
        OpenAIEmbedding embedding = await _embeddingclient.GenerateEmbeddingAsync(text);

        return embedding.ToFloats().ToArray();
      }
    }    
}