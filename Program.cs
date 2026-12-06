using Microsoft.Extensions.Configuration;
using Faqbot.Services;
using Faqbot.Models;

var config = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    .Build();

string openAiEndpoint = config["AzureOpenAi:Endpoint"]!;
string openAiApiKey = config["AzureOpenAi:ApiKey"]!;
string embeddingDeployment = config["AzureOpenAi:EmbeddingDeployment"]!;
string searchEndpoint = config["AzureSearch:Endpoint"]!;
string searchKey = config["AzureSearch:ApiKey"]!;
string indexName = config["AzureSearch:IndexName"]!;
string chatDeployment = config["AzureOpenAi:ChatDeployment"]!;

Console.WriteLine("Enter the text to be chunked and embedded:");

string text = File.ReadAllText("Documents/ApplicationGuid.txt");

var chunks = TextChunker.SplitTextIntoChunks(text, 10);

Console.WriteLine($"Text has been split into {chunks.Count} chunks.");

var embeddingService = new EmbeddingService(openAiEndpoint, openAiApiKey, embeddingDeployment);

var searchService = new SearchService(searchEndpoint, indexName, searchKey);

var documents = new List<FaqDocument>(); 

foreach (var chunk in chunks)
{
    Console.WriteLine("generatinh cHunk");

    var vector = await embeddingService.CreateEmbeddingAsync(chunk);

    documents.Add(new FaqDocument
    {
        id = Guid.NewGuid().ToString(),
        content = chunk,
        contentVector = vector
    });
}

bool documentsExist = await searchService.IndexHasDocumentsAsync();
Console.WriteLine($"Uploading {documents.Count} documents to Azure Search...");

if(!documentsExist)
{
    await searchService.UploadAsync(documents);
}
else
{
    Console.WriteLine("Index already has documents. Skipping upload.");
}

Console.WriteLine("Documents uploaded successfully.");

var chatService = new ChatService(openAiEndpoint, openAiApiKey, chatDeployment);
while(true)
{
    Console.WriteLine();
    Console.Write("You: ");

    var question = Console.ReadLine();

    if(string.IsNullOrWhiteSpace(question))
    {
       continue;
    }

    if(question.Equals("exit", StringComparison.OrdinalIgnoreCase))
    {
        break;
    }

    var questionVector = await embeddingService.CreateEmbeddingAsync(question);
    
    var chunksFound = await searchService.SearchAsync(questionVector);

    string context = string.Join("\n", chunksFound);

    var answer = await chatService.AskAsync(context, question);

    Console.WriteLine();
    Console.WriteLine($"Bot: {answer}");
}

