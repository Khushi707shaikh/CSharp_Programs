using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

class Ecommerce
{
    public void ecommerce()
    {
        Console.WriteLine("Ecommerce:Amazon,Flipkart,Myntra");
    }
}
class Amazon : Ecommerce
{
    public Amazonsale()
    {
        Console.WriteLine("Amazon sale is going on");
    }
}
class myntra : Ecommerce
{
    public void myntrasale()
    {
        Console.WriteLine("Myntra sale is going on");
    }
}
class amazonpay : Ecommerce
{
    public void amazonpay()
    {
        Console.WriteLine("Payment  through amazon pay");
    }
}

 class Hybrid
    {
    public static void Main(string[] args)
    {
        amazonpay a1 = new amazonpay();
        a1.
    }
}

