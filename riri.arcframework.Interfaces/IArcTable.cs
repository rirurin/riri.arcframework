using System.Diagnostics.CodeAnalysis;

namespace riri.arcframework.Interfaces;

/// <summary>
/// 
/// </summary>
public interface IArcTableRegister
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="filename"></param>
    /// <param name="tableFactory"></param>
    public void RegisterFactory(string filename, IArcTableFactory tableFactory);
    /// <summary>
    /// 
    /// </summary>
    /// <param name="filePattern"></param>
    /// <param name="tableFactory"></param>
    public void RegisterFactory(Func<string, bool> filePattern, IArcTableFactory tableFactory);
}

public interface IArcTableFactory
{
    public void FromYamlFile(string path) => FromYamlString(File.ReadAllText(path));
    public void FromYamlString(string text);
    public IArcTableEntry Read(Stream stream);
    public bool HasEntries();
    public int SizeOf();
    public bool TryReplace(int index, [NotNullWhen(true)] out IArcTableEntry? entry);
    public List<IArcTableEntry> GetAddEntries();
}

public interface IArcTableEntry
{
    public void Write(Stream stream);
    public void Print();
    public int SizeOf();
}