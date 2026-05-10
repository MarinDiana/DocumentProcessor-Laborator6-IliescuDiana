using DocumentProcessor.Core.Models;

namespace DocumentProcessor.Core.Adapter
{
    public class LegacyXmlParser
    {
        public LegacyDocument ParseXml(string xmlContent)
        {
            return new LegacyDocument(
                "Titlu XML Legacy",
                xmlContent
            );
        }
    }
}