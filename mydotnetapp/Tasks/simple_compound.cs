//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

// class simple_compound
//    {
//        public static void Main(string[] args)
//    {
//        //🏦 1. Bank Loans

//        //When you take a personal loan, home loan, or car loan, interest is calculated on the borrowed amount.

//        //Example:
//        //You borrow ₹1,00,000 at 10 % interest for 2 years.The bank calculates how much interest you need to pay.
//        // Prompt the user to enter the principal amount
//        Console.WriteLine("Enter the principal amount:");
//        double principal = Convert.ToDouble(Console.ReadLine());
//        //Take the Rate of interest and time period from the user
//        Console.WriteLine("Enter the rate of interest (in percentage):");
//        double rate = Convert.ToDouble(Console.ReadLine());
//        //Take the time period from the user
//        Console.WriteLine("Enter the time period (in years):");
//        double time = Convert.ToDouble(Console.ReadLine());
//        //Calculate simple interest
//        //Formula for simple interest: SI = (P * R * T) / 100
//        double simpleInterest = (principal * rate * time) / 100;
//        //Calculate compound interest
//        //Formula for compound interest: CI = P * (1 + R/100)^T - P
//        double compoundInterest = principal * Math.Pow((1 + rate / 100), time) - principal;
//        //Display the Simple Interest
//        Console.WriteLine("Simple Interest: " + simpleInterest);
//        //Display the Compound Interest
//        Console.WriteLine("Compound Interest: " + compoundInterest);
//    }
//    }

