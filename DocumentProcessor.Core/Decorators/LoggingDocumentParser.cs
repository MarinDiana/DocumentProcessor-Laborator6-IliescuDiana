using DocumentProcessor.Core.Interfaces;
using DocumentProcessor.Core.Models;

namespace DocumentProcessor.Core.Decorators
{
    public class LoggingDocumentParser : DocumentParserDecorator
    {
        public LoggingDocumentParser(IDocumentParser inner) : base(inner)
        {
        }

        public override Document Parse(string content)
        {
            Console.WriteLine("Start parsare document...");

            Document document = base.Parse(content);

            Console.WriteLine("End parsare document.");
            Console.WriteLine("Dimensiune document: " + document.Content.Length + " caractere");

            return document;
        }
    }
}