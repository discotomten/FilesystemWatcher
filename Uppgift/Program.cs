using System.Xml.Linq;

public class Program
{
    public static int Main()
    {
        string settingPath = "Inställningar.xml";
        var settingDoc = XDocument.Load(settingPath);
        var root = settingDoc.Root;

        string? spyFolder = root.Element("Input")?.Value;
        string? outputFolder = root.Element("Output")?.Value;
        string? logFileName = root.Element("Log")?.Value;
        string? filNamn = root.Element("Bilder")?.Value;

        if (!File.Exists(settingPath)) { return -1; }

        if(!File.Exists(logFileName)) { File.Create(logFileName); }

        if (!Directory.Exists(spyFolder) || !Directory.Exists(outputFolder)) { return -1; }

        


        using var watcher = new FileSystemWatcher(spyFolder);
        watcher.Created += (c, e) =>
        {
            try
            {
                Thread.Sleep(300);
                XDocument xml = XDocument.Load(e.FullPath);
                var orderRoot = xml.Root;

                string? input = orderRoot.Element("Input")?.Value ?? "okänd";
                string? output = orderRoot.Element("Output")?.Value ?? "okänd";

                File.Move(input, output);

                string logLine = $"{input} flyttades till {output}";
                File.AppendAllText(logFileName, logLine + Environment.NewLine);
            }
            catch 
            {
                Console.WriteLine("Fel vid hantering");
                
            }
        };
        watcher.EnableRaisingEvents = true;
        Task.Delay(Timeout.Infinite).Wait();
        return 0;
    }
}

