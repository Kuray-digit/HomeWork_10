using System;

namespace Program.Classes
{
    public class BankTransaction
    {
        private readonly DateTime time;
        private readonly decimal amount;

        public DateTime Time => time;
        public decimal Amount => amount;

        public BankTransaction(decimal amount)
        {
            this.time = DateTime.Now;
            this.amount = amount;
        }
    }
}
