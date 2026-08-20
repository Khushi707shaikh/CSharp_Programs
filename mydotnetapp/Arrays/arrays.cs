//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;


//internal class arrays
//{
//    public static void Main(string[] args)
//    {
//        arrays ob=new arrays();
//        Console.WriteLine("------1D Array--------");
//        ob.oned_array();
//        Console.WriteLine("--------2D Array--------");
//        twod_array();
//        Console.WriteLine("---------Multidimentional Array---------");
//        ob.multidimentional_array();
//    }
//    void oned_array()
//    {
//            int[] num= { 10,35,45, 50, 60 };
//            for (int i = 0; i < num.Length; i++)
//            {
//                Console.Write(num[i] + " ");
//            }
//            Console.WriteLine();
//     }
//    static void twod_array()
//    {
//        string[,] names = { { "jiya", "riya", "siya" }, { "tina", "mina", "rina" } };
//        for (int row = 0; row < names.GetLength(0); row++)
//        {
//            for (int col = 0; col < names.GetLength(1); col++)
//            {
//                Console.Write(names[row, col] + " ");
//            }
//            Console.WriteLine();
//        }
//    }   
//    void multidimentional_array()
//    {
//        char[,,] arr = {
//                        { { 'a','b'}, {'c','d'} },    //1st matrix
//                        { {'e','f' }, {'g','h'} }    //2nd matrix
//                     };
//        for (int m = 0; m < arr.GetLength(0); m++)
//        {
//            for(int r=0; r<arr.GetLength(1); r++)
//            {
//                for(int c=0; c<arr.GetLength(2); c++)
//                {
//                    Console.Write(arr[m, r, c]+ " ");
//                }
//                Console.WriteLine();
//            }
//            Console.WriteLine();
//        }

//    }
//    static void 
//}

