namespace SmartDeliveryManagementSystem_P01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region PART01
            //Part 01
            //-----------------------------------------------
            //Q1
            //There is nothing happened to the first variable because it is just a copy of value type 

            //Q2
            //all the fields is public and can be accessed outside the class without any validation or restricions
            //we must make all the fields private and use properties to access them with validation and restrictions  
            #endregion

            DeliveryCenter deliveryCenter = new DeliveryCenter();
            deliveryCenter.AddShipment(new Shipment("monster", "best product", 10, 29, new DeliveryAddress("Cairo", "Doki", 4)));
            deliveryCenter.AddShipment(new Shipment("gshdrth", "best thing", 50, 30, new DeliveryAddress("Cairo", "Doki", 4)));
            deliveryCenter.AddShipment(new Shipment("yodgidtyiu", "best Controller", 1, 100, new DeliveryAddress("Cairo", "Doki", 4)));
            Console.WriteLine(deliveryCenter[0]);
            Console.WriteLine(deliveryCenter[1]);
            Console.WriteLine(deliveryCenter[2]);
            Console.WriteLine("please eter the tracking code :");
            string? TrackCheck=Console.ReadLine();
            Shipment shipment = deliveryCenter[TrackCheck];
            if(shipment.TrackingCode !=null)
                Console.WriteLine(shipment);
            else
                Console.WriteLine("Not Found");

        }
    }
}
