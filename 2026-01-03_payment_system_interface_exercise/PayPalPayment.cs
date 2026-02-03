using App.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace App.Classes
{
    internal class PayPalPayment : IPayment
    {
        public void ProcessPayment()
        {
            Console.WriteLine("PayPal payment processed");
        }
    }
}
