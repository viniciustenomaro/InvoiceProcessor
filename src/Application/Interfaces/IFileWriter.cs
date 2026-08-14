using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IFileWriter
    {
        Task WriteFileAsync(string path, string content);
    }
}
