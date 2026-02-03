
using App.Classes;
using App.Interfaces;

internal class Program
{
    static void Main()
    {
        IPayment payment = new PayPalPayment();
        payment.ProcessPayment();

        CreditCardPayment payment2 = new CreditCardPayment();
        payment2.ProcessPayment();
    }
}