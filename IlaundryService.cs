public interface IlaundryService
{
    string ServiceName { get; }
    decimal CalculatePrice(Dictionary<string, int> cloths);
}