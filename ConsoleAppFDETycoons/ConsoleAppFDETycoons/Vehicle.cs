using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace ConsoleAppFDETycoons
{
    public abstract class Vehicle
    {
        //move to another 
        //acc--> speed
        //break --> stop
        public abstract void Accelerate();
        public abstract void Break();
        public void selfStart()
        {

        }
        abstract class PulsarBike : Vehicle
        {
            public override void Accelerate()
            {
                Console.WriteLine("Pulsar Bike is Break");
            }
            public override void Break()
            {
                Console.WriteLine("Pulsar Bkike is Breaking");
            }
            public abstract void Test();
        }
        public class Activa : Vehicle
        {
            public override void Accelerate()
            {
                Console.WriteLine("Activa Bike is Accelerating");
            }
            public override void Break()
            {
                Console.WriteLine("Activa Bike is Breaking");
            }
            
        }
        public class AudiCar : Vehicle
        {
            public override void Accelerate()
            {
                Console.WriteLine("Audi Car is Accelerating");
            }
            public override void Break()
            {
                Console.WriteLine("Audi Car is Breaking");
            }
        }

    }
}
