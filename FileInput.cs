using System.Collections.Generic;
using System.IO;

namespace AdvJavaAnimals
{
    public class FileInput
    {
        private readonly string _path;

        public FileInput(string path) => _path = path;

        public IEnumerable<string> ReadAllLines()
        {
            if (!File.Exists(_path))
            {
                yield break;
            }

            foreach (var line in File.ReadLines(_path))
            {
                yield return line;
            }
        }
    }
}
