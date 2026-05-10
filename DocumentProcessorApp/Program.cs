using DocumentProcessor.Core.Adapter;
using DocumentProcessor.Core.Interfaces;
using DocumentProcessor.Core.Parsers;
using DocumentProcessor.Core.Decorators;
using DocumentProcessor.Core.Facade;

namespace DocumentProcessor.App
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IDocumentParser jsonParser = new JsonDocumentParser();

            var jsonDocument = jsonParser.Parse("{ 'title': 'Test JSON' }");

            Console.WriteLine("*** JSON Parser ***");
            Console.WriteLine("Titlu: " + jsonDocument.Title);
            Console.WriteLine("Continut: " + jsonDocument.Content);
            Console.WriteLine("Format: " + jsonDocument.Format);

            Console.WriteLine();

            LegacyXmlParser legacyXmlParser = new LegacyXmlParser();
            IDocumentParser xmlParser = new XmlParserAdapter(legacyXmlParser);

            var xmlDocument = xmlParser.Parse("<document><title>Test XML</title></document>");

            Console.WriteLine("*** XML Parser prin Adapter ***");
            Console.WriteLine("Titlu: " + xmlDocument.Title);
            Console.WriteLine("Continut: " + xmlDocument.Content);
            Console.WriteLine("Format: " + xmlDocument.Format);

            Console.WriteLine();
            Console.WriteLine("*** Decorator Parser ***");

            IDocumentParser parserDecorat =
                new LoggingDocumentParser(
                    new ValidationDocumentParser(
                        new CachingDocumentParser(
                            new JsonDocumentParser()
                        )
                    )
                );

            var documentDecorat = parserDecorat.Parse("{ 'title': 'Test Decorator' }");

            Console.WriteLine("Titlu: " + documentDecorat.Title);
            Console.WriteLine("Continut: " + documentDecorat.Content);
            Console.WriteLine("Format: " + documentDecorat.Format);

            Console.WriteLine();
            Console.WriteLine("*** A doua parsare pentru cache ***");

            parserDecorat.Parse("{ 'title': 'Test Decorator' }");

            Console.WriteLine();
            Console.WriteLine("*** Facade Processing ***");

            File.WriteAllText("test.json", "{ 'title': 'Facade Test Document' }");

            DocumentProcessingFacade facade = new DocumentProcessingFacade();

            var result = facade.Process("test.json");

            Console.WriteLine("Succes: " + result.IsSuccess);
            Console.WriteLine("Mesaj: " + result.Message);
            Console.WriteLine("Fisier salvat: " + result.SavedPath);
        }
    }
}