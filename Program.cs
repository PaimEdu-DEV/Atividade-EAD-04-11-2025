
using System;

namespace RevisaoAula
{

    public class BankAccount
    {

        public string Name { get; }
        public decimal Balance { get; private set; }


        public BankAccount(string name, decimal initialBalance)
        {
            this.Name = name;
            this.Balance = initialBalance;
        }


        public void MakeDeposit(decimal amount)
        {
            if (amount <= 0)
            {
                
                Console.WriteLine("O valor do depósito deve ser positivo.");
            }
            else
            {
                this.Balance += amount;
                Console.WriteLine($"Depósito de {amount:C} realizado. Novo saldo: {this.Balance:C}");
            }
        }
    }


    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Rodando o exemplo da Conta Bancária...");

            // Criando uma instância da conta
            var account = new BankAccount("Edu", 100.0m);
            Console.WriteLine($"Conta de {account.Name} criada com saldo de {account.Balance:C}.");

            // Testando o método de depósito
            account.MakeDeposit(50.50m);

            // Testando o desafio (depósito negativo)
            account.MakeDeposit(-20.0m);
            
            Console.WriteLine("\nExercício concluído. Pressione Enter para sair.");
            Console.ReadLine();
        }
    }
}