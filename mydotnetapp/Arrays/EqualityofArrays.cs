//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//class EqualityofArrays
//{
//    public static void Main(string[] args)
//    {
//        EqualityofArrays ob = new EqualityofArrays();
//        ob.equalityofarrays();
   
//    }
//   void equalityofarrays()
//    {
//        Console.WriteLine("enter the size of first array:");
//        int asize= int.Parse(Console.ReadLine());
//        Console.WriteLine("enter the size of second array:");
//        int bsize= int.Parse(Console.ReadLine());
//        if(asize==bsize)
//        {
//            Console.WriteLine("Both arrays are equal in size!!");
//            int[] a= new int[asize];
//            int[] b= new int[asize];
//            Console.WriteLine("enter the elements of first array:");
//            for(int i=0;i<asize;i++)
//            {
//                a[i]=int.Parse(Console.ReadLine());
//            }
//            Console.WriteLine("enter the elements of second array:");
//            for(int i=0;i<bsize;i++)
//            {
//                b[i]=int.Parse(Console.ReadLine());
//            }
//            bool notequal= false;
//            for(int i=0;i<b.Length; i++)
//            {
//                if (a[i] != b[i])
//                {
//                    notequal= true;
//                    break;
//                }
//            }
//            if(!notequal)
//            {
//                Console.WriteLine("Both arrays are equal!!");
//            }
//            else
//            {
//                Console.WriteLine("Both arrays are not equal!!");
//            }
//        }
//        else
//        {
//            Console.WriteLine("Both Arrays are not equal in size!!");
//        }

//    }
//}

