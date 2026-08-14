using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Interfaces;

namespace Infrastructure
{
    public class FileReader : IFileReader
    {
        public Task<Stream> ReadFileAsync(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException($"arquivo nao encontrado: {path}", path);

            Stream stream = File.OpenRead(path);
            return Task.FromResult(stream);
        }
    }
}