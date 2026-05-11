using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PropertiesExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Location l = new Location(6, 7);

            //this code is just for fun
            //int xpos = l.getX();
            //l.setY(xpos += 10);

            // if we do this the program will not find it out of range, this is not good
            // it skips the method, we did not control the data
            // to control access we need to encasulate our data
            // l.X = -1; 

            // wrong way
            //Console.WriteLine("The x coordinate is {0} and the y coordinate is {1} ", l.X, l.Y);

            //correct way of doing it with private variables
            //Console.WriteLine("The x coordinate is {0} and the y coordinate is {1} ", l.getX(), l.getY());

            l.Y = 25;
            Console.WriteLine("The x coordinate is {0} and the y coordinate is {1} ", l.X, l.Y);

            Console.Read();

            //encasulation adds security to you data
            //power of encapsulation can be achieved without encasulating variable
            //this is done by using PROPERTIES!
            //we will use lower case for our private fields
            //and upper case for public properties
            

        }
    }
}
