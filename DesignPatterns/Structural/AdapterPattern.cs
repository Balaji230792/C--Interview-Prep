using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CBAInterviewPrep.DesignPatterns.Structural
{
    internal class AdapterPattern
    {
    }
    // Simulating Third party payment sdks
    public class Bhim 
    {
        public void pay()
        {
            Console.WriteLine("Paid Through Bhim");
        }
    }

    public class Paytm 
    {
        public void pay()
        {
            Console.WriteLine("Paid Through Paytm");
        }
    }

    // Creating Adapters for each gateway

    public interface IPaymentGateway
    {
        public void pay();
    }

    public class BhimAdapter : IPaymentGateway
    {
        public readonly Bhim _bhim = new();
        public void pay()
        {
            _bhim.pay();
        }
    }

    public class PaytmAdapter : IPaymentGateway
    {
        public readonly Paytm _paytm = new();
        public void pay()
        {
            _paytm.pay();
        }
    }


}
