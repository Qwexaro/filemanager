namespace cs.ru.topacademy.filemanager.abstr.modifyfilemanager
{
    abstract class ModifyFileManager
    {
        protected string directoryPath;

        protected abstract string fileExtension { get; }

        public ModifyFileManager(string directoryPath) { this.directoryPath = directoryPath; }

        public void ModifyAnalyze()
        {
            if (!Directory.Exists(directoryPath)) throw new DirectoryNotFoundException($"Директория {directoryPath} отсутсвует");

            var files = Directory.GetFiles(directoryPath, $"*{fileExtension}");

            if (files.Length == 0) { throw new DirectoryNotFoundException("Файлы не обнаружены"); }
            
            else { Console.WriteLine("Обнаруженные файлы =)"); foreach (string file in files) Console.WriteLine(file); }
        }
    }
}