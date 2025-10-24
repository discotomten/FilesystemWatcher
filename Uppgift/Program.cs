using System.Xml.Linq;

public class Program
{
    public static int Main()
    {
        string settingPath = "Inställningar.xml";
        if (!File.Exists(settingPath)) { return -1; }

        var settingDoc = XDocument.Load(settingPath);

        var root = settingDoc.Root;
        if(root == null) { return -1; }

        string? logFileName = root.Element("Log")?.Value ?? "okänd";
        var directoryEle = root.Element("Directory");
        if(directoryEle == null) { return -1; }

        string? spyFolder = root.Element("Input")?.Value;
        string? outputFolder = root.Element("Output")?.Value;
        string? name = root.Element("Bilder")?.Value;

        if(string.IsNullOrWhiteSpace(outputFolder) || !Directory.Exists(outputFolder)) { return -1; }

        if(!File.Exists(logFileName)) { File.Create(logFileName); }

        if (string.IsNullOrWhiteSpace(logFileName) || string.IsNullOrWhiteSpace(settingPath)) {  return -1; }
       
        string? logDirectory;
        if (Path.IsPathRooted(logFileName))
            {
                logDirectory = Path.GetDirectoryName(logFileName);
            if(string.IsNullOrWhiteSpace(logDirectory) || !Directory.Exists(logDirectory)) { return -1; };
            
            }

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

