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
            var directory = root.Elements("Directory").ToList();
            if (directory.Count == 0)
            {
                Console.WriteLine("Ingen <Directory> hittades i din konfigurationsfil");
                return 1;
            }
                
            var watchers = new List<FileSystemWatcher>();
            foreach(var dirElement in directory)
            {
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
                   Metoder.FlyttaFiler(filePath,outputFolder,name,logFileName!,types);
                }
            
                var watcher = new FileSystemWatcher(inputFolder)
                {
                    
                    IncludeSubdirectories = false,
                    NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite,
                    Filter = "*.*"
                };
                Console.WriteLine($"Börjar bevakning på {inputFolder}");
                Console.WriteLine($"Tryck Ctrl + C i Commandotolken för att avsluta");
                watcher.Created += (sender, e) =>
                {
                    Console.WriteLine($"Ny fil upptäckt: {e.FullPath}");
                    Task.Run(async () =>
                    {
                        while (true)
                        {
                            foreach(var file in Directory.GetFiles(inputFolder))
                            {
                                Metoder.FlyttaFiler(e.FullPath, outputFolder, name, logFileName, types);
                            }
                            await Task.Delay(1000);
                        }
                            
                    
                       
                    });
                    
                };
                watcher.EnableRaisingEvents = true;
                watchers.Add( watcher );
               
            }
            Task.Delay(Timeout.Infinite).Wait();
            return 0;
        }

        catch
        {
            return 1;
        }
    }
}