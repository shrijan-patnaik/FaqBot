namespace Faqbot.Models
{
    public class FaqDocument
    {
        public string id { get; set; } = string.Empty;
        public string content { get; set; } = string.Empty;
        public float[] contentVector { get; set; }  = [];
    }
}