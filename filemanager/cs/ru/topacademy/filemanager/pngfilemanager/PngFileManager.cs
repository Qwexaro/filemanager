using cs.ru.topacademy.filemanager.abstr.filemanager;

namespace cs.ru.topacademy.filemanager.pngfilemanager
{
    class PngFileManager : FileManager
    {
        protected override string fileExtension => ".png";
        public PngFileManager(string path) : base(path) { }
    }
}