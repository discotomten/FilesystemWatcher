using System.IO;
using System.Runtime.CompilerServices;
using System.Xml.Linq;

public class Program
{
    public static int Main()
    {
        List<string> fileTypes = new ();

        string settingPath = "Inställningar.xml";
        if (string.IsNullOrWhiteSpace(settingPath) || !File.Exists(settingPath)) { return -1; }

        var settingDoc = XDocument.Load(settingPath);

        var root = settingDoc.Root;
        if(root == null) { return -1; }

        string? logFileName = root.Element("Log")?.Value ?? "okänd";
        var directoryEle = root.Element("Directory");
        if(directoryEle == null) { return -1; }

        string? spyFolder = directoryEle.Element("Input")?.Value ?? "okänd";
        string? outputFolder = directoryEle.Element("Output")?.Value;
        string? name = directoryEle.Element("Bilder")?.Value ?? "okänd";
        var types = directoryEle.Elements("Type")
            .Select(x => x.Value
            .ToLower()
            .ToList());

        if(string.IsNullOrWhiteSpace(spyFolder) || !Directory.Exists(spyFolder)) { return -1; }
        if(string.IsNullOrWhiteSpace(outputFolder) || !Directory.Exists(outputFolder)) { return -1; }

        if(!File.Exists(logFileName)) { File.Create(logFileName); }

        if (string.IsNullOrWhiteSpace(logFileName) || string.IsNullOrWhiteSpace(settingPath)) {  return -1; }
       
        string? logDirectory = Path.GetDirectoryName(logFileName);
        if (Path.IsPathRooted(logFileName))
            {
                logDirectory = Path.GetDirectoryName(logFileName);
            if(string.IsNullOrWhiteSpace(logDirectory) || !Directory.Exists(logDirectory)) { return -1; };
            
            }

        using var watcher = new FileSystemWatcher(spyFolder);
        watcher.EnableRaisingEvents = true;
        
        watcher.Created += (c, e) =>
        {
                Thread.Sleep(500);

                string destinationPath = Path.Combine(outputFolder!,Path.GetFileName(e.FullPath));
                File.Move(e.FullPath, destinationPath,overwrite:true);

                string logLine = $"{e.Name} flyttades till {destinationPath}";
                File.AppendAllText(logFileName, logLine + Environment.NewLine);
            
        };
       
        Task.Delay(Timeout.Infinite).Wait();
        return 0;
    }
}

