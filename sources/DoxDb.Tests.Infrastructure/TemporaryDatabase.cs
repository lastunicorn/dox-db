using Newtonsoft.Json;

namespace DustInTheWind.DoxDb.Tests.Infrastructure;

/// <summary>
/// Creates a temporary database directory in the user's temp directory for testing purposes.
/// </summary>
public sealed class TemporaryDatabase : IDisposable
{
    /// <summary>
    /// Gets the full path of the temporary database directory.
    /// </summary>
    public string RootPath { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="TemporaryDatabase"/> class.
    /// Creates a unique temporary directory for the database.
    /// </summary>
    public TemporaryDatabase()
    {
        string tempDirectoryPath = Path.GetTempPath();
        string tempFileName = Guid.NewGuid().ToString();

        RootPath = Path.Combine(tempDirectoryPath, tempFileName);
        _ = Directory.CreateDirectory(RootPath);
    }

    /// <summary>
    /// Creates a subdirectory in the database directory
    /// </summary>
    /// <param name="subdirectoryPath">The subdirectory path relative to root</param>
    /// <returns>Full path to the created directory</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="subdirectoryPath"/> is null or empty.</exception>
    public string CreateSubdirectory(string subdirectoryPath)
    {
        if (string.IsNullOrEmpty(subdirectoryPath))
            throw new ArgumentException("Subdirectory path cannot be null or empty", nameof(subdirectoryPath));

        string fullPath = Path.Combine(RootPath, subdirectoryPath);
        _ = Directory.CreateDirectory(fullPath);
        return fullPath;
    }

    public string CreateDocumentFile(string documentType, string documentName, string content = "{}", string subdirectoryPath = null)
    {
        string fileName = "dox-" + documentType + "-" + documentName + ".json";
        return CreateTextFile(fileName, content, subdirectoryPath);
    }

    public string CreateJsonFile(string fileName, object content = null, string subdirectoryPath = null)
    {
        string json = content == null
            ? "{}"
            : JsonConvert.SerializeObject(content);

        return CreateTextFile(fileName, json, subdirectoryPath);
    }

    public string CreateTextFile(string fileName, string subdirectoryPath = null, string content = null)
    {
        if (string.IsNullOrEmpty(fileName))
            throw new ArgumentException("FileName cannot be null or empty", nameof(fileName));

        string targetDirectory = string.IsNullOrEmpty(subdirectoryPath)
            ? RootPath
            : Path.Combine(RootPath, subdirectoryPath);

        _ = Directory.CreateDirectory(targetDirectory);

        string fullPath = Path.Combine(targetDirectory, fileName);
        File.WriteAllText(fullPath, content);
        return fullPath;
    }

    /// <summary>
    /// Checks if a file exists in the database directory
    /// </summary>
    /// <param name="relativePath">Path relative to the database directory</param>
    /// <returns>True if the file exists</returns>
    public bool FileExists(string relativePath)
    {
        string fullPath = Path.Combine(RootPath, relativePath);
        return File.Exists(fullPath);
    }

    /// <summary>
    /// Checks if a directory exists in the database directory
    /// </summary>
    /// <param name="relativePath">Path relative to the database directory</param>
    /// <returns>True if the directory exists</returns>
    public bool DirectoryExists(string relativePath)
    {
        string fullPath = Path.Combine(RootPath, relativePath);
        return Directory.Exists(fullPath);
    }

    /// <summary>
    /// Gets the full path for a relative path within the database directory
    /// </summary>
    /// <param name="relativePath">Path relative to the database directory</param>
    /// <returns>Full path</returns>
    public string GetFullPath(string relativePath)
    {
        return Path.Combine(RootPath, relativePath);
    }

    /// <summary>
    /// Performs cleanup by deleting the temporary database directory.
    /// </summary>
    public void Dispose()
    {
        if (Directory.Exists(RootPath))
        {
            try
            {
                Directory.Delete(RootPath, true);
            }
            catch
            {
                // Ignore disposal errors - the temp directory will be cleaned up by the OS eventually
            }
        }
    }
}