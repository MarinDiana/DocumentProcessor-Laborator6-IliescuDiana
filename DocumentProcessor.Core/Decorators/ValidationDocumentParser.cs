using DocumentProcessor.Core.Interfaces;
using DocumentProcessor.Core.Models;

namespace DocumentProcessor.Core.Decorators
{
    public class ValidationDocumentParser : DocumentParserDecorator
    {
        public ValidationDocumentParser(IDocumentParser inner) : base(inner)
        {
        }

        public override Document Parse(string content)
        {
            Document document = base.Parse(content);

            if (string.IsNullOrWhiteSpace(document.Title))
            {
                throw new Exception("Titlul documentului este invalid.");
            }

            if (document.Content.Length < 10)
            {
                throw new Exception("Continutul documentului este prea scurt.");
            }

            return document;
        }
    }
}