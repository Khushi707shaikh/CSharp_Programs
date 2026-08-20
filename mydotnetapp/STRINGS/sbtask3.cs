//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//class sbtask3
//{
//    public static void Main(String[] args)
//    {
//        sbtask3 sb = new sbtask3();
//        //sb.containsimplement();
//        sb.duplicateimplement();
//    }
//    //void containsimplement()
//    //{

//    //    string country = "india";
//    //    char ch = 'i';
//    //    bool ispresent = false;
//    //    char[] letters=country.ToCharArray();

//    //    for(int i=0;i<country.Length;i++)
//    //    {
//    //        if (letters[i]==ch)
//    //        {
//    //            ispresent = true;

//    //        }
//    //        if(ispresent==true)
//    //        {
//    //            Console.WriteLine("Character is present in the string.");
//    //        }
//    //        else
//    //        {
//    //            Console.WriteLine("Character is not present in the string.");
//    //        }
//    //    }
//    //}
//    void duplicateimplement()
//    {
//        string state = "Maharashtra";
//        bool ispresent = false;

//        for (int i = 0; i < state.Length; i++)
//        {
//            for (int j = i + 1; j < state.Length; j++)
//            {
//                if (state[i] == state[j])
//                {
//                    ispresent = true;
//                }
//                if (ispresent == true)
//                {
//                    Console.WriteLine("Duplicate character is present in the string.");
//                }
//                else
//                {
//                    Console.WriteLine("Duplicate character is not present in the string.");
//                }
//            }
//        }

//    }
//}