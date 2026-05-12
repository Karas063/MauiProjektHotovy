using System;
using System.IO;
using System.Text;
using System.Xml;

class Program
{
    static int Main(string[] args)
    {
        var root = args.Length > 0 ? args[0] : Directory.GetCurrentDirectory();
        var files = Directory.GetFiles(root, "*.xaml", SearchOption.AllDirectories);
        if (files.Length == 0)
        {
            Console.WriteLine("Nenalezeny .xaml soubory ve složce: " + root);
            return 0;
        }

        foreach (var file in files)
        {
            try
            {
                using var sr = new StreamReader(file, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
                var settings = new XmlReaderSettings { CheckCharacters = true };
                using var xr = XmlReader.Create(sr, settings);
                while (xr.Read()) { }
            }
            catch (XmlException ex)
            {
                Console.WriteLine($"Chyba v souboru: {file}");
                Console.WriteLine($"XmlException: {ex.Message} (øádek {ex.LineNumber}, pozice {ex.LinePosition})");
                PrintLine(file, (int)ex.LineNumber);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Nelze zpracovat: {file} -> {ex.Message}");
            }
        }

        return 0;
    }

    static void PrintLine(string file, int lineNumber)
    {
        try
        {
            using var sr = new StreamReader(file, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
            for (int i = 1; i < lineNumber; i++) sr.ReadLine();
            var line = sr.ReadLine();
            Console.WriteLine($"Øádek {lineNumber}: {line}");
        }
        catch {  }
    }
}