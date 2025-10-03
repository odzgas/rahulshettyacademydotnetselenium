using System.Collections;

namespace RahulShettyAcademyDotNetSelenium.CSharpFundas
{
    public class Program6
    {
        public void RunDemo()
        {
            ArrayList a = new ArrayList();

            a.Add("hello");
            a.Add("bye");
            a.Add("Rahul");
            a.Add("Apple");

            Console.WriteLine(a[1]);

            foreach (string item in a) // W .NET lepiej uzywac foreach a nie for, bo nie trzeba robic iteracji typu i++
            {
                Console.WriteLine(item);
            }

            Console.WriteLine(a.Contains("Rahul"));
            Console.WriteLine("We are sorting");

            a.Sort(); // ponizej a bedzie posortowane, ale tylko w przypadku, gdy poprzednie a.Contains("Rahul") ma wartosc True. Jeśli foreach wyjdzie, że jest false, to dalsza część kodu nie jest realizowana

            foreach (string item in a) // W .NET lepiej uzywac foreach a nie for, bo nie trzeba robic iteracji typu i++
            {
                Console.WriteLine(item);
            }
        }
    }
}
