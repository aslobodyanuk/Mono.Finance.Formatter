using Finance.Formatter.Core;
using Finance.Formatter.Models.Input;
using System.Text.Json;

namespace Finance.Formatter.Tests
{
    public class DebugTests : TestBase
    {
        [AutoResolve] CSVParserService _csvParserService = null;
        [AutoResolve] ProcessingService _processingService = null;

        [Fact]
        public async Task ParseGenericFile()
        {
            var files = new string[]
            {
                "C:\\Users\\anslo\\Desktop\\report_10-02-26_19-17-46.csv", //Not FOP
                "C:\\Users\\anslo\\Desktop\\report_10-02-26_19-18-04.csv" // FOP
            };

            var results = _processingService.ProcessData(files).OrderBy(x => x.Entry.DateTime).ToList();
        }

        [Fact]
        public async Task ParseFopFile()
        {
            var filePath = "C:\\Users\\andrii.slobodianiuk\\Desktop\\report_09-06-23_15-17-33.csv";
            var parsed = _csvParserService.ParseFile<MonobankFOPInputEntry>(filePath);

            var result = _processingService.ProcessFopData(filePath, parsed);
            var json = JsonSerializer.Serialize(result);
        }

        [Fact]
        public async Task ParseCardFile()
        {
            var filePath = "C:\\Users\\andrii.slobodianiuk\\Desktop\\report_09-06-23_15-17-12.csv";
            var parsed = _csvParserService.ParseFile<MonobankCardInputEntry>(filePath);

            var result = _processingService.ProcessCardData(filePath, parsed);
            var json = JsonSerializer.Serialize(result);
        }
    }
}