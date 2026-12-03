using System;
using System.Collections.Generic;

namespace homeworks
{
    class Program
    {
        static void Main(string[] args)
        {
            
            int[] numbersArray = { 10, 20, 30, 40, 50 };

            Console.WriteLine("=== ტესტი მასივზე (Array) ===");
            CollectionHelper.PrintReverse(numbersArray);
            Console.WriteLine($"პირველი: {CollectionHelper.GetFirstElement(numbersArray)}");
            Console.WriteLine($"ბოლო: {CollectionHelper.GetLastElement(numbersArray)}");
            Console.WriteLine($"შეიცავს 30-ს? {CollectionHelper.ContainsElement(numbersArray, 30)}");
            Console.WriteLine($"რაოდენობა: {CollectionHelper.CountElements(numbersArray)}");
            Console.WriteLine($"40-ის ინდექსი: {CollectionHelper.FindIndex(numbersArray, 40)}");

           
            List<string> namesList = new List<string> { "ლუკა", "ნინო", "გიორგი", "ანა" };

            Console.WriteLine("\n=== ტესტი ლისტზე (List) ===");
            CollectionHelper.PrintReverse(namesList);
            Console.WriteLine($"პირველი: {CollectionHelper.GetFirstElement(namesList)}");
            Console.WriteLine($"ბოლო: {CollectionHelper.GetLastElement(namesList)}");
            Console.WriteLine($"შეიცავს 'გიორგი'-ს? {CollectionHelper.ContainsElement(namesList, "გიორგი")}");
            Console.WriteLine($"რაოდენობა: {CollectionHelper.CountElements(namesList)}");
            Console.WriteLine($"'ნინო'-ს ინდექსი: {CollectionHelper.FindIndex(namesList, "ნინო")}");
        }
    }
}
