public class IroningService : IlaundryService
{
    public string ServiceName => "Ironing";

    public decimal CalculatePrice(Dictionary<string, int> cloths)
    {
        decimal total = 0;
        foreach (var item in cloths)
        {
            string type = item.Key.ToLower();
            int qty = item.Value;

            decimal price = type switch
            {
                "shirt" => 5m,
                "pant" => 6m,
                "sari" => 8m,
                "blanket" => 10m,
                "jacket" => 12m,
                "sweater" => 9m,
                "bedsheet" => 7m,
                // _ => throw new ArgumentException($"INVALID CLOTH TYPE: {type}")
                 _ => throw new InvalidClothTypeException($"INVALID CLOTH TYPE FOR IRONING: {type}")
            };
            total += qty * price;
        }
        return total;
    }
}