using DocumentProcessor.Core.Interfaces;
using DocumentProcessor.Core.Models;

namespace DocumentProcessor.Core.Parsers
{
    public class JsonDocumentParser : IDocumentParser
    {
        public Document Parse(string content)
        {
            return new Document(
                "Document JSON",
                content,
                "JSON"
            );
        }
    }
}