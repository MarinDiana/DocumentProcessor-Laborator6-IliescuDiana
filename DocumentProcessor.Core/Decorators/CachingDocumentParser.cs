using DocumentProcessor.Core.Interfaces;
using DocumentProcessor.Core.Models;

namespace DocumentProcessor.Core.Decorators
{
    public class CachingDocumentParser : DocumentParserDecorator
    {
        private readonly Dictionary<string, Document> _cache;

        public CachingDocumentParser(IDocumentParser inner) : base(inner)
        {
            _cache = new Dictionary<string, Document>();
        }

        public override Document Parse(string content)
        {
            if (_cache.ContainsKey(content))
            {
                Console.WriteLine("Document preluat din cache.");

                return _cache[content];
            }

            Console.WriteLine("Document adaugat in cache.");

            Document document = base.Parse(content);

            _cache[content] = document;

            return document;
        }
    }
}