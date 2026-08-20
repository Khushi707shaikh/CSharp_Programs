//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;


//class Order
//{
//    // Parameterized method
//    // price, quantity and discount are parameters
//    void CalculateFinalAmount(double price, int quantity, double discount)
//    {
//        // Calculate the total price
//        double total = price * quantity;

//        // Calculate discount amount
//        double discountAmount = total * discount / 100;

//        // Subtract discount from total price
//        double finalAmount = total - discountAmount;

//        // Display the result
//        Console.WriteLine("Total Price: " + total);
//        Console.WriteLine("Discount: " + discountAmount);
//        Console.WriteLine("Final Amount: " + finalAmount);
//    }
    
//    public static void Main(string[] args)
//    {
//        Console.WriteLine("Parameterized Method Example");
//        Console.WriteLine("-----------------------------");
//        Console.WriteLine("enter the price:");
//        double price = Convert.ToDouble(Console.ReadLine());

//        Console.WriteLine("enter the quantity:");
//        int quantity = Convert.ToInt32(Console.ReadLine());

//        Console.WriteLine("enter the discount:");
//        double discount = Convert.ToDouble(Console.ReadLine());
//        // Create an object of Order class
//        Order o = new Order();

//        // Call the parameterized method
//        // 1500 → price
//        // 3    → quantity
//        // 10   → discount
//        o.CalculateFinalAmount(price, quantity, discount);
//    }
//}

    

