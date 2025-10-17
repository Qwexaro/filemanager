using cs.ru.topacademy.filemanager.abstr.filemanager;

namespace cs.ru.topacademy.filemanager.txtfilemanager
{
    class TxtFileManager : FileManager
    {
        protected override string fileExtension => ".txt";
        public TxtFileManager(string path) : base(path) { }
    }
}