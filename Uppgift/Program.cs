using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;

public class Program
{
    public static int Main()
    {
        try
        {

            string settingsPath = "Inställningar.xml";
            if (!File.Exists(settingsPath))
                return 1;

            var settingsDoc = XDocument.Load(settingsPath);
            var root = settingsDoc.Root;
            if (root == null || root.Name != "Settings")
                return 1;

            string? logFileName = root.Element("Log")?.Value;
            var dirElement = root.Element("Directory");
            if (dirElement == null)
                return 1;


            string? inputFolder = dirElement.Element("Input")?.Value;
            string? outputFolder = dirElement.Element("Output")?.Value;
            string? name = dirElement.Element("Name")?.Value;

            
            var types = dirElement.Elements("Type")
                                    .Select(t => t.Value.ToLower()) // Gör om varje värde till små bokstäver
                                    .Where(t => !string.IsNullOrWhiteSpace(t)) // Filtrerar bort tomma eller tomma med mellanslag (”whitespace”) värden.
                                    .ToList(); //Sparar det till en lista

            //Check på att elementen inte är null och types inte är 0
            if (string.IsNullOrWhiteSpace(logFileName) ||
                string.IsNullOrWhiteSpace(inputFolder) ||
                string.IsNullOrWhiteSpace(outputFolder) ||
                string.IsNullOrWhiteSpace(name) ||
                types.Count == 0)
            {
                Console.WriteLine("Xml-filen saknar värden");
                return 1;
            }


            if (!Directory.Exists(inputFolder) || !Directory.Exists(outputFolder))
            {
                Console.WriteLine($"Mappen hittades inte {inputFolder}{outputFolder}");
                return 1;
            }


            //Förhoppningsvis förstår GitHub nu
            string logDir = Path.GetDirectoryName(logFileName
             .Replace('\\', Path.DirectorySeparatorChar)
             .Replace('/', Path.DirectorySeparatorChar))!;

            if (!string.IsNullOrWhiteSpace(logDir) && !Directory.Exists(logDir))
            { 
                return 1;
            }

            // Skapar loggfilen om den inte finns
            if (!File.Exists(logFileName))
            {
                using var _ = File.Create(logFileName);
            }
            //Flyttar filer som ligger i mappen innan start också
            foreach (var filePath in Directory.GetFiles(inputFolder))
            {
                string extension = Path.GetExtension(filePath).ToLower();
                if (!types.Contains(extension))
                    continue;

                string destPath = Path.Combine(outputFolder, Path.GetFileName(filePath));

                //Flyttar filen, skriver över om den redan finns
                File.Move(filePath, destPath, true);
                string logLine = $"{Path.GetFileName(filePath)} flyttades till {name}";
                //Loggar händelsen i log.txt
                File.AppendAllText(logFileName, logLine + Environment.NewLine);
            }

            using var watcher = new FileSystemWatcher(inputFolder)
            {
                EnableRaisingEvents = true,
                IncludeSubdirectories = false
            };

            watcher.Created += (sender, e) =>
            {
                try
                {
                    // Vänta tills filen går att läsa (max 30sek)
                    for (int i = 0; i < 30; i++)
                    {
                        try
                        {
                            using (FileStream stream = File.Open(e.FullPath, FileMode.Open, FileAccess.Read, FileShare.None))
                            {
                                break;
                            }
                        }
                        catch (IOException)
                        {
                            Thread.Sleep(1000);
                        }
                    }
                                       
                   string extension = Path.GetExtension(e.FullPath).ToLower();
                   if (!types.Contains(extension))
                        return;

                    string destPath = Path.Combine(outputFolder, Path.GetFileName(e.FullPath));

                    //Flyttar filen, skriver över om den redan finns
                    File.Move(e.FullPath, destPath, true);
                    string logLine = $"{Path.GetFileName(e.FullPath)} flyttades till {name}";
                    //Loggar händelsen i log.txt
                    File.AppendAllText(logFileName, logLine + Environment.NewLine);
                    
                    
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Fel vid filflytt: {ex.Message}");
                }

                
            };
            
            Task.Delay(Timeout.Infinite).Wait();
            return 0;
        }

        catch
        {
            return 1;
        }
    }
}