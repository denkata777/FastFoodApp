using System.IO;
using FastFoodApp.Services;

namespace FastFoodApp.Services
{
    public class FileService
    {
        public void SaveReport(string content, string fileName)
        {
            string path = $"{fileName}.txt";
            File.WriteAllText(path, content);
        }
    }
}