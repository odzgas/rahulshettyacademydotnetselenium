using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

// namespace RahulShettyAcademyDotNetSelenium.CSharpFundas
// {
//     public class Program5
//     {

//     }
// }

//



String[] a = { "hello", "bye", "Rahul", "Shetty" };
int[] b = { 1,2,3,4,5,6,7,};

String[] a1 = new string[4];
a1[0] = "hello";
a1[1] = "bye";

Console.WriteLine(a1[1]); // to wypluje tylko "bye", jeśli program2 i program3 jest wyexcludowany z builda

for (int i = 0; i < a.Length; i++)
{
    Console.WriteLine(a[i]);
    if (a[i] == "Rahul") // tak sprawdzamy czy cos jest rowne stringowi Rahul

    {
        Console.WriteLine("Match found");
        break; // jesli uzyjemy tutaj break, to for-loop sie zakonczy i po znalezionym słowie Rahul otrzymujemy Match found i loop sie konczy
        }
}