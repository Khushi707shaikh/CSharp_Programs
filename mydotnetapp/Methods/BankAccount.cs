//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//class BankAccount
//    {
//    // Return type method
//    // double = return type
//    // balance and deposit = parameters
//    double CalculateBalance(double balance, double deposit)
//    {
//        // Add deposit to current balance
//        double newBalance = balance + deposit;

//        // Return the calculated balance
//        return newBalance;
//    }

//    static void Main()
//    {
//        // Take current balance from user
//        Console.Write("Enter current balance: ");
//        double balance = Convert.ToDouble(Console.ReadLine());

//        // Take deposit amount from user
//        Console.Write("Enter deposit amount: ");
//        double deposit = Convert.ToDouble(Console.ReadLine());

//        // Create object of BankAccount class
//        BankAccount account = new BankAccount();

//        // Call the method and store returned value
//        double finalBalance = account.CalculateBalance(balance, deposit);

//        // Display the returned result
//        Console.WriteLine("Updated Balance: " + finalBalance);
//    }
//}

