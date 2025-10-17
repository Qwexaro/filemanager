namespace cs.ru.topacademy.filemanager.abstr.filemanager
{
    abstract class FileManager
    {
        protected string directoryPath;

        protected abstract string fileExtension { get; }

        public FileManager(string directoryPath) { this.directoryPath = directoryPath; }

        public void Analyze()
        {
            if (!Directory.Exists(directoryPath)) throw new DirectoryNotFoundException($"Директория {directoryPath} отсутсвует");

            var files = Directory.GetFiles(directoryPath, $"*{fileExtension}");

            if (files.Length == 0) { throw new DirectoryNotFoundException("Файлы не обнаружены"); }
            else { Console.WriteLine("Обнаруженные файлы"); foreach (string file in files) Console.WriteLine(file); }
        }
    }
}