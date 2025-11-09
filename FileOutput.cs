using System.IO;

namespace AdvJavaAnimals
{
    public class FileOutput
    {
        private readonly string _path;

        public FileOutput(string path) => _path = path;

        public void FileWrite(string line)
        {
            using (var sw = new StreamWriter(_path, true))
            {
                sw.WriteLine(line);
            }
        }
    }
}
