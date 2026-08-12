using System;
using System.Collections.Generic;
using System.Text;

namespace practiceTask
{
    public class CreditCard : PaymentMethod
    {
        public CreditCard(decimal balance) : base(balance)
        {
        }
        private decimal limit;

        public CreditCard(decimal balance, decimal limit) : base(balance)
        {
            this.limit = limit; 
        }
        public override bool Charge(decimal amount)
        {
            if (Balance - amount < -limit)
                return false;

            Balance -= amount;
            return true; 
        }
    }
}
