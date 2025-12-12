using System;
using System.Globalization;
using System.Reflection.Metadata;
using System.Security.Cryptography.X509Certificates;
using System.Transactions;

namespace MyApp
{
    public class DuplicateAccountNumberException : Exception
    {
        public DuplicateAccountNumberException(string message) : base(message) { }
    }
    public class NegativeDepositeException : Exception
    {
        public NegativeDepositeException(string message) : base(message) { }
    }
    public class ZeroDepositException : Exception {
        public ZeroDepositException(string message) : base(message) { } 
    }
    public class InsufficientBalanceException : Exception
    {
        public InsufficientBalanceException(string message) : base(message) { }
    }
    public class SavingInitialFundException : Exception
    {
        public SavingInitialFundException(string message) : base(message) { }
    }
    public class CurrentInitialFundException : Exception
    {
        public CurrentInitialFundException(string message) : base(message) { }
    }
    public abstract class BankAccount
    {
        public int AccountNumber { get; set; }
        public string AccountHolderName { get; set; }
        public decimal Balance { get; protected set; }

        public BankAccount(int accountNumber, string accountHolderName, decimal initialBalance)
        {
            AccountNumber = accountNumber;
            AccountHolderName = accountHolderName;
            Balance = initialBalance;
        }
        public abstract void Deposit(decimal amount);
        public abstract void Withdraw(decimal amount);
        public abstract void CheckBalance();
    } 
    public class SavingAccount : BankAccount
    {
        private const decimal MinimumBalance = 100;
        public SavingAccount(int accountNumber, string accountHolderName, decimal initialBalance) : base(accountNumber, accountHolderName, initialBalance)
        { 
            if (initialBalance < 500)
            {
                throw new SavingInitialFundException("The minimum initial fund for savings account should be atleast 500.");
            }
        }
        public override void Deposit(decimal amount)
            {
                if (amount == 0)
                {
                    throw new ZeroDepositException("Deposit Denied : Amount cannot be 0.");
                }
                else if (amount < 0)
                {
                    throw new NegativeDepositeException("Deposit Denied : Amount cannot be Negative");
                }
                    Balance += amount;
                Console.WriteLine("Deposited : " + amount + " ---> savings account.\nNew    balance : " + Balance);
            }
        public override void Withdraw(decimal amount)
        {
            if (Balance - amount < MinimumBalance)
            {
                throw new InsufficientBalanceException("Withdrawl denied...Saving account must maintain minimum of 100.");
            }
            Balance -= amount;
            Console.WriteLine("Withdrew : " + amount + " ---> saving account.\nNew Balance : " + Balance);
        }
        public override void CheckBalance()
        {
            Console.WriteLine("Saving account balance : " + Balance);
        }
    }
    public class CurrentAccount : BankAccount
    {
        private const decimal OverDraft = -500;
        public CurrentAccount(int accountNumber, string accountHolderName, decimal initialBalance) : base(accountNumber, accountHolderName, initialBalance) 
        {
            if (initialBalance < 1000)
            {
                throw new CurrentInitialFundException("The minimum initial fund for current account should be atleas 1000.");
            }
        }
        public override void Deposit(decimal amount)
        {
            if (amount == 0)
            {
                throw new ZeroDepositException("Deposit Denied : Amount cannot be 0.");
            }
            else if (amount < 0)
            {
                throw new NegativeDepositeException("Deposit Denied : Amount cannot be NEGATIVE.");
            }
            Balance += amount;
            Console.WriteLine("Deposited : " + amount + " ---> current account.\nNew Balance : " + Balance);
        }
        public override void Withdraw(decimal amount)
        {
            if (Balance - amount < OverDraft)
            {
                throw new InsufficientBalanceException("Withdrawl Denied...Current account overdraft limit exceeded.");
            }
            Balance -= amount;
            Console.WriteLine("Withdrew : " + amount + " ---> current account.\nNew Balance : " + Balance);
        }
        public override void CheckBalance()
        {
            Console.WriteLine("Current Account Balance : " + Balance);
        }
    }
    public class AccountFactory
    {
        public static BankAccount CreateAccount(string accountType, string accountHolderName, int accountNumber, decimal initialBalance)
        {
            if (accountType.ToLower() == "savings")
            {
                return new SavingAccount(accountNumber, accountHolderName, initialBalance);
            }
            else if (accountType.ToLower() == "current")
            {
                return new CurrentAccount(accountNumber, accountHolderName, initialBalance);
            }
            else
            {
                throw new ArgumentException("INVALID ACCOUNT TYPE!");
            }
        }
    }
    public class Program
    {
        static void Main(string[] args)
        {
            try
            {
                List<BankAccount> accounts = new List<BankAccount>();
                
                Console.WriteLine("Welcome to the Banking System!");
                Console.Write("Enter the number of account you want to make : ");
                int numberOfAccount = Convert.ToInt32(Console.ReadLine());

                for (int i = 0; i < numberOfAccount; i++)
                {
                    Console.WriteLine("\nCreating Account #" + (i + 1));

                    Console.Write("Enter Account Holder name : ");
                    string? accountHolderName = Console.ReadLine();

                    int accountNumber;
                    while (true)
                    {
                        try
                        {
                            Console.Write("Enter a unique Account Number : ");
                            accountNumber = Convert.ToInt32(Console.ReadLine());
                            if (accounts.Exists(a => a.AccountNumber == accountNumber))
                            {
                                throw new DuplicateAccountNumberException("The account number already exists. Please enter a unique account number.");
                            }
                            break;
                        }
                        catch (DuplicateAccountNumberException ex)
                        {
                            Console.WriteLine("ERROR : " + ex.Message);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("ERROR : " + ex.Message);
                        }
                    }

                    Console.Write("Enter account type (Savings/Current) : ");
                    string? accountType = Console.ReadLine();

                    decimal initialBalance;

                    try
                    {
                        if (accountType.ToLower() == "savings")
                        {
                            Console.Write("Enter Initial Fund for Savings Account(Minimun Fund : 500) : ");
                            initialBalance = Convert.ToInt32(Console.ReadLine());
                        }
                        else if (accountType.ToLower() == "current")
                        {
                            Console.Write("Enter Initial Fund for Current Account(Minimun Fund : 1000) : ");
                            initialBalance = Convert.ToInt32(Console.ReadLine());
                        }
                        else
                        {
                            throw new ArgumentException("Invalid account type. Enter either Savings or current while making selection.");
                        }

                        BankAccount account = AccountFactory.CreateAccount(accountType, accountHolderName, accountNumber, initialBalance);
                        accounts.Add(account);
                        Console.WriteLine(accountType + " account created successfully");
                    }
                    catch (SavingInitialFundException ex)
                    {
                        Console.WriteLine("ERROR : " + ex.Message);
                        i--;
                    }
                    catch (CurrentInitialFundException ex)
                    {
                        Console.WriteLine("ERROR : " + ex.Message);
                        i--;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("ERROR : " + ex.Message);
                        i--;
                    }

                }

                while (true)
                {
                    Console.WriteLine("\nAvailable Accounts : \n");
                    foreach (var account in accounts)
                    {
                        Console.WriteLine("Account Number : " + account.AccountNumber + " <--------> Account Name : " + account.AccountHolderName);
                    }

                    Console.Write("\nEnter the Account Number of account you want to access or type (EXIT to quit) : ");
                    string? input = Console.ReadLine();
                    if (input.ToLower() == "exit")
                    {
                        Console.WriteLine("Exiting the menu....");
                        break;
                    }

                    int selectedAccountNumber;
                    if (!int.TryParse(input, out selectedAccountNumber))
                    {
                        Console.WriteLine("INVALID INPUT....Please enter a valid Account Number");
                        continue;
                    }
                    BankAccount? selectedAccount = accounts.Find(a => a.AccountNumber == selectedAccountNumber);
                    if (selectedAccount == null)
                    {
                        Console.WriteLine("Account not found. Please try again");
                        continue;
                    }
                    while (true)
                    {
                        Console.WriteLine("\nSelected Account --> " + " Name : " + selectedAccount.AccountHolderName + " || Account Number : " + selectedAccount.AccountNumber);
                        Console.WriteLine("\nSelect Action : ");
                        Console.WriteLine("1. Deposit Money");
                        Console.WriteLine("2. Withdraw Money");
                        Console.WriteLine("3. Check Balance");
                        Console.WriteLine("4. Exit\n");

                        Console.Write("Enter your choice : ");
                        string? choice = Console.ReadLine(); 
                        
                        if (choice == "1")
                        {
                            try
                            {
                                Console.Write("Enter the amount you want to deposit : ");
                                decimal d = Convert.ToDecimal(Console.ReadLine());
                                selectedAccount.Deposit(d);
                            }
                            catch (ZeroDepositException e)
                            {
                                Console.WriteLine(e.Message);
                            }
                            catch (NegativeDepositeException e)
                            {
                                Console.WriteLine(e.Message);
                            }
                        }
                        else if (choice == "2")
                        {
                            try
                            {
                                decimal w;
                                Console.Write("Enter the Amount you want to withdraw : ");
                                w = Convert.ToDecimal(Console.ReadLine());
                                selectedAccount.Withdraw(w);
                            }
                            catch (InsufficientBalanceException e)
                            {
                                Console.WriteLine(e.Message);
                            }
                        }
                        else if (choice == "3")
                        {
                            selectedAccount.CheckBalance();
                        }
                        else if (choice == "4")
                        {
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Invalid choice. Please try again.");
                        }
                    }                                         
                }    
            }
            catch (Exception ex)
            {
                Console.WriteLine("An unexpected error has occured : " + ex.Message);
            }
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }    
    }
}