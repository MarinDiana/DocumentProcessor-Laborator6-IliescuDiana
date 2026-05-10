namespace DocumentProcessor.Core.Models
{
    public class Document
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public string Format { get; set; }

        public Document(string title, string content, string format)
        {
            Title = title;
            Content = content;
            Format = format;
        }
    }
}