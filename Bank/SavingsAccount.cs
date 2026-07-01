using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank
{
    public class SavingsAccount :BankAccount
    {

        public decimal InterestRate { get; private set; }

        public SavingsAccount(string owner, decimal interstrate)  :base(owner+"("+interstrate+"%)")
        {
            InterestRate = interstrate;
        }

        public override string Deposit(decimal amount)
        {

            if (amount < 0)
            {

                return " u can't deposit $ " + amount;
            }
            if (amount > 20000)
            {
                return " deposit  limit rached";
            }
            decimal interestamount = (InterestRate / 100) * amount;
            Balance += amount+interestamount;
            return " deposit succesfully ";
        }


    }
}
