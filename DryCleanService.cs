public class DryCleanService : IlaundryService
{
    public string ServiceName => "DryClean";

    public decimal CalculatePrice(Dictionary<string, int> cloths)
    {
        if (cloths == null || cloths.Count == 0)
            throw new ArgumentException("No items provided for Dry Clean");

        decimal total = 0;

        foreach (var item in cloths)
        {
            string type = item.Key.ToLower();
            int quantity = item.Value;

            decimal pricePerPiece = type switch
            {
                "shirt" => 50m,
                "pant" => 60m,
                "sari" => 70m,
                "blanket" => 80m,
                "jacket" => 100m,
                "sweater" => 75m,
                "bedsheet" => 65m,
                // _ => throw new ArgumentException($"INVALID CLOTH TYPE for DryClean: {type}")
                 _ => throw new InvalidClothTypeException($"INVALID CLOTH TYPE for DryClean: {type}")
            };

            total += quantity * pricePerPiece;
        }

        return total;
    }
}