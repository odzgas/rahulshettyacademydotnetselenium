namespace RahulShettyAcademyDotNetSelenium.CSharpFundas
{
    class Program : Program4
    {
        String name;
        String lastName;
        // Tworzymy konstruktor, aby zaincjalizować zmienne
        public Program(String name)
        {
            this.name = name; 
        }

        public Program(String firstName, String lastName)
        {
            this.lastName = lastName;
        }

        public void getName()
        {
            Console.WriteLine("My name is"+ this.name);
        }
        public void getData() // jest to metoda, która jeśli ma void to nie zwraca nic. Jeśli by coś zwracała, to musze dać np String zamiast void
        {
            // jesli wzywam metode getData, wszystkie linie sa wykonywane. Metody nie wychodza poza main block. Poniżej w static void Main(string[] args) - jest to executable block

            Console.WriteLine("I am inside the method"); // ta linia będzie wykonywana z objektu Program()
        }
        static void Main(string[] args)
        {

            Program p = new Program("Rahulek"); // tutaj tworzony jest objekt klasy Program , alokujemy nowy objekt, new = memory allocation + Program("Rahulek") odpala konstruktor z linii public Program(String name), linia 10
            Program p1 = new Program("Rahulek", "Sheetpants");

            p.getData(); // tak wzywany metodę z main block
            p.SetData();

            Console.WriteLine("Hello World");
            int a = 4;
            // Double c = 3.12;
            Console.WriteLine("number is d" + a);

            String name = "Rahul";
            Console.WriteLine("Name is " + name);

            Console.WriteLine($"Name is {name}");
            var age = "23";
            Console.WriteLine("Age is " + age);
            //age = "hello";

            dynamic height = 13.2;
            Console.WriteLine($"Height is + {height}");

            height = "hello";
            Console.WriteLine($"Height is + {height}");

            // Program3 prog3 = new Program3();
            // prog3.Show();

            Program6 prog6 = new Program6();
            prog6.RunDemo();
        }

    }
    
}