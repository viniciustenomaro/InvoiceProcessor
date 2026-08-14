using System.Text.Json;
using Application.Interfaces;
using Application.Json;

namespace Application.Services
{
    public class ConsolidatedResumeService(IFileWriter fileWriter)
    {
        private const string OutputDirectoryName = "output";

        private readonly IFileWriter _fileWriter = fileWriter;

        public async Task WriteAsync<T>(T result)
        {
            string fileName = $"consolidated_resume_{DateTime.Now:ddMMyyyyHHmmss}.json";
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), OutputDirectoryName, fileName);

            string json = JsonSerializer.Serialize(result, JsonDefaults.Options);

            await _fileWriter.WriteFileAsync(outputPath, json);
        }
    }
}
