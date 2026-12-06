using Azure;
using Azure.AI.OpenAI;
using OpenAI.Chat;

namespace Faqbot.Services
{
    public class ChatService
    {
        private readonly ChatClient _chatClient;

        public ChatService(string endpoint, string apiKey, string deploymentName)
        {
            
            var client = new AzureOpenAIClient(new Uri(endpoint), new AzureKeyCredential(apiKey));
            _chatClient = client.GetChatClient(deploymentName);
        }

        public async Task<string> AskAsync(string context, string question)
        {
            var messages = new List<ChatMessage>
            {
               new SystemChatMessage( """You are a helpful assistant that provides answers based on the provided context. If the answer is not in the context, respond with "I don't know."""),
                new UserChatMessage($"""Context: {context} Question: {question}""")
            };

            var response = await _chatClient.CompleteChatAsync(messages);

            return response.Value.Content[0].Text;
            
        }
    }
}