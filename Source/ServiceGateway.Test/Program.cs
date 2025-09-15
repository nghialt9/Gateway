using System;
using ServiceGateway.Library.Global;
using ServiceGateway.Test.Models;
using ServiceGateway.Test.Providers;

namespace ServiceGateway.Test
{
    internal class Program
    {
        private static void Main()
        {
            try
            {
                PaymentData payment = DataProvider.GetPaymentInfo("21310770");
                
                Console.WriteLine(payment);
            }
            catch (Exception exception)
            {
                Console.WriteLine(exception);
            }

            Console.Read();
        }
    }
}