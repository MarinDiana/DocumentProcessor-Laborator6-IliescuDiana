using DocumentProcessor.Core.Decorators;
using DocumentProcessor.Core.Interfaces;
using DocumentProcessor.Core.Parsers;

namespace DocumentProcessor.Tests
{
    public class DecoratorTests
    {
        [Fact]
        public void LoggingDecorator_ReturnsDocument()
        {
            IDocumentParser parser =
                new LoggingDocumentParser(
                    new JsonDocumentParser()
                );

            var document = parser.Parse("{ 'title': 'Test' }");

            Assert.NotNull(document);
            Assert.Equal("JSON", document.Format);
        }

        [Fact]
        public void ValidationDecorator_ThrowsException_WhenContentTooShort()
        {
            IDocumentParser parser =
                new ValidationDocumentParser(
                    new JsonDocumentParser()
                );

            Assert.Throws<Exception>(() =>
            {
                parser.Parse("mic");
            });
        }

        [Fact]
        public void CachingDecorator_ReturnsCachedDocument()
        {
            IDocumentParser parser =
                new CachingDocumentParser(
                    new JsonDocumentParser()
                );

            var document1 = parser.Parse("{ 'title': 'Cache Test' }");
            var document2 = parser.Parse("{ 'title': 'Cache Test' }");

            Assert.Equal(document1.Content, document2.Content);
        }
    }
}