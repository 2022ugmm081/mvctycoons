using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleAppFDETycoons
{
    public class Student
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string lName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Gender { get; set; }
        public int Age { get; set; }
        public string Status { get; set; }
    }
    internal class LINQ
    {
        public void Examples()
        {
            int[] arr = { 4345, 546, 4, 48, 6, 657, 78, 678, 979, 980, 8, 0, 65, 567, 8, 678, 89 };
            int[] arr1 = { 4345, 546, 35, 6, 567, 7, 8678, 89, 789, 0, 890, 657, 56, 4, 534, 53, 423, 423, 4 };
            List<int> ls = new List<int>() { 345, 45, 6657, 8, 67, 868, 9879, 7, 0, 890, 567, 78, 68 };

            object[] obj = { 23, 234, 345, 3, true, false, "hi", "hello" };

            List<Student> students = new List<Student>
            {
                new Student { ID = 1, Name = "Rahul", Email = "rahul@gmail.com", Password = "rahul123", Gender = "Male", Age = 20, Status = "Active" },
                new Student { ID = 2, Name = "Priya", Email = "priya@gmail.com", Password = "priya123", Gender = "Female", Age = 21, Status = "Active" },
                new Student { ID = 3, Name = "Arjun", Email = "arjun@gmail.com", Password = "arjun123", Gender = "Male", Age = 22, Status = "Inactive" },
                new Student { ID = 4, Name = "Anjali", Email = "anjali@gmail.com", Password = "anjali123", Gender = "Female", Age = 20, Status = "Active" }
            };

            List<Student> students1 = new List<Student>
            {
                new Student { ID = 1, Name = "Rahul",lName="dsfdg", Email = "rahul@gmail.com", Password = "rahul123", Gender = "Male", Age = 20, Status = "Active" },
                new Student { ID = 2, Name = "Priya",lName="gfdgdf", Email = "priya@gmail.com", Password = "priya123", Gender = "Female", Age = 21, Status = "Active" },
                new Student { ID = 3, Name = "Anjali",lName="fdgdfg", Email = "arjun@gmail.com", Password = "arjun123", Gender = "Male", Age = 22, Status = "InActive" },
                new Student { ID = 4, Name = "Anjali",lName="aasdf", Email = "anjali@gmail.com", Password = "anjali123", Gender = "Female", Age = 20, Status = "Active" },
                new Student { ID = 5, Name = "Kiran",lName="fgfdg", Email = "kiran@gmail.com", Password = "kiran123", Gender = "Male", Age = 23, Status = "Active" },
                new Student { ID = 6, Name = "Sneha",lName="dasd", Email = "sneha@gmail.com", Password = "sneha123", Gender = "Female", Age = 19, Status = "Active" },
                new Student { ID = 7, Name = "Vikram",lName="xzcxc", Email = "vikram@gmail.com", Password = "vikram123", Gender = "Male", Age = 21, Status = "Active" },
                new Student { ID = 8, Name = "Pooja",lName="dvfg", Email = "pooja@gmail.com", Password = "pooja123", Gender = "Female", Age = 22, Status = "InActive" },
                new Student { ID = 9, Name = "Suresh",lName="uuiyt", Email = "suresh@gmail.com", Password = "suresh123", Gender = "Male", Age = 24, Status = "Active" },
                new Student { ID = 10, Name = "Divya",lName="ewr", Email = "divya@gmail.com", Password = "divya123", Gender = "Female", Age = 20, Status = "InActive" },
                new Student { ID = 11, Name = "Ravi",lName="dsfsdf", Email = "ravi@gmail.com", Password = "ravi123", Gender = "Male", Age = 21, Status = "Active" },
                new Student { ID = 12, Name = "Kavya",lName="fgfg", Email = "kavya@gmail.com", Password = "kavya123", Gender = "Female", Age = 23, Status = "Active" },
                new Student { ID = 13, Name = "Manoj",lName="vcv", Email = "manoj@gmail.com", Password = "manoj123", Gender = "Male", Age = 22, Status = "InActive" },
                new Student { ID = 14, Name = "Swathi",lName="cb", Email = "swathi@gmail.com", Password = "swathi123", Gender = "Female", Age = 19, Status = "Active" },
                new Student { ID = 15, Name = "Naveen",lName="cv", Email = "naveen@gmail.com", Password = "naveen123", Gender = "Male", Age = 25, Status = "Active" },
                new Student { ID = 16, Name = "Lakshmi",lName="qwwqe", Email = "lakshmi@gmail.com", Password = "lakshmi123", Gender = "Female", Age = 21, Status = "Active" },
                new Student { ID = 17, Name = "Rohit",lName="opiui", Email = "rohit@gmail.com", Password = "rohit123", Gender = "Male", Age = 20, Status = "Active" },
                new Student { ID = 18, Name = "Keerthi",lName="nmbn", Email = "keerthi@gmail.com", Password = "keerthi123", Gender = "Female", Age = 22, Status = "Active" },
                new Student { ID = 19, Name = "Ajay",lName="jhk", Email = "ajay@gmail.com", Password = "ajay123", Gender = "Male", Age = 23, Status = "Active" },
                new Student { ID = 20, Name = "Harika",lName="uyuy", Email = "harika@gmail.com", Password = "harika123", Gender = "Female", Age = 20, Status = "Active" }
            };


            // Query this using LINQ synatx


            // Database Table 
            var result = from s in arr select s;
            var res1 = from s in ls select s;
            var res2 = from s in students select s;

            var res3 = from s in arr where s > 50 select s;
            var res4 = from s in arr where s < 50 select s;
            var res5 = from s in arr where s != 50 select s;
            var res6 = from s in arr where s == 50 select s;


            var res7 = from s in students where s.Gender == "Male" select s;

            var res8 = from s in students
                       where s.Gender == "Male"
                       select
                       new Student
                       {
                           Name = s.Name
                           ,
                           Email = s.Email
                       };


            var res9 = obj.OfType<string>();

            var res10 = (from s in arr select s).Distinct();
            var res11 = (from s in students1 select s).DistinctBy(x => x.Age);



            var s1 = from s in arr.Union(arr1) select s;// eliminate dup
            var s2 = from s in arr.Concat(arr1) select s;// will not eliminate dup
            var s3 = from s in arr.Except(arr1) select s;// unique from left dup
            var s4 = from s in arr.Intersect(arr1) select s;// common from both dup


            var s5 = from s in students.Union(students1) select s;
            var s6 = from s in students.UnionBy(students1, x => x.ID) select s;
            var s7 = from s in students.Union(students1) select s;

            // order by , then by 

            var orderby = from s in students1 orderby s.Age select s;
            var orderbydesc = from s in students1 orderby s.Age descending select s;

            var thenby = students1.OrderBy(x => x.Name)
                .ThenBy(x => x.lName).ToList();

            var thenbydesc = students1.OrderBy(x => x.Name)
               .ThenByDescending(x => x.lName)
               .ThenBy(x => x.Email).ToList();

            var max = (from s in arr select s).Max();
            var min = (from s in arr select s).Min();
            var sum = (from s in arr select s).Sum();
            var avg = (from s in arr select s).Average();
            //Console.WriteLine(max);



            // query syntax
            var maxby = (from s in arr select s).MaxBy(x => x < 50);


            // method syntax
            var maxby1 = students1.MaxBy(x => x.Age);
            // Console.WriteLine(maxby1.Age);



            foreach (var item in thenbydesc)
            {
                //Console.WriteLine($" name is {item.Name} , lname {item.lName} Email is {item.Email} gender is {item.Gender} Age is {item.Age} status is {item.Status}");
            }

            foreach (var item in s4)
            {
                //  Console.WriteLine(item);
            }

            int[] data = { 345, 65, 65, 7, 788, 89, 879, 09, 80, 9, 456, 57, 576 };
            var c1 = (from s in data select s).Contains(89);
            // Console.WriteLine(c1);
            // All any contains --> T/F

            var allex = (from s in data select s).All(x => x > 0);

            var allex1 = (from s in students1 select s).All(x => x.Email == "rahul@gmail.com" && x.Password == "rahul123");
            var allex2 = (from s in students1 select s).All(x => x.Status == "Active");

            var anyex1 = (from s in students1 select s).Any(x => x.Email == "rahul@gmail.com" && x.Password == "rahul123");

            var contains = students1
     .Where(s => s.Email.Contains("rahul@gmail.com"));


            //  Console.WriteLine(contains);

            int[] data1 = { 61, 345, 65, 456, 2, 7, 788, 89, 879, 9, 80, 9, 456, 57, 576 };

            // ElementAT or default
            //used to get the values based on the index
            var ex1 = (from s in data1 select s).ElementAt(2);// errror
            var ex2 = (from s in data1 select s).ElementAtOrDefault(200);// 0


            var ex3 = (from s in data1 select s).First();
            var ex4 = (from s in data1 select s).Last();

            var ex5 = (from s in data1 select s).First(x => x > 50);
            //  var ex6 = (from s in data1 select s).Last(x => x < 50);

            //var ex7 = (from s in data1 select s).Single();
            var ex8 = (from s in data1 select s).Single(x => x == 2);


            var take = (from s in data1 select s).Take(5);
            var skip = (from s in data1 select s).Skip(5);

            var takel = (from s in data1 select s).TakeLast(5);
            var skipl = (from s in data1 select s).SkipLast(5);

            var takew = (from s in data1 select s).TakeWhile(x => x > 50);// till the cond is True
            var skipw = (from s in data1 select s).SkipWhile(x => x > 50);
            foreach (var item in takew)
            {
                //Console.WriteLine(item);
            }


            // 3topics from linq

            // Group by and lookup
            // lazy imm
            // Ienum , Iquerable

            // group by --> Gender as a Grp -> num of std as male and female


            var grp = (from s in students1 group s by s.Gender).ToList();
            var grp1 = (from s in students1 group s by s.Status).ToList();
            var lookup = students1.ToLookup(x => x.Gender);
            // gender key --> based we get the values
            foreach (var item in lookup)
            {
                //Console.WriteLine(item.Key);
                foreach (var mydata in item)
                {
                    // Console.WriteLine($" name is {mydata.Name} , lname {mydata.lName} Email is {mydata.Email} gender is {mydata.Gender} Age is {mydata.Age} status is {mydata.Status}");
                }
            }

            List<Student> students2 = new List<Student>
            {
                new Student { ID = 1, Name = "Rahul",lName="dsfdg", Email = "rahul@gmail.com", Password = "rahul123", Gender = "Male", Age = 20, Status = "Active" },
                new Student { ID = 2, Name = "Priya",lName="gfdgdf", Email = "priya@gmail.com", Password = "priya123", Gender = "Female", Age = 21, Status = "Active" },
                new Student { ID = 3, Name = "Anjali",lName="fdgdfg", Email = "arjun@gmail.com", Password = "arjun123", Gender = "Male", Age = 22, Status = "InActive" },
                new Student { ID = 4, Name = "Anjali",lName="aasdf", Email = "anjali@gmail.com", Password = "anjali123", Gender = "Female", Age = 20, Status = "Active" },
                new Student { ID = 5, Name = "Kiran",lName="fgfdg", Email = "kiran@gmail.com", Password = "kiran123", Gender = "Male", Age = 23, Status = "Active" },
                new Student { ID = 6, Name = "Sneha",lName="dasd", Email = "sneha@gmail.com", Password = "sneha123", Gender = "Female", Age = 31, Status = "Active" },
                new Student { ID = 7, Name = "Vikram",lName="xzcxc", Email = "vikram@gmail.com", Password = "vikram123", Gender = "Male", Age = 21, Status = "Active" },
                new Student { ID = 8, Name = "Pooja",lName="dvfg", Email = "pooja@gmail.com", Password = "pooja123", Gender = "Female", Age = 22, Status = "InActive" },
                new Student { ID = 9, Name = "Suresh",lName="uuiyt", Email = "suresh@gmail.com", Password = "suresh123", Gender = "Male", Age = 30, Status = "Active" },
                new Student { ID = 10, Name = "Divya",lName="ewr", Email = "divya@gmail.com", Password = "divya123", Gender = "Female", Age = 20, Status = "InActive" },
                new Student { ID = 11, Name = "Ravi",lName="dsfsdf", Email = "ravi@gmail.com", Password = "ravi123", Gender = "Male", Age = 21, Status = "Active" },
                new Student { ID = 12, Name = "Kavya",lName="fgfg", Email = "kavya@gmail.com", Password = "kavya123", Gender = "Female", Age = 33, Status = "Active" },
                new Student { ID = 13, Name = "Manoj",lName="vcv", Email = "manoj@gmail.com", Password = "manoj123", Gender = "Male", Age = 22, Status = "InActive" },
                new Student { ID = 14, Name = "Swathi",lName="cb", Email = "swathi@gmail.com", Password = "swathi123", Gender = "Female", Age = 19, Status = "Active" },
                new Student { ID = 15, Name = "Naveen",lName="cv", Email = "naveen@gmail.com", Password = "naveen123", Gender = "Male", Age = 25, Status = "Active" },
                new Student { ID = 16, Name = "Lakshmi",lName="qwwqe", Email = "lakshmi@gmail.com", Password = "lakshmi123", Gender = "Female", Age = 21, Status = "Active" },
                new Student { ID = 17, Name = "Rohit",lName="opiui", Email = "rohit@gmail.com", Password = "rohit123", Gender = "Male", Age = 20, Status = "Active" },
                new Student { ID = 18, Name = "Keerthi",lName="nmbn", Email = "keerthi@gmail.com", Password = "keerthi123", Gender = "Female", Age = 22, Status = "Active" },
                new Student { ID = 19, Name = "Ajay",lName="jhk", Email = "ajay@gmail.com", Password = "ajay123", Gender = "Male", Age = 23, Status = "Active" },
                new Student { ID = 20, Name = "Harika",lName="uyuy", Email = "harika@gmail.com", Password = "harika123", Gender = "Female", Age = 20, Status = "Active" }
            };

            var lazy = from s in students2 where s.Age > 25 select s;// not yet started
            var imm = (from s in students2 where s.Age > 25 select s).Count();// executes s Ends

            students2.Add(new Student { ID = 11, Name = "xyz", lName = "uyuy", Email = "xyz@gmail.com", Password = "harika123", Gender = "Female", Age = 40, Status = "Active" });


            foreach (var mydata in lazy)// here on a call
            {
                //   Console.WriteLine($" name is {mydata.Name} , lname {mydata.lName} Email is {mydata.Email} gender is {mydata.Gender} Age is {mydata.Age} status is {mydata.Status}");
            }

            // Console.WriteLine(imm); // count 3 

            // Database

            // 100  50 > 25 --. 50 -- 100


            // Ienum --> in memory --> arr , List , coll
            IEnumerable<Student> ienum = from s in students2 where s.Age > 25 select s;// not yet started

            // data --> filter IQuery
            IQueryable<Student> iQuer = from s in students2.AsQueryable() where s.Age > 25 select s;// not yet started

            Console.WriteLine("Ex on IEnum");


            foreach (var mydata in ienum)// here on a call
            {
                Console.WriteLine($" name is {mydata.Name} , lname {mydata.lName} Email is {mydata.Email} gender is {mydata.Gender} Age is {mydata.Age} status is {mydata.Status}");
            }


            Console.WriteLine("Ex on iQuer");
            foreach (var mydata in iQuer)// here on a call
            {
                Console.WriteLine($" name is {mydata.Name} , lname {mydata.lName} Email is {mydata.Email} gender is {mydata.Gender} Age is {mydata.Age} status is {mydata.Status}");
            }
        }
    }
}