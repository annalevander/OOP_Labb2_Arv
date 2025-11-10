namespace OOP_Labb2_Arv
{
    //child klass
    internal class Car : Vehicle
    {
        //default värden för bil
        public Car()
        {
            HorsePower = 100;
            MaxSpeed = 180;
            Brand = "Volvo";
            Model = "V60";
            ProductionYear = 2020;
            Worth = 20000;
            TypeOfVehicle = "Bil";
        }

        //property (färg)
        public string Color { get; set; } = "Red";

        //metod för att ändra färg på bilen
        public void ChangeColor()
        {
            Console.WriteLine("Vilken färg vill du ändra bilen till");
            string newColor = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(newColor))
            {
                Color = newColor;
                Console.WriteLine($"Bilen är nu {Color}!");
            }
            else
            {
                Console.WriteLine("Ogiltigt val. bilen behåller sin färg");
            }
        }

        //ovverride start engine metoden
        public override void StartEngine()
        {
            Console.WriteLine("Bilen låter bruum bruum");
        }
    }
}
