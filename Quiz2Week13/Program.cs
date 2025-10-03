using Quiz2Week13.Infrastructure;
using Quiz2Week13.LocalStorage;


using AppDbContext context = new AppDbContext();
ICardRepository cardRepo = new CardRepository(context);
ITransactionRepository transactionRepo = new TransactionRepository(context);
IBankingService bankingService = new BankingService(cardRepo, transactionRepo);
try
{
    Console.Clear();
    Main();
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
    Console.ReadKey();
    Main();
    
}



void Main()
{
    Console.Clear();
    Console.Write("Enter card number : ");
    string cardNumber = Console.ReadLine()!;
    Console.Write("Enter Password :");
    string password = Console.ReadLine()!;
   bool authenticate =bankingService.Authenticate(cardNumber, password);
    if (authenticate)
    {

        MenuCard();
        


    }
    else
    {
        Console.WriteLine(" card number or Password invalid ");
        Main();
    }

    
}

void TransferMony()
{
    Console.Clear();
    Console.WriteLine($"CardNumber : {InMemoryDb.Currentcurd.CardNumber}");
    Console.Write("Destination card numbe  : ");
    string cardNumber = Console.ReadLine()!;
    Console.Write("amount :");
    decimal amount = Convert.ToDecimal(Console.ReadLine())!;


    bankingService.Transfer(InMemoryDb.Currentcurd.CardNumber, cardNumber, amount);
    Console.WriteLine("Successful transaction");
    Console.ReadKey();
    
}
void showTransactin()
{
    Console.Clear();
    foreach (var transaction in bankingService.GetTransactions(InMemoryDb.Currentcurd.CardNumber))
    {

        
            Console.WriteLine("Transaction ID: " + transaction.TransactionId);
            Console.WriteLine("Source Card: " + transaction.SourceCardNumber);
            Console.WriteLine("Destination Card: " + transaction.DestinationCardNumber);
            Console.WriteLine("Amount: " + transaction.Amount+"$");
            Console.WriteLine("Date: " + transaction.TransactionDate);
            Console.WriteLine("Successful: " + transaction.IsSuccessful);
            Console.WriteLine(new string('-', 30)); // خط جداکننده برای خوانایی
      
    }
    Console.ReadKey();
    
}
void MenuCard()
{
    Console.Clear();
    Console.WriteLine("1.Transfer Mony");
    Console.WriteLine("2.show transactin");
    int choice = Convert.ToInt32(Console.ReadLine()!);
    switch (choice)
    {
        case 1: Console.Clear(); TransferMony(); break;
        case 2: Console.Clear(); showTransactin(); break;
    }
    Console.Clear();
    Console.WriteLine("1.Exit");
    Console.WriteLine("2.Continue");
    int select = int.Parse(Console.ReadLine()!);
    if (select == 1)
    {
        Main();
    }
    MenuCard();
}