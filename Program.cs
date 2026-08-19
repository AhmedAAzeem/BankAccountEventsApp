using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace BankAccountEventApp
{
    internal class Program
    {

        public class BankAccount
        {
            public event EventHandler<BankAccountEventArgs> BalanceDeposit;
            public event EventHandler<BankAccountEventArgs> BalanceWithdraw;
            public event EventHandler<EventArgs> BalanceLow;
            public string Name {get; set;}
            public decimal Balance {get; private set;}
            public decimal Threshold {get; private set;}
            public decimal MaxDeposit {get; private set;}
            public decimal MaxWithdraw {get; private set;}

            public BankAccount(string name, decimal beginningBalance, 
            decimal threshold, decimal maxDeposit, decimal maxWithdraw)
            {
                Name = name;
                Balance = beginningBalance;
                Threshold = threshold;
                MaxDeposit = maxDeposit;
                MaxWithdraw = maxWithdraw;
            }

            public void AddBalance(decimal amount)
            {
                Balance += amount;
            }

            public void SubtractBalance(decimal amount)
            {
                Balance -= amount;
            }

            
            public void OnLowBalance(object sender , EventArgs e)
            {
                BalanceLow?.Invoke(this, e);
            }

            public void OnBalanceDeposit(object sender, BankAccountEventArgs e)
            {
                
                BalanceDeposit?.Invoke(this, e);
                
            }
            public void OnBalanceWithdraw(object sender, BankAccountEventArgs e)
            {
                BalanceWithdraw?.Invoke(this, e);
            }
        }

        public class BankAccountEventHandler
        {
            private BankAccount _account;
            public BankAccountEventHandler(BankAccount account)
            {
                _account = account;
            }

            public void Withdraw(object sender, BankAccountEventArgs e)
            {
                if(e.Amount >_account.Balance)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Insufficient Fund.");
                    Console.ResetColor();
                    return;
                }

                _account.SubtractBalance(e.Amount);
                e.NewBalance = _account.Balance;
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"The amount {e.Amount} is withdrawn successfully. new balance is {e.NewBalance}");
                Console.ResetColor();
                return;
            }

            public void Deposit(object sender, BankAccountEventArgs e)
            {
                if(e.Amount > _account.MaxDeposit)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("The amount is exceeding the Maximum dposit amount.");
                    Console.ResetColor();
                    return;
                }

                if(e.Amount < 0)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("The amount should be positive");
                    Console.ResetColor();
                    return;
                }

                _account.AddBalance(e.Amount);
                e.NewBalance = _account.Balance;
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"The amount {e.Amount} is deposited successfully. new balance is {e.NewBalance}");
                Console.ResetColor();
                return;
            }

            public void LogOperation(object sender, EventArgs e)
            {   
                string path = @".\log.txt";
                if (!File.Exists(path))
                {
                    File.Create(path).Dispose();
                }

                string logMessage = $"A new Operation has been done on the account {_account.Name} at {DateTime.Now.Hour}:{DateTime.Now.Minute}:{DateTime.Now.Second}.\n";
                File.AppendAllText(path, logMessage);
                
                return;
            }

            public void CheckLowBalance(object sender, EventArgs e)
            {
                if (_account.Balance < _account.Threshold)
                {
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    Console.WriteLine($"[Alert] Dear {_account.Name}, your balance is below set threshold.");
                    Console.ResetColor();
                }
                return;
            }

            
        }

        public class BankAccountEventArgs : EventArgs
        {
            public decimal Amount {get; set;}
            public decimal NewBalance {get; set;}

            public BankAccountEventArgs(decimal amount)
            {
                Amount = amount;
            }
        }
            
        public static void Main(string[] args)
        {
            BankAccount account1 = new BankAccount("Ahmed", 100000, 10000, 70000, 20000);
            BankAccountEventHandler accountHandler = new BankAccountEventHandler(account1);
            
            account1.BalanceDeposit += accountHandler.Deposit;
            account1.BalanceWithdraw += accountHandler.Withdraw;
            account1.BalanceDeposit += accountHandler.LogOperation;
            account1.BalanceWithdraw += accountHandler.LogOperation;
            account1.BalanceLow += accountHandler.CheckLowBalance;
            account1.BalanceLow += accountHandler.LogOperation;
            string operation = "";
            
            while (operation != "e")
            {
                Console.WriteLine("Choose an operation Deposit/Withdraw");
                operation = Console.ReadLine();

                if (operation == "e")
                {
                    break;
                }
    
                Console.WriteLine("Enter an amount");
                decimal amount = decimal.Parse(Console.ReadLine());
    
                BankAccountEventArgs accountArgs = new BankAccountEventArgs(amount);
                
                
    
                if(operation.ToLower() == "d")
                {
                    account1.OnBalanceDeposit(account1, accountArgs);
                }
    
                else if (operation.ToLower() == "w")
                {
                    account1.OnBalanceWithdraw(account1, accountArgs);
                    account1.OnLowBalance(account1, EventArgs.Empty);
                }
                else
                {
                    Console.WriteLine("Enter a valid input");
                }

                
            }
            
            

        }
        }
        }

