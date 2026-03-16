using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReviewAssignment
{
    internal abstract class Customer(string first, string last) : ICustomer
    {
        public string FirstName { get; protected set; } = first;
        public string LastName { get; protected set; } = last;
        public decimal DiscountAmount { get; protected set; } = 0;
        public object DiscountType { get; } = type;
        public string Type { get; }

        protected int NumOfTransactions = 0;
        private static object type;

        public Customer(string first, string last, string type) : this(first, last)
        {
            Type = type;
        }


        //implemented abstractly
        public abstract void CalculateDiscountAmount();


        // implemented interface
        public void PrintName()
        {
            Console.WriteLine($"Customer Full Name : {FirstName}{LastName} - {DiscountType} ");
        }
            
        public void SetDiscountAmount(decimal discount)
        {
            DiscountAmount = discount;
          }
    }
}

