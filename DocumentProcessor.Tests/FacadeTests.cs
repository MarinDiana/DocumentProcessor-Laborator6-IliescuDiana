using DocumentProcessor.Core.Facade;

namespace DocumentProcessor.Tests
{
    public class FacadeTests
    {
        [Fact]
        public void Process_ReturnsSuccess_WhenJsonFileIsValid()
        {
            File.WriteAllText("test_facade.json", "{ 'title': 'Facade Test Document' }");

            DocumentProcessingFacade facade = new DocumentProcessingFacade();

            var result = facade.Process("test_facade.json");

            Assert.True(result.IsSuccess);
            Assert.Equal("Document procesat cu succes.", result.Message);
            Assert.Equal("output_JSON.txt", result.SavedPath);
        }

        [Fact]
        public void Process_ReturnsFalse_WhenFileDoesNotExist()
        {
            DocumentProcessingFacade facade = new DocumentProcessingFacade();

            var result = facade.Process("fisier_inexistent.json");

            Assert.False(result.IsSuccess);
            Assert.NotEmpty(result.Message);
            Assert.Equal("", result.SavedPath);
        }
    }
}