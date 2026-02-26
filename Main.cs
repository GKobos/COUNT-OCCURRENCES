using System;
using System.Collections.Generic;
using System.Linq;

namespace Occ{
    class Program{
        static void Main(string[] args){
            List<Number> numbers = new List<Number>();
            countOccurrences occur = new countOccurrences();
            int Quant;
            while(true){
                Console.WriteLine("Enter how many numbers you want to add.");
                Quant = AreNumbers();
                if(Quant>=0) break;
                Console.WriteLine("Invalid Quantity.");
            }
            int i;
            for(i=0; i<Quant; i++){
                Console.WriteLine($"Enter the {i+1} Number of the Array.");
                int Num = AreNumbers();
                numbers.Add(new Number(Num));
            }
            Console.WriteLine("Enter the Number that you Want to Check if and how many times it Exists.");
            int numCheck = AreNumbers();

            int count=occur.CountOccurrences(numbers, numCheck);

            Console.WriteLine($"Number {numCheck} exists {count} times.");
        }

        static int AreNumbers(){
            int input;
            while(true){
                if(!int.TryParse(Console.ReadLine(), out input)){
                    Console.WriteLine("Enter Only Numbers.");
                }
                else{
                    return(input);
                }
            }
        }   
    }
}
