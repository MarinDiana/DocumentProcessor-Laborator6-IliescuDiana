using DocumentProcessor.Core.Interfaces;
using DocumentProcessor.Core.Models;

namespace DocumentProcessor.Core.Adapter
{
    public class XmlParserAdapter : IDocumentParser
    {
        private readonly LegacyXmlParser _legacyXmlParser;

        public XmlParserAdapter(LegacyXmlParser legacyXmlParser)
        {
            _legacyXmlParser = legacyXmlParser;
        }

        public Document Parse(string content)
        {
            LegacyDocument legacyDocument = _legacyXmlParser.ParseXml(content);

            return new Document(
                legacyDocument.XmlTitle,
                legacyDocument.XmlBody,
                "XML"
            );
        }
    }
}