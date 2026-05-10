using DocumentProcessor.Core.Interfaces;
using DocumentProcessor.Core.Models;

namespace DocumentProcessor.Core.Decorators
{
    public abstract class DocumentParserDecorator : IDocumentParser
    {
        protected readonly IDocumentParser _inner;

        protected DocumentParserDecorator(IDocumentParser inner)
        {
            _inner = inner;
        }

        public virtual Document Parse(string content)
        {
            return _inner.Parse(content);
        }
    }
}