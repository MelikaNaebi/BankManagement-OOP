using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank
{
    public class BankAccount
    {
       
        public string Owner {  get; set; }

        public Guid AcouuntNumber { get; set; }

        public decimal Balance { get; protected set; }


        public BankAccount(string owner)
        {
            Owner = owner;
            AcouuntNumber = Guid.NewGuid();
            Balance = 0;
        }

        public virtual string Deposit(decimal amount) {

            if (amount < 0) {

                return " u can't deposit $ " + amount;
            }
            if (amount >20000)
            {
                return " deposit  limit rached";
            }
            Balance += amount;
            return " deposit succesfully ";
        }

        public string Withdraw(decimal amount)
        {

            if (amount <= 0)
            {

                return " u can't Withdraw $ " + amount;
            }
            if (amount > Balance)
            {
                return " u can't Withdraw more than your balance";
            }
            Balance -= amount;
            return " Withdraw succesfully ";
        }

    }
}
