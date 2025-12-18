namespace DustInTheWind.DoxDb;

internal static class DoxDocumentExtensions
{
    public static bool IsOfType<T>(this DoxDocument doxDocument)
    {
        return string.Equals(doxDocument.Type, typeof(T).Name, StringComparison.OrdinalIgnoreCase);
    }
}
