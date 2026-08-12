using System;
using System.Collections.Generic;
using System.Text;

namespace practiceTask
{
    public class DebitCard : PaymentMethod
    {
        public DebitCard(decimal balance) : base(balance)
        {

        }
    }
}
