using DocumentProcessor.Core.Adapter;
using DocumentProcessor.Core.Decorators;
using DocumentProcessor.Core.Interfaces;
using DocumentProcessor.Core.Models;
using DocumentProcessor.Core.Parsers;

namespace DocumentProcessor.Core.Facade
{
    public class DocumentProcessingFacade
    {
        public ProcessingResult Process(string filePath)
        {
            try
            {
                string content = File.ReadAllText(filePath);

                IDocumentParser parser;

                if (filePath.EndsWith(".xml"))
                {
                    parser =
                        new LoggingDocumentParser(
                            new ValidationDocumentParser(
                                new XmlParserAdapter(
                                    new LegacyXmlParser()
                                )
                            )
                        );
                }
                else
                {
                    parser =
                        new LoggingDocumentParser(
                            new ValidationDocumentParser(
                                new JsonDocumentParser()
                            )
                        );
                }

                Document document = parser.Parse(content);

                string savedPath = "output_" + document.Format + ".txt";

                File.WriteAllText(savedPath, document.Content);

                return new ProcessingResult(
                    true,
                    "Document procesat cu succes.",
                    savedPath
                );
            }
            catch (Exception ex)
            {
                return new ProcessingResult(
                    false,
                    ex.Message,
                    ""
                );
            }
        }
    }
}