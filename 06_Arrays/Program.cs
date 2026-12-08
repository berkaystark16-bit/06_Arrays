using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO.MemoryMappedFiles;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _06_Arrays
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Temel Dizi Örnekleri
            //2.4.6.8
            //siyah,beyaz,istanbul,bursa
            //adana.ankara,antalya,izmir
            //değişkenTürü[] DiziADI = new değişkenTürü[elemanSayısı];

            //string[] colors = new string[4];
            //    colors[0] = "siyah";
            //colors[1] = "beyaz";
            //colors[2] = "mavi";
            //colors[3] = "kırmızı";

            //Console.WriteLine(colors[0]);

            //string[] cities = new string[5];

            //cities[0] = "milano";
            //cities[1] = "paris";
            //cities[2] = "londra";
            //cities[3] = "berlin";
            //cities[4] = "amsterdam";

            //Console.WriteLine (cities[3]);

            //int[] numbers = new int[10];

            //numbers[0] = 2;
            //numbers[1] = 3;
            //numbers[2] = 4; 
            //numbers[3] = 5;
            //numbers[7] = 100;
            //numbers[9] = 500;

            //Console.WriteLine(numbers[7]);
            //Console.WriteLine(numbers[9]);


            //string[] cities = {"Prag" , "Paris", "Londra", "Berlin", "Amsterdam"};

            //Console.WriteLine(cities[4]);






            #endregion

            #region Dizideki Tüm Elemanları Listeleme

            //string[] colors = {"siyah", "beyaz", "mavi", "kırmızı" , "turuncu", "pembe"};

            //for(int i=0;i<colors.Length; i++)
            //{
            //    Console.WriteLine(colors[i]);
            //}

            //int[] Numbers = { 4, 85, 96, 74, 125, 635, 488, 520, 7450, 75, 27 };

            //for (int i = 0; i < Numbers.Length; i++)
            //{
            //    if (Numbers[i] % 3 == 0)
            //    {
            //        Console.WriteLine(Numbers[i]);
            //    }
            //}   

            //char[] symbols = {'a','b','c','*','/','-'};
            //for (int i =0; i < symbols.Length; i++)
            //{
            //    Console.WriteLine(symbols[i]);
            //}

            //int[] myArray = { 47, 85, 95, 567, 456, 346, 2437 };
            //int maxNumber = myArray[0];
            //for(int i = 0; i < myArray.Length; i++)
            //{
            //    if (myArray[i] > maxNumber)
            //    {
            //        maxNumber = myArray[i];
            //    }
            //}
            //Console.WriteLine(maxNumber);

            //string[] persons = { "Ahmet", "Mehmet", "Ayşe", "Fatma", "Ali","Berkay" };

            //Console.WriteLine(persons.Length);

            //int[] numbers = { 45, 85, 54, 42, 77, 89, 34 };

            //Array.Sort(numbers);
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    Console.WriteLine(numbers[i]);
            //}



            //int[] numbers = { 45, 85, 54, 42, 77, 89, 34 };

            //Array.Reverse(numbers);
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    Console.WriteLine(numbers[i]);
            //}







            #endregion

            #region Dizi Metotlar

            //string[] customers = { "Ahmet", "Mehmet", "Ayşe", "Fatma", "Ali", "Berkay" };
            //int index=Array.IndexOf(customers, "Ayşe");
            //Console.WriteLine(index);

            //int[] numbers = { 45, 85, 54, 42, 77, 89, 34,90,23 };
            //Console.WriteLine("Dizinin En Büyük Elemanı: " + numbers.Max());
            //Console.WriteLine("Dizinin En Küçük Elemanı: " + numbers.Min());





            #endregion

            #region Kullanıcıdan Değer Alma

            //string[] cities = new string[5];

            //for (int i = 0; i < cities.Length; i++)
            //{ 
            //    Console.Write($"Lütfen {i + 1}.  Şehri Girinniz: ");
            //    cities[i] = Console.ReadLine();
            //}
            //Console.WriteLine();
            //Console.WriteLine("-------------------------------");

            //for(int i=0;i< cities.Length; i++)
            //{
            //    Console.WriteLine(cities[i]);
            //}


            //int[] numbers = { 10, 20, 30, 40, 50 };
            //int sum = 0;
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    sum += numbers[i];
            //}
            //Console.WriteLine(sum);


            //int[] numbers= {21,42,33,54,55,66,789,865,459,650};

            //Console.WriteLine("Çift Sayılar");
            
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    if (numbers[i] % 2 == 0)
            //    {
            //        Console.WriteLine(numbers[i]);
            //    }
            //}
            //Console.WriteLine("-------------------");
            //Console.WriteLine("Tek Sayılar");
            
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    if (numbers[i] % 2 == 1)
            //    {
            //        Console.WriteLine(numbers[i]);
            //    }
            //}


            #endregion

        }
    }
}
