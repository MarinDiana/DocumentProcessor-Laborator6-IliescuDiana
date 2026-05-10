namespace DocumentProcessor.Core.Models
{
    public class LegacyDocument
    {
        public string XmlTitle { get; set; }
        public string XmlBody { get; set; }

        public LegacyDocument(string xmlTitle, string xmlBody)
        {
            XmlTitle = xmlTitle;
            XmlBody = xmlBody;
        }
    }
}