namespace DustInTheWind.DoxDb.DoxFileSystem;

public class DoxDirectoryAnalysis
{
    private readonly string path;

    public DoxFile DataFile { get; private set; }

    public List<DoxFile> ChildDocumentFiles { get; } = [];

    public List<DoxFile> DependentFiles { get; } = [];

    public List<DoxDirectory> ChildDocumentDirectories { get; } = [];

    public List<DoxDirectory> LabelDirectories { get; } = [];

    public DoxDirectoryAnalysis(string path)
    {
        this.path = path ?? throw new ArgumentNullException(nameof(path));

        Analyze();
    }

    private void Analyze()
    {
        if (!Directory.Exists(path))
            return;

        AnalyzeFiles();
        AnalyzeDirectories();
    }

    private void AnalyzeFiles()
    {
        IEnumerable<DoxFile> doxFiles = Directory.GetFiles(path)
            .Select(x => new DoxFile(x));

        foreach (DoxFile doxFile in doxFiles)
        {
            if (doxFile.IsDoxData)
                DataFile = doxFile;
            else if (doxFile.IsDoxDocument)
                ChildDocumentFiles.Add(doxFile);
            else
                DependentFiles.Add(doxFile);
        }
    }

    private void AnalyzeDirectories()
    {
        IEnumerable<DoxDirectory> doxDirectories = Directory.GetDirectories(path)
            .Select(x => new DoxDirectory(x));

        foreach (DoxDirectory doxDirectory in doxDirectories)
        {
            if (doxDirectory.DirectoryType == DoxDirectoryType.Document)
                ChildDocumentDirectories.Add(doxDirectory);
            else
                LabelDirectories.Add(doxDirectory);
        }
    }
}
