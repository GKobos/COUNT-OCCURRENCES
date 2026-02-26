using System;
using System.Collections.Generic;
using System.Linq;

namespace Occ{
    public class countOccurrences{
        public int CountOccurrences(List<Number> numbers, int number){
            int count=0;
            foreach (var num in numbers){
               if(num.number==number) count++;
            }
            return(count);
        }
    }
}