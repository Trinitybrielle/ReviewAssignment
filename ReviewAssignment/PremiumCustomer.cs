using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReviewAssignment
{
    internal class PremiumCustomer : Customer
    {
        public PremiumCustomer(string first, string last, string type = "Premium" ) : base (first, last)              
  {
        }

        public override void CalculateDiscountAmount()
        {
            throw new NotImplementedException();
        }
    }
}
