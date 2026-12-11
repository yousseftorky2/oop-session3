namespace SmartDeliveryManagementSystem;
public class StandardShipment : Shipment
{
    public StandardShipment(string code, string description, decimal weight, decimal fee, DeliveryAddress destination)
        : base(code, description, weight, fee, destination) { }
    
    public override void PrintShipment()
    { Console.WriteLine("Standard Shipment"); base.PrintShipment(); }
}
