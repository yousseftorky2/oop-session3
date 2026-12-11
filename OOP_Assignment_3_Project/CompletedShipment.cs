namespace SmartDeliveryManagementSystem;
// Sealed means no other class can inherit from CompletedShipment.
public sealed class CompletedShipment : Shipment
{
    public CompletedShipment(string code, string description, decimal weight, decimal fee, DeliveryAddress destination)
        : base(code, description, weight, fee, destination) { }
    public override void PrintShipment()
    { Console.WriteLine("Completed Shipment"); base.PrintShipment(); Console.WriteLine("Status        : Completed"); }
}
