using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Xml.Linq;

namespace CsharpVS
{
    internal class bankingmanagementsystem
    {
       public abstract class debitcard
        {
            public string name;
            public double accountnumber;
            public double balance;
            public double widthdraw;
            public double deposit;
            public abstract void account();
        }
        public class savingaccount : debitcard
        {
            public override void account()
            {
                Console.WriteLine($"Account Holder: {name}");
                Console.WriteLine($"Account Number: {accountnumber}");
                Console.WriteLine($"Balance: {balance}");
            }
            public savingaccount(string name, double accountnumber, double balance)
            {
                this.name = name;
                this.accountnumber = accountnumber;
                this.balance = balance;
                
            }
        
        }
        private class RecieveORSendMoney : savingaccount
        {
            public RecieveORSendMoney(string name, double accountnumber, double balance) : base(name, accountnumber, balance)
            {
            }
            public void SendMoney(double amount)
            {
                if (amount <= balance)
                {
                    balance -= amount;
                    Console.WriteLine($"Successfully sent {amount} to the recipient.");
                }
                else
                {
                    Console.WriteLine("Insufficient balance.");
                }
            }
            public void ReceiveMoney(double amount)
            {
                balance += amount;
                Console.WriteLine($"Successfully received {amount} from the sender.");
            }
        }
        public static void Run()
        {
            Console.WriteLine(" baking management system ");
            Console.WriteLine("---------_________---------- ");
            Console.WriteLine("HBL BANK");
            Console.WriteLine("1 SENT MONEY");
            Console.WriteLine("2 RECIEVE MONEY");
            Console.WriteLine("3 WITHDRAW MONEY");
            Console.WriteLine("4 DEPOSIT MONEY");

            string name = "";
            double accountnumber = 0;
            double balance = 0;
            savingaccount account = null;

            do
            {
                Console.WriteLine("enter your choice: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        {
                            Console.WriteLine("Enter your name: ");
                            name = Console.ReadLine();
                            Console.WriteLine("Enter your account number: ");
                            accountnumber = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Enter your balance: ");
                            balance = Convert.ToDouble(Console.ReadLine());
                            account = new savingaccount(name, accountnumber, balance);
                            account.account();
                            RecieveORSendMoney sendAccount = new RecieveORSendMoney(name, accountnumber, balance);
                            Console.WriteLine("Enter the amount to send: ");
                            double sendAmount = Convert.ToDouble(Console.ReadLine());
                            sendAccount.SendMoney(sendAmount);
                            break;
                        }
                    case "2":
                        {
                            Console.WriteLine("Enter your name: ");
                            name = Console.ReadLine();
                            Console.WriteLine("Enter your account number: ");
                            accountnumber = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Enter your balance: ");
                            balance = Convert.ToDouble(Console.ReadLine());
                            RecieveORSendMoney receiveAccount = new RecieveORSendMoney(name, accountnumber, balance);
                            Console.WriteLine("Enter the amount to receive: ");
                            double receiveAmount = Convert.ToDouble(Console.ReadLine());
                            receiveAccount.ReceiveMoney(receiveAmount);
                            break;
                        }
                    case "3":
                        {
                            Console.WriteLine("Enter your name: ");
                            name = Console.ReadLine();
                            Console.WriteLine("Enter your account number: ");
                            accountnumber = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Enter your balance: ");
                            balance = Convert.ToDouble(Console.ReadLine());
                            account = new savingaccount(name, accountnumber, balance);
                            Console.WriteLine("Enter the amount to withdraw: ");
                            double withdrawAmount = Convert.ToDouble(Console.ReadLine());
                            if (withdrawAmount <= balance)
                            {
                                balance -= withdrawAmount;
                                Console.WriteLine($"Successfully withdrew {withdrawAmount}. New balance: {balance}");
                            }
                            else
                            {
                                Console.WriteLine("Insufficient balance.");
                            }
                            break;
                        }
                    case "4":
                        {
                            Console.WriteLine("Enter your name: ");
                            name = Console.ReadLine();
                            Console.WriteLine("Enter your account number: ");
                            accountnumber = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Enter your balance: ");
                            balance = Convert.ToDouble(Console.ReadLine());
                            account = new savingaccount(name, accountnumber, balance);
                            Console.WriteLine("enter the amount to deposit ");
                            double depositAmount = Convert.ToDouble(Console.ReadLine());
                            account.balance += depositAmount;
                            Console.WriteLine($"Successfully deposited {depositAmount}. New balance: {account.balance}");
                            break;
                        }
                    case "exit":
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }

                Console.WriteLine("");
            } while (true); 

        }
    }
}
