namespace BankHSE.Application.Services;

/// <summary>
/// Сервис для работы с файловой системой. Инкапсулирует операции с файлами и путями.
/// </summary>
public class FileService : IFileService
{
    public bool FileExists(string filePath)
    {
        return File.Exists(filePath);
    }

    public string ReadAllText(string filePath)
    {
        return File.ReadAllText(filePath);
    }

    public void WriteAllText(string filePath, string contents)
    {
        File.WriteAllText(filePath, contents);
    }

    public string GetFullPath(string path)
    {
        return Path.GetFullPath(path);
    }

    public string Combine(string path1, string path2)
    {
        return Path.Combine(path1, path2);
    }

    public bool IsPathRooted(string path)
    {
        return Path.IsPathRooted(path);
    }

    public string GetExtension(string path)
    {
        return Path.GetExtension(path);
    }

    public string GetCurrentDirectory()
    {
        return Directory.GetCurrentDirectory();
    }
}

