namespace OOP_Labb2_Arv
{
    //ärver från car som ärver från vehicle
    internal class Mercedes : Car
    {        
            //property som lägger drivemode normal som default läge
            public string DriveMode { get; set; } = "Normal";
            
            //constructor med standardvärden
            public Mercedes()
            {
                Brand = "Mercedes";
                Model = "C63 AMG";
                HorsePower = 450;
                MaxSpeed = 250;
                TypeOfVehicle = "Sportbil";
                Worth = 900000;
            }
            
            //metod som växlar drivemode till sportlägge
            public void EngageSportMode()
            {
                DriveMode = "Sport";
                Console.WriteLine("Mercedesen växlar till sportläge!");
            }
            
            //override basmetoden för motorljud
            public override void StartEngine()
            {
                Console.WriteLine("Mercedesen låter VROOOOOM!");
            }        
    }
}
