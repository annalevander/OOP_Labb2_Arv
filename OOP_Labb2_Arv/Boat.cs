namespace OOP_Labb2_Arv
{
    internal class Boat : Vehicle
    {
        //default värden för båtar
        public Boat()
        {
            HorsePower = 100;
            MaxSpeed = 180;
            Brand = "Nimbus";
            Model = "C9";
            ProductionYear = 2021;
            Worth = 300000000;
            TypeOfVehicle = "Båt";
        }

        //property med defaultvärde använder motor
        public string Sails { get; set; } = "Using motor";

        //metod för att byta till segel
        public void UseSails()
        {
            if (Sails == "Using motor")
            {
                Sails = "Using sails";
                Console.WriteLine("Båten använder nu seglen.");
            }
        }

        //byta tillbaka till motor
        public void UseMotor()
        {
            if (Sails == "Using sails")
            {
                Sails = "Using Motor";
                Console.WriteLine("Båten använder nu motor.");
            }
        }

        //override metoden från basklassen
        public override void StartEngine()
        {
            Console.WriteLine("Båten låter brrrrrrrrrrrr");
        }
    }
}
