using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PropertiesExample
{
    internal class Location
    {
        //this class will represent a location on a grid as a pair of x,y coordinates
        //x value can take a value in between 0 an 1280
        //y value can take a value in between 0 and 1024

        //these are not properties, just regular variables
        //these data are not encasulated, this is not a good thing
        //public int X;
        //public int Y;

        //lets encapsulate our data
        //encapsulation means hiding the data
        //encapsulating methods, getter and setters is a good idea too

        //let comment this to create new one for properties
        //private int X;
        //private int Y;


        //we use private variables to set the values of our public properties
        //this is a hassle, explained in next code.
        private int x;
        private int y;

        //getter and setter for our new properties technique
        public int X 
        {   
            //value is an inbuild parameter
            //value will take any value that is passed to it
            get { return x; }
            set { x = rangeCheckX(value); }
        }

        public int Y
        {
            //value is an inbuild parameter
            //value will take any value that is passed to it
            get { return y; }
            set { y = rangeCheckY(value); }
        }


        //constructor

        // let comment this to create a compatible one with properties
        //public Location(int x, int y) 
        //{
        //    X = rangeCheckX(x);
        //    Y = rangeCheckY(y);
        //}

        //constructor for our properties
        public Location(int x, int y) 
        {
            x = rangeCheckX(x);
            y = rangeCheckY(y);
        }

        //methods
        public static int rangeCheckX(int x) 
        {
            if (x < 0 || x > 1280)
                throw new ArgumentOutOfRangeException("X");
            return x;
        }

        public static int rangeCheckY(int y)
        {
            if (y < 0 || y > 1024)
                throw new ArgumentOutOfRangeException("Y");
            return y;
        }

        //this is correct way to filter input with private variables
        //now lets comment these getters and setters and use properties instead
        //public int getX() 
        //{
        //    return this.X;
        //}

        //public int getY()
        //{
        //    return this.Y;
        //}

        //public void setX(int newX) 
        //{
        //    X = rangeCheckX(newX);
        //}

        //public void setY(int newY)
        //{
        //    X = rangeCheckY(newY);
        //}
        

        //contol + K + C to comment a block of code



    }
}
