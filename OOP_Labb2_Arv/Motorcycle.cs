namespace OOP_Labb2_Arv
{
    internal class Motorcycle : Vehicle
    {
        //defaultvärden för motorcyklar
        public Motorcycle()
        {
            HorsePower = 100;
            MaxSpeed = 180;
            Brand = "Suzuki";
            Model = "GSX-R750";
            ProductionYear = 2020;
            Worth = 100000;
            TypeOfVehicle = "Motorcykel";
        }

        //property sportläge, standard av
        public string SportsMode { get; set; } = "Off";

        //metod med if-sats för att sätta på sportläge 
        public void TurnOnSportsMode()
        {
            if (SportsMode == "Off")
            {
                SportsMode = "On";
                Console.WriteLine("Sportläget är på");
            }
        }

        //override metoden från basklassen
        public override void StartEngine()
        {
            Console.WriteLine("Motorcykeln låter vrrrrrvrrrrr");
        }
    }
}
