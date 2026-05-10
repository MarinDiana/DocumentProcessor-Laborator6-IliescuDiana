using DocumentProcessor.Core.Adapter;
using DocumentProcessor.Core.Interfaces;
using DocumentProcessor.Core.Parsers;

namespace DocumentProcessor.Tests
{
    public class AdapterTests
    {
        [Fact]
        public void JsonDocumentParser_Parse_ReturnsJsonDocument()
        {
            IDocumentParser parser = new JsonDocumentParser();

            var document = parser.Parse("{ 'title': 'Test JSON' }");

            Assert.Equal("Document JSON", document.Title);
            Assert.Equal("{ 'title': 'Test JSON' }", document.Content);
            Assert.Equal("JSON", document.Format);
        }

        [Fact]
        public void XmlParserAdapter_Parse_ReturnsXmlDocument()
        {
            LegacyXmlParser legacyXmlParser = new LegacyXmlParser();
            IDocumentParser parser = new XmlParserAdapter(legacyXmlParser);

            var document = parser.Parse("<document><title>Test XML</title></document>");

            Assert.Equal("Titlu XML Legacy", document.Title);
            Assert.Equal("<document><title>Test XML</title></document>", document.Content);
            Assert.Equal("XML", document.Format);
        }
    }
}