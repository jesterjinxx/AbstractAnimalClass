namespace AbstractAnimalClass
{
    abstract class Animal
    {
        // Property
        public abstract string Name { get; set; }
        // Methods
        public abstract string Describe();
        public string whatAmI()
        {
            return "I am an animal";
        }
    }
    internal class Program
    {
        class Bison : Animal
        {
            public override string Name { get; set; }
            public string Type { get; set; }

            public Bison()
            {
                Name = string.Empty;
                Type = string.Empty;
            }
            public Bison(string name, string type)
            {
                Name = name;
                Type = type;
            }
            public override string Describe()
            {
                return "I am a " + Type + "\nMy name is " + Name;
            }
        }

        static void Main(string[] args)
        {
            Bison tatanka = new Bison();
            tatanka.Name = "Tatanka";
            tatanka.Type = "Bison";
            Console.WriteLine(tatanka.whatAmI());
            Console.WriteLine(tatanka.Describe());
        }
    }
}
