using System.Security.Cryptography;

if (args.Length == 0)
{
    Console.WriteLine("Usage: twinfiles <directory>");
    return;
}

var directory = args[0];

if (!Directory.Exists(directory))
{
    Console.WriteLine($"Directory '{directory}' does not exist.");
    return;
}

var options = new EnumerationOptions
{
    RecurseSubdirectories = true,
    IgnoreInaccessible = true
};

var files = Directory.GetFiles(directory, "*", options);

var seenFiles = new Dictionary<string, string>();

foreach (var file in files)
{
    try
    {
        using var stream = File.OpenRead(file);
        var hash = Convert.ToHexStringLower(SHA256.HashData(stream));
        if (!seenFiles.TryAdd(hash, file))
        {
            Console.WriteLine($"Duplicate found {file}");
            Console.WriteLine($"    Original file is {seenFiles[hash]}");
        }
    }
    catch (IOException)
    {
        Console.WriteLine($"Skipped (in use): {file}");
    }
}
