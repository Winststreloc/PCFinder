namespace PCFinder.Interfaces;

public interface ISelectorProvider
{
    List<string>? GetSelectors(string domain);
}