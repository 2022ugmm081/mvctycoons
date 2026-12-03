using System;
using ClassLibrary1;
namespace ConsoleAppFDETycoons
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Hello, World!");
            Demo d = new Demo();
            //d.Test();
            Sample s = new Sample();
            //s.Getdatetime();
            Datatypes t = new Datatypes();
            //t.ExonDatatypes();
            //t.Readline();
            //t.LearningDataTypes();
            //t.Parse();
            //ClassExample obj = new ClassExample();
            //obj.Add();
            //obj.Sub();
            //obj.Mul(10, 20);
            //obj.Div(30,15);
            //obj.Mul(y:15, x:20); // named arguments
            //obj.Div(y: 15, x: 20); // named arguments
            //int result = obj.Fact();
            //int res = obj.Fact();
            //if (res == 100)
            //{
            //    Console.WriteLine("Do this task");

            //}
            //else
            //{
            //    Console.WriteLine("Do that task");
            //}
            //float area = obj.Cir_area(5.5f);
            //Console.WriteLine($"The area of the circle is: {area}");
            //int[] arr =  {34};
            //obj.M1(10);
            //obj.M2(10, 20);
            //obj.M3(10, 20, 30, 40, 50);
            //obj.Task();
            //obj.Task(10);
            //obj.Task(10.5);
            //obj.Task("Hello");
            //obj.Task("Hello", "World");
            //obj.Task(3, "Hello");
            //obj.Task("Hello", 3);
            //ClassExample.MyTask();
            //Testing.M1();
            //Parent p = new Parent();
            //p.Add();
            //p.Sub();
            //p.x = 10;
            //p.y = 20;
            //p.z = 30;
            //Child c = new Child();
            //c.Add();
            //c.div();
            //MyOrders mo = new MyOrders();
            //mo.DisplayOrders();
            ExceptionHandling eh = new ExceptionHandling();
            //eh.Test();
            Calcu calc = new Calcu();
            //calc.Add()
            BankingTransactions bt = new BankingTransactions();
            //bt.chkBalance();
            //bt.Transfer();
            //bt.MiniStatement();
            //int res = CallByValue.M2();
            //Console.WriteLine(res);
            //CallByValue cb = new CallByValue();
            //cb.Execute();
            //CallByValue.Calculation(10, 20, out int Add, out int Sub, out int Mul);
            //Console.WriteLine($"Addition: {Add}, Subtraction: {Sub}, Multiplication: {Mul}");


            //CallByValue.Parse();

            //Props ps = new Props();
            //ps.Add();






            //try
            //{
            //    Props.x_ = 10;
            //    Props.y_ = 120;
            //    Props.Add();
            //}
            //catch (Exception ex) 
            //{
            //    Console.WriteLine(ex.Message);
            //}



            //StringFun.Ex();



            //DelEx obj = new DelEx();
            //obj.Add();
            //obj.Sub();
            //obj.Mul();
            //obj.Div(30, 15);


            //Call1 c1 = new Call1(obj.Add);
            //c1.Invoke();


            //Call1 c2 = new Call1(obj.Sub);
            //c2.Invoke();

            //Call2 c3 = new Call2(obj.Mul);
            //c3.Invoke(12, 2);

            //Call2 c4 = new Call2(obj.Div);
            //c4.Invoke(12, 2);

            //Call1 res = new Call1(obj.Add);
            //res += new Call1(obj.Add);
            //res = new Call1(obj.Add);
            //res.Invoke();

            //Call2 res1 = new Call2(obj.Mul);
            //res1 += new Call2(obj.Div);
            //res1.Invoke(12, 2);



            //Call1 Exe = delegate ()
            //{
            //    Console.WriteLine("This is my first Unnamed fun");
            //};
            //Exe.Invoke();

            //Call2 exe2 = (x, y) =>
            //{
            //    return x + y;
            //};
            //Console.WriteLine(exe2.Invoke(12, 2));



            //pre define delegate
            //func action predicate 
            //action--> No Value
            //func return value
            //predidate --> bool value

            //GenMethod.M1(10, 20);
            //GenMethod.M2<int>(10);
            //GenMethod.M3<int, string>(10, "Hello");
            //GenMethod.M2<string>("Hello");
            //GenMethod.M3<string, int>("Hello", 10);
            //GenMethod.M2<float>(10);
            //GenMethod.M2<double>(10.5);
            //GenMethod.M2<float>(10.5f);

            //GenMethod.GetValue<int>(10);
            //GenMethod.M2<bool>(true);

            //GenMethod.M3<int, bool>(10, true);

            //int res = GenMethod.GetValue<int>(10);

            //Console.WriteLine(res);

            GenClass1<int,float> gc = new GenClass1<int, float>();

            //gc.M1(23, 23.5f);
            //gc.M2(23, 45.5f);
            //gc.M3(23, 67.5f);


            //Collections.Hashset();
            //Coll.Storedata();

            //MultiThreding Creating a sub thread

            //Thread t1 = new Thread(MultiThreding.M1);
            //Thread t2 = new Thread(MultiThreding.M2);
            //Thread t3 = new Thread(MultiThreding.M3);

            //t1.Start();
            //t2.Start();
            //t3.Start();

            LINQ obj = new LINQ();
            //obj.Examples();
            //Rectangle r = new Rectangle();
            //r.Width = 10;
            //r.Height = 5;
            //int area = r.Area();
            //Console.WriteLine($"Area of rectangle: {area}");

            //IShape shape = new Rectangle_(10, 5);
            //shape.Width = 10;
            //shape.Height = 5;
            //int area = shape.Area();
            //Console.WriteLine($"Area of rectangle: {area}");

            //IShape shape = new Square_(10);
            //int area = shape.Area();
            //Console.WriteLine($"Area of square: {area}");

            //IDatabase db = new MySqlDatabase_();
            //var service = new UserService(db);



        }
        public static Action<string> greet = delegate (string name)
        {
            Console.WriteLine($"Hello, {name}!");
        };
        public static Func<int, int, int> multiply = delegate (int x, int y)
        {
            return x * y;
        };
        public static Predicate<int> isEven = delegate (int number)
        {
            return number % 2 == 0;
        };
    }
}
