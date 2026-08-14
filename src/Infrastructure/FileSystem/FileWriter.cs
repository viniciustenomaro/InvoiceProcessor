using System.IO;
using System.Threading.Tasks;
using Application.Interfaces;

namespace Infrastructure
{
    public class FileWriter : IFileWriter
    {
        public async Task WriteFileAsync(string path, string content)
        {
            string? directory = Path.GetDirectoryName(path);

            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            await File.WriteAllTextAsync(path, content);
        }
    }
}
