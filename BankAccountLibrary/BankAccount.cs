
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;

namespace Program.Classes
{
    public class BankAccount : IDisposable
    {
        private static int lastAccountNumber = 0;

        private readonly string accountNumber;
        private decimal balance;
        private BankCards accountType;

        private readonly Queue transactions = new Queue();
        private bool disposed = false;

        public static string LogPath { get; set; } = "transactions.txt";

        public string AccountNumber => accountNumber;
        public decimal Balance => balance;

        public BankCards AccountType
        {
            get => accountType;
            set => accountType = value;
        }

        private static string GenerateAccountNumber()
        {
            lastAccountNumber++;
            return lastAccountNumber.ToString();
        }

        internal BankAccount()
        {
            accountNumber = GenerateAccountNumber();
            balance = 0;
            accountType = BankCards.current;
        }

        internal BankAccount(decimal initialBalance)
        {
            accountNumber = GenerateAccountNumber();
            balance = initialBalance;
            accountType = BankCards.current;
        }

        internal BankAccount(BankCards type)
        {
            accountNumber = GenerateAccountNumber();
            balance = 0;
            accountType = type;
        }

        internal BankAccount(decimal initialBalance, BankCards type)
        {
            accountNumber = GenerateAccountNumber();
            balance = initialBalance;
            accountType = type;
        }

        public static bool operator ==(BankAccount? left, BankAccount? right)
        {
            if (ReferenceEquals(left, right))
                return true;

            if (left is null || right is null)
                return false;

            return left.accountNumber == right.accountNumber
                && left.balance == right.balance
                && left.accountType == right.accountType;
        }

        public static bool operator !=(BankAccount? left, BankAccount? right)
        {
            return !(left == right);
        }

        public override bool Equals(object? obj)
        {
            if (obj is not BankAccount other)
                return false;

            return this == other;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(accountNumber, balance, accountType);
        }

        public override string ToString()
        {
            return $"Номер счета: {accountNumber}, " +
                   $"Баланс: {balance}, " +
                   $"Тип счета: {accountType}";
        }

        public void Deposit(decimal amount)
        {
            if (disposed)
            {
                Console.WriteLine("Ошибка: счет уже закрыт.");
                return;
            }

            if (amount <= 0)
            {
                Console.WriteLine("Сумма пополнения должна быть больше нуля.");
                return;
            }

            balance += amount;
            transactions.Enqueue(new BankTransaction(amount));

            Console.WriteLine(
                $"Счет {accountNumber} пополнен на {amount}. Баланс: {balance}");
        }

        public void Withdraw(decimal amount)
        {
            if (disposed)
            {
                Console.WriteLine("Ошибка: счет уже закрыт.");
                return;
            }

            if (amount <= 0)
            {
                Console.WriteLine("Сумма снятия должна быть больше нуля.");
                return;
            }

            if (amount > balance)
            {
                Console.WriteLine("Недостаточно средств на счете.");
                return;
            }

            balance -= amount;
            transactions.Enqueue(new BankTransaction(-amount));

            Console.WriteLine(
                $"Со счета {accountNumber} снято {amount}. Остаток: {balance}");
        }

        public void TransferTo(BankAccount targetAccount, decimal amount)
        {
            if (disposed || targetAccount.disposed)
            {
                Console.WriteLine("Ошибка: один из счетов закрыт.");
                return;
            }

            if (targetAccount == this)
            {
                Console.WriteLine("Нельзя перевести деньги на тот же счет.");
                return;
            }

            if (amount <= 0)
            {
                Console.WriteLine("Сумма перевода должна быть больше нуля.");
                return;
            }

            if (amount > balance)
            {
                Console.WriteLine("Недостаточно средств для перевода.");
                return;
            }

            balance -= amount;
            targetAccount.balance += amount;

            transactions.Enqueue(new BankTransaction(-amount));
            targetAccount.transactions.Enqueue(new BankTransaction(amount));

            Console.WriteLine(
                $"Перевод {amount} со счета {accountNumber} " +
                $"на счет {targetAccount.accountNumber} выполнен.");
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Номер счета: {accountNumber}");
            Console.WriteLine($"Баланс: {balance}");
            Console.WriteLine($"Тип счета: {accountType}");
            Console.WriteLine($"Количество операций: {transactions.Count}");
        }

        public void PrintTransactions()
        {
            Console.WriteLine($"--- Операции по счету {accountNumber} ---");

            if (transactions.Count == 0)
            {
                Console.WriteLine("Операций пока нет.");
                return;
            }

            foreach (BankTransaction transaction in transactions)
            {
                string kind = transaction.Amount >= 0
                    ? "пополнение"
                    : "снятие";

                Console.WriteLine(
                    $"{transaction.Time:dd.MM.yyyy HH:mm:ss} | " +
                    $"{kind} | {Math.Abs(transaction.Amount)}");
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposed)
                return;

            if (disposing)
            {
                try
                {
                    List<string> lines = new List<string>();

                    lines.Add($"=== Счет {accountNumber} ===");

                    if (transactions.Count == 0)
                    {
                        lines.Add("Операций нет.");
                    }
                    else
                    {
                        foreach (BankTransaction transaction in transactions)
                        {
                            string kind = transaction.Amount >= 0
                                ? "пополнение"
                                : "снятие";

                            lines.Add(
                                $"{transaction.Time:dd.MM.yyyy HH:mm:ss} | " +
                                $"{kind} | {Math.Abs(transaction.Amount)}");
                        }
                    }

                    lines.Add("");

                    File.AppendAllLines(LogPath, lines);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(
                        $"Ошибка записи в файл: {ex.Message}");
                }

                transactions.Clear();
            }

            disposed = true;
        }
    }
}
