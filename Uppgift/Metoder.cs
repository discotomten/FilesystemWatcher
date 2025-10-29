using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public static class Metoder
{
    public static void FlyttaFiler(string filePath, string outPutFolder, string name, string logFileName, List<string> types)
    {

        try
        {
            string extension = Path.GetExtension(filePath).ToLower();
            if (!types.Contains(extension))
                return;
            // Vänta tills filen går att läsa (max 30sek)
            for (int i = 0; i < 30; i++)
            {
                try
                {
                    using (FileStream stream = File.Open(filePath, FileMode.Open, FileAccess.Read, FileShare.None))
                    {
                        break;
                    }
                }
                catch (IOException)
                {
                    Thread.Sleep(250);
                }
            }

            

            string destPath = Path.Combine(outPutFolder, Path.GetFileName(filePath));

            //Flyttar filen, skriver över om den redan finns
            File.Move(filePath, destPath, true);
            string logLine = $"{Path.GetFileName(filePath)} flyttades till {name}";
            //Loggar händelsen i log.txt
            File.AppendAllTextAsync(logFileName, logLine + Environment.NewLine);


        }

        catch (Exception ex)
        {
            Console.WriteLine($"Fel vid filflytt: {ex.Message}");
        }
        
    }
}
