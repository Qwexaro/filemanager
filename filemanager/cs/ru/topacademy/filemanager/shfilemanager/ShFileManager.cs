using cs.ru.topacademy.filemanager.abstr.modifyfilemanager;

namespace cs.ru.topacademy.filemanager.shfilemanager
{
    class ShFileManager : ModifyFileManager
    {
        protected override string fileExtension => ".sh";

        public ShFileManager(string path) : base(path) { }
    }
}
