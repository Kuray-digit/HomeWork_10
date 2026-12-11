
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Program.Models;

namespace Program.Classes
{
    public class BankAccount : IDisposable
    {
        private static int lastAccountNumber = 0;

        private string accountNumber;
        private decimal balance;
        private BankCards accountType;

        private Queue transactions = new Queue();

        private bool disposed = false;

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

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine($"Ошибка: сумма пополнения должна быть больше нуля (введено: {amount}).");
                return;
            }

            balance += amount;
            transactions.Enqueue(new BankTransaction(amount));

            Console.WriteLine($"Счет {accountNumber} пополнен на {amount}. Текущий баланс: {balance}");
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine($"Ошибка: сумма снятия должна быть больше нуля (введено: {amount}).");
                return;
            }

            if (amount > balance)
            {
                Console.WriteLine($"Ошибка: недостаточно средств. Запрошено: {amount}, доступно: {balance}.");
                return;
            }

            balance -= amount;
            transactions.Enqueue(new BankTransaction(-amount));

            Console.WriteLine($"Со счета {accountNumber} снято {amount}. Остаток: {balance}");
        }

        public void TransferTo(BankAccount targetAccount, decimal amount)
        {
            if (targetAccount == null)
            {
                Console.WriteLine("Ошибка: счет получателя не указан (null).");
                return;
            }

            if (targetAccount == this)
            {
                Console.WriteLine("Ошибка: нельзя перевести деньги на тот же самый счет.");
                return;
            }

            if (amount <= 0)
            {
                Console.WriteLine($"Ошибка: сумма перевода должна быть больше нуля (введено: {amount}).");
                return;
            }

            if (amount > balance)
            {
                Console.WriteLine($"Ошибка перевода: недостаточно средств на счете {accountNumber}. " +
                                  $"Запрошено: {amount}, доступно: {balance}.");
                return;
            }

            balance -= amount;
            targetAccount.balance += amount;

            transactions.Enqueue(new BankTransaction(-amount));
            targetAccount.transactions.Enqueue(new BankTransaction(amount));

            Console.WriteLine($"Перевод {amount} со счета {accountNumber} на счет {targetAccount.accountNumber} выполнен.");
            Console.WriteLine($"Баланс отправителя {accountNumber}: {balance}");
            Console.WriteLine($"Баланс получателя {targetAccount.accountNumber}: {targetAccount.balance}");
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

            foreach (BankTransaction t in transactions)
            {
                string kind = t.Amount >= 0 ? "пополнение" : "снятие";

                Console.WriteLine($"{t.Time:dd.MM.yyyy HH:mm:ss} | {kind} | {Math.Abs(t.Amount)}");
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
                        foreach (BankTransaction t in transactions)
                        {
                            string kind = t.Amount >= 0 ? "пополнение" : "снятие";

                            lines.Add($"{t.Time:dd.MM.yyyy HH:mm:ss} | {kind} | {Math.Abs(t.Amount)}");
                        }
                    }

                    lines.Add("");

                    File.AppendAllLines(HomeWork8.LogPath, lines);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка записи в файл: {ex.Message}");
                }

                transactions.Clear();
            }

            disposed = true;
        }
    }
}
