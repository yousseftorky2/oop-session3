namespace SmartDeliveryManagementSystem;
public class InternationalShipment : Shipment
{
    public string DestinationCountry { get; set; }
    public decimal CustomsFee { get; set; }
    public InternationalShipment(string code, string description, decimal weight, decimal fee,
        DeliveryAddress destination, string country, decimal customsFee)
        : base(code, description, weight, fee, destination)
    {
        if (string.IsNullOrWhiteSpace(country) || customsFee < 0) throw new ArgumentException("Invalid international shipment data.");
        DestinationCountry = country; CustomsFee = customsFee;
    }
    public override decimal EstimatedCost => base.EstimatedCost + CustomsFee;
    public virtual string GenerateCustomsReport() => $"Customs report for {TrackingCode} - {DestinationCountry}";
    public override void PrintShipment()
    {
        Console.WriteLine("International Shipment");
        Console.WriteLine($"Tracking Code       : {TrackingCode}");
        Console.WriteLine($"Description         : {Description}");
        Console.WriteLine($"Weight              : {Weight} KG");
        Console.WriteLine($"Delivery Fee        : {DeliveryFee} EGP");
        Console.WriteLine($"Destination Country : {DestinationCountry}");
        Console.WriteLine($"Customs Fee         : {CustomsFee} EGP");
        Console.WriteLine($"Estimated Cost      : {EstimatedCost} EGP");
    }
}
