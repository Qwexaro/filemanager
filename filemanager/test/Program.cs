using cs.ru.topacademy.filemanager.pngfilemanager;
using cs.ru.topacademy.filemanager.shfilemanager;
using cs.ru.topacademy.filemanager.txtfilemanager;

class Program
{
    static void Main()
    {
        try
        {
            TxtFileManager txt = new TxtFileManager("./");
            txt.Analyze();
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }

        try
        {
            PngFileManager png = new PngFileManager("./");
            png.Analyze();
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }

        try
        {
            ShFileManager sh = new ShFileManager("./");
            sh.ModifyAnalyze();
        } 
        catch(Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}