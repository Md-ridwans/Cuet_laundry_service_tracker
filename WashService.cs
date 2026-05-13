public class WashService : IlaundryService
{
    public string ServiceName => "Wash";

    public decimal CalculatePrice(Dictionary<string, int> cloths)
    {
        decimal total = 0;
        foreach (var item in cloths)
        {
            string type = item.Key.ToLower();
            int qty = item.Value;

            decimal price = type switch
            {
                "shirt" => 12m,
                "pant" => 15m,
                "sari" => 20m,
                "blanket" => 25m,
                "jacket" => 30m,
                "sweater" => 22m,
                "bedsheet" => 18m,
                // _ => throw new ArgumentException($"INVALID CLOTH TYPE: {type}")
                _ => throw new InvalidClothTypeException($"INVALID CLOTH TYPE FOR WASH : {type}")
            };
            total += qty * price;
        }
        return total;
    }
}