using System;
using System.Xml.Linq;

namespace session05
{
    internal class Program
    {

        #region 1)
        //enum Days
        //{
        //    Saturday,
        //    Sunday,
        //    Monday,
        //    Tuesday,
        //    Wednesday,
        //    Thursday,
        //    Friday
        //};

        #endregion
        #region 2)
        struct person
        {
            public string name;
            public int age;
            public void Display()
            {
                Console.WriteLine("Age: " + age);
                Console.WriteLine("Name: " + name);
            }
        }
        #endregion
        #region 3)
        enum Season
        {
            Spring,
            Summer,
            Autumn,
            Winter
        }
        #endregion
        #region 5)
        enum color 
        {
            Red = 0,
            Green = 1,
            Blue = 2
        }
        #endregion
        #region 6)
        struct Point
        {
            public double X;
            public double Y;
        }

        #endregion
        static void Main(string[] args)
        {

            #region 1
            //foreach (Days day in Enum.GetValues(typeof(Days)))
            //{
            //    Console.WriteLine(day);
            //}
            #endregion

            #region 2)
            //person[] p = new person[3];
            //p[0].name = "Ali";
            //p[0].age = 20;
            //p[1].name = "Sara";
            //p[1].age = 25;
            //p[2].name = "Reza";
            //p[2].age = 30;
            //foreach (person item in p)
            //{
            //    item.Display();
            //}

            #endregion

            #region 3)
            //Console.WriteLine("Enter a season : ");
            //Enum.TryParse(Console.ReadLine(), out Season s);

            //switch (s)
            //{
            //    case Season.Spring:
            //        Console.WriteLine("March to May");
            //        break;

            //    case Season.Summer:
            //        Console.WriteLine("June to August");
            //        break;

            //    case Season.Autumn:
            //        Console.WriteLine("September to November");
            //        break;

            //    case Season.Winter:
            //        Console.WriteLine("December to February");
            //        break;
            //}


            #endregion

            #region 4)

            #endregion

            #region 5)
            //Console.WriteLine("Enter color: ");
            //String input = Console.ReadLine();
            //bool found = false;

            //foreach (color c in Enum.GetValues(typeof(color)))
            //{
            //    if (input == c.ToString())
            //    {
            //        Console.WriteLine("it is primary color");
            //        found = true;
            //        break;
            //    }

            //}
            //if (!found)
            //{
            //    Console.WriteLine("it is not primary color");
            //}



            #endregion

            #region 6)
            //Point p1, p2;
            //Console.WriteLine("Enter X for Point 1:");
            //p1.X = Convert.ToDouble(Console.ReadLine());
            //Console.WriteLine("Enter Y for Point 1:");
            //p1.Y = Convert.ToDouble(Console.ReadLine());
            //Console.WriteLine("Enter X for Point 2:");
            //p2.X = Convert.ToDouble(Console.ReadLine());
            //Console.WriteLine("Enter Y for Point 2:");
            //p2.Y = Convert.ToDouble(Console.ReadLine());
            //double distance = Math.Sqrt(Math.Pow(p2.X - p1.X, 2) + Math.Pow(p2.Y - p1.Y, 2));
            //Console.WriteLine("Distance = " + distance);
            #endregion
            #region 7)
            person[] p = new person[3];
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine("Enter Name of person " + (i + 1));
                p[i].name = Console.ReadLine();

                Console.WriteLine("Enter Age of person " + (i + 1));
                p[i].age = Convert.ToInt32(Console.ReadLine());

            }
            person oldest = p[0];

            for (int i = 1; i < 3; i++)
            {
                if (p[i].age > oldest.age)
                {
                    oldest = p[i];
                }
            }

            Console.WriteLine("Oldest person:");
            Console.WriteLine("Name: " + oldest.name);
            Console.WriteLine("Age: " + oldest.age);
            #endregion


        }
    }
}
