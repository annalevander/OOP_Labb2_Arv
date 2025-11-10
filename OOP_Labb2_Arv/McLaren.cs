namespace OOP_Labb2_Arv
{
    //klass som ärver från car som ärver från vehicle. arv i två steg
    internal class McLaren : Car
    {              
            public McLaren()
            {
                Brand = "McLaren";
                Model = "720S";
                HorsePower = 720;
                MaxSpeed = 341;
                TypeOfVehicle = "Superbil";
                Worth = 2300000;
            }
        //property för komfort läge, default av
        public string ComfortMode { get; set; } = "Off";

        //metod för att sätta på komfort läge
        public void ActivateComfortMode()
        {
            if (ComfortMode == "Off")
            {
                ComfortMode = "On";
                Console.WriteLine("McLaren aktiverar komfortläget mjukare fjädring och tystare motorljud.");
            }
        }

        //override bas metoden i vehicle
            public override void StartEngine()
            {
                Console.WriteLine("McLaren låter tyst");
            }
        

    }
}
