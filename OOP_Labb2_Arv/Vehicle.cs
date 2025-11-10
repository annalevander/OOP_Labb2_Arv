namespace OOP_Labb2_Arv
{
    //basklass
    internal class Vehicle
    {
        //properties skapade
        public int HorsePower { get; set; }
        public int MaxSpeed { get; set; }
        public string Brand { get; set; } 
        public string Model { get; set; }
        public int ProductionYear { get; set; }
        public int Worth { get; set; }
        public string TypeOfVehicle { get; set; }

        //constructor med default värden för att skapa nya fordon
        public Vehicle()
        {
            HorsePower = 100;
            MaxSpeed = 180;
            Brand = "Okänt";
            Model = "Standard";
            ProductionYear = 2020;
            Worth = 100000;
            TypeOfVehicle = "Okänt fordon";
        }

        //metoder som alla fordon delar
        public void Capacity()
        {
            Console.WriteLine($"Fordonets kapacitet\nFordonet har {HorsePower} hästkrafter\nFordonets maxhastighet är {MaxSpeed}");
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Fordonet är en {TypeOfVehicle}\nFordonet av märket {Brand}\nFordonets produktionsår är {ProductionYear}");
        }

        public void Price()
        {
            Console.WriteLine($"Fordonets värde är {Worth}");
        }

        public void ShowAllInfo()
        {
            Console.WriteLine($"Fordon: {TypeOfVehicle}\nMärke: {Brand}\nModell: {Model}\nProduktionsår: {ProductionYear}\nHästkrafter: {HorsePower}\nMaxhastighet: {MaxSpeed}\nVärde: {Worth}\n");
        }

        //en virtuell metod för att den ska overrideas i child klasserna
        public virtual void StartEngine()
        {
            Console.WriteLine("Fordonet låter som en motor gör");
        }
    }
}
