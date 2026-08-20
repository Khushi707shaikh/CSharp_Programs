//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//internal class demoDelegate
//{
//    delegate void del();//delegate with no parameter
//    delegate void area(double c);//delegate with parameter

//    static void areaofcircle(double radius)
//    {
//      Console.WriteLine("Area of circle is:" + (3.14 * radius * radius));
//    }
//    static void area_square(double side)
//    {
//        Console.WriteLine("area of square is:" + (side * side));
//    }
//    static void showname()
//        { Console.WriteLine("Hello, I am from delegate class"); }

//    public static void Main(String[] args)
//    {
//        del d = new del(showname);
//        d();
//        area a = new area(areaofcircle);
//        a(5);
//        area a1 = new area(area_square);
//        a1(4);
//    }
//}