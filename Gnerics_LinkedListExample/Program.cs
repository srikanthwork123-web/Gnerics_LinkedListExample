using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gnerics_LinkedListExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
            In C# LinkedList<T> class used to insert and delete elements fastly.
            It can have duplicate elements. 
            It will arrange data in ascending order
Note:In alphabtes asending order starts from "a,b,c,d......"
     In alphabtes descending order starts from "z,y,x........."
Syntax  for generic collections
==================================================
Collectionname<datatype> objectname = new Collectionname <datatype>();

            */
            // Create a list of strings
            LinkedList<string> names = new LinkedList<string>();
            names.AddLast("z");
            names.AddLast("x");
            names.AddFirst("c");
            names.AddLast("y");
            names.AddFirst("a");
            names.AddLast("s");
            names.AddFirst("r");//added to first index
            names.AddFirst("e");
            names.AddFirst("b");
            
            // Iterate list element using foreach loop
            foreach (var name in names)
            {
                Console.WriteLine(name);
            }
        }
    }
}
