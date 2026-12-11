
using System;
using System.Collections.Generic;
using Program.Classes;

namespace Program.Models
{
    public class HomeWork8
    {
        public static string LogPath = "transactions.txt";

        static void Main(string[] args)
        {
            if (args.Length > 0 && !string.IsNullOrWhiteSpace(args[0]))
            {
                LogPath = args[0];
            }

            BankAccount.LogPath = LogPath;

            BankAccountFactory factory = new BankAccountFactory();

            bool running = true;

            while (running)
            {
                Console.WriteLine("\n========= БАНК =========");
                Console.WriteLine("1. Создать счет");
                Console.WriteLine("2. Показать все счета");
                Console.WriteLine("3. Пополнить счет");
                Console.WriteLine("4. Снять со счета");
                Console.WriteLine("5. Перевести между счетами");
                Console.WriteLine("6. Показать операции по счету");
                Console.WriteLine("7. Закрыть счет");
                Console.WriteLine("8. Проверить сравнение счетов");
                Console.WriteLine("0. Выход");

                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        CreateAccount(factory);
                        break;

                    case "2":
                        ShowAllAccounts(factory);
                        break;

                    case "3":
                        DepositToAccount(factory);
                        break;

                    case "4":
                        WithdrawFromAccount(factory);
                        break;

                    case "5":
                        TransferBetweenAccounts(factory);
                        break;

                    case "6":
                        ShowAccountTransactions(factory);
                        break;

                    case "7":
                        CloseAccount(factory);
                        break;

                    case "8":
                        TestAccountComparison(factory);
                        break;

                    case "0":
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Неверный выбор. Попробуйте снова.");
                        break;
                }
            }

            foreach (BankAccount account in factory.GetAllAccounts())
            {
                factory.CloseAccount(account.AccountNumber);
            }

            Console.WriteLine($"Проводки сохранены в файл: {LogPath}");
            Console.WriteLine("До свидания!");
        }

        static void CreateAccount(BankAccountFactory factory)
        {
            Console.Write("Введите начальный баланс: ");
            decimal initialBalance = ReadDecimal();

            Console.WriteLine("Выберите тип счета:");
            Console.WriteLine("1 - current");
            Console.WriteLine("2 - saving");
            Console.Write("Ваш выбор: ");

            int typeChoice = ReadInt();

            BankCards type = typeChoice == 2
                ? BankCards.saving
                : BankCards.current;

            string accountNumber =
                factory.CreateAccount(initialBalance, type);

            BankAccount? newAccount =
                factory.GetAccount(accountNumber);

            if (newAccount != null)
            {
                Console.WriteLine(
                    $"Создан счет {accountNumber}. " +
                    $"Баланс: {newAccount.Balance}. " +
                    $"Тип: {newAccount.AccountType}.");
            }
        }

        static void ShowAllAccounts(BankAccountFactory factory)
        {
            List<BankAccount> accounts = factory.GetAllAccounts();

            if (accounts.Count == 0)
            {
                Console.WriteLine("Счетов пока нет.");
                return;
            }

            Console.WriteLine("--- Все счета ---");

            for (int i = 0; i < accounts.Count; i++)
            {
                Console.WriteLine($"\n[{i + 1}]");
                accounts[i].PrintInfo();
            }
        }

        static void DepositToAccount(BankAccountFactory factory)
        {
            BankAccount? account =
                ChooseAccount(factory, "Выберите счет для пополнения");

            if (account == null)
                return;

            Console.Write("Введите сумму пополнения: ");
            decimal amount = ReadDecimal();

            account.Deposit(amount);
        }

        static void WithdrawFromAccount(BankAccountFactory factory)
        {
            BankAccount? account =
                ChooseAccount(factory, "Выберите счет для снятия");

            if (account == null)
                return;

            Console.Write("Введите сумму снятия: ");
            decimal amount = ReadDecimal();

            account.Withdraw(amount);
        }

        static void TransferBetweenAccounts(BankAccountFactory factory)
        {
            if (factory.GetAllAccounts().Count < 2)
            {
                Console.WriteLine(
                    "Для перевода необходимо как минимум два счета.");
                return;
            }

            BankAccount? from =
                ChooseAccount(factory, "Выберите счет ОТПРАВИТЕЛЯ");

            if (from == null)
                return;

            BankAccount? to =
                ChooseAccount(factory, "Выберите счет ПОЛУЧАТЕЛЯ");

            if (to == null)
                return;

            Console.Write("Введите сумму перевода: ");
            decimal amount = ReadDecimal();

            from.TransferTo(to, amount);
        }

        static void ShowAccountTransactions(BankAccountFactory factory)
        {
            BankAccount? account =
                ChooseAccount(factory, "Выберите счет для просмотра операций");

            if (account == null)
                return;

            account.PrintTransactions();
        }

        static void CloseAccount(BankAccountFactory factory)
        {
            Console.Write("Введите номер счета для закрытия: ");
            string accountNumber = Console.ReadLine() ?? "";

            if (factory.CloseAccount(accountNumber))
            {
                Console.WriteLine($"Счет {accountNumber} закрыт.");
            }
            else
            {
                Console.WriteLine(
                    $"Счет с номером {accountNumber} не найден.");
            }
        }

        // Проверка переопределенных операторов и методов
        static void TestAccountComparison(BankAccountFactory factory)
        {
            Console.WriteLine("\n--- Проверка сравнения счетов ---");

            string firstNumber =
                factory.CreateAccount(1000m, BankCards.current);

            string secondNumber =
                factory.CreateAccount(2000m, BankCards.saving);

            BankAccount? firstAccount = factory.GetAccount(firstNumber);
            BankAccount? secondAccount = factory.GetAccount(secondNumber);

            if (firstAccount == null || secondAccount == null)
            {
                Console.WriteLine("Не удалось создать счета для проверки.");
                return;
            }

            Console.WriteLine("\nПервый счет:");
            Console.WriteLine(firstAccount.ToString());

            Console.WriteLine("\nВторой счет:");
            Console.WriteLine(secondAccount.ToString());

            Console.WriteLine("\nПроверка оператора ==:");
            Console.WriteLine(
                $"Первый счет == первый счет: {firstAccount == firstAccount}");
            Console.WriteLine(
                $"Первый счет == второй счет: {firstAccount == secondAccount}");

            Console.WriteLine("\nПроверка оператора !=:");
            Console.WriteLine(
                $"Первый счет != второй счет: {firstAccount != secondAccount}");
            Console.WriteLine(
                $"Первый счет != первый счет: {firstAccount != firstAccount}");

            Console.WriteLine("\nПроверка Equals():");
            Console.WriteLine(
                $"Первый счет Equals(первый счет): " +
                $"{firstAccount.Equals(firstAccount)}");
            Console.WriteLine(
                $"Первый счет Equals(второй счет): " +
                $"{firstAccount.Equals(secondAccount)}");

            Console.WriteLine("\nПроверка GetHashCode():");
            Console.WriteLine(
                $"Хеш-код первого счета: {firstAccount.GetHashCode()}");
            Console.WriteLine(
                $"Хеш-код второго счета: {secondAccount.GetHashCode()}");
        }

        static BankAccount? ChooseAccount(
            BankAccountFactory factory,
            string prompt)
        {
            List<BankAccount> accounts = factory.GetAllAccounts();

            if (accounts.Count == 0)
            {
                Console.WriteLine(
                    "Счетов пока нет. Сначала создайте счет.");
                return null;
            }

            Console.WriteLine($"--- {prompt} ---");

            for (int i = 0; i < accounts.Count; i++)
            {
                Console.WriteLine($"\n[{i + 1}]");
                accounts[i].PrintInfo();
            }

            Console.Write("Введите номер счета из списка: ");
            int index = ReadInt();

            if (index < 1 || index > accounts.Count)
            {
                Console.WriteLine("Ошибка: счета с таким номером нет.");
                return null;
            }

            return accounts[index - 1];
        }

        static decimal ReadDecimal()
        {
            while (true)
            {
                string input = Console.ReadLine() ?? "";

                if (decimal.TryParse(input, out decimal result))
                {
                    return result;
                }

                Console.Write(
                    "Ошибка: введите корректное число. Попробуйте снова: ");
            }
        }

        static int ReadInt()
        {
            while (true)
            {
                string input = Console.ReadLine() ?? "";

                if (int.TryParse(input, out int result))
                {
                    return result;
                }

                Console.Write(
                    "Ошибка: введите целое число. Попробуйте снова: ");
            }
        }
    }
}
