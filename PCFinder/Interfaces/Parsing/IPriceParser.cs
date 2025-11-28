namespace PCFinder.Interfaces;

public interface IPriceParser
{
    decimal? Parse(string rawPrice);
}