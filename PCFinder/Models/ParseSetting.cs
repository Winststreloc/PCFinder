namespace PCFinder.Models;

public class ParseSetting
{
    public string Domain { get; set; }
    public string[] Tags { get; set; } = [];
    public string TagsSplit { get; set; } = string.Empty;

    public bool IsEmpty()
    {
        return TagsSplit.Split(',').Length != 0 && string.IsNullOrEmpty(Domain);
    }
}