using Quiz2Week13.Entities;
public interface IBankingService
{
    bool Authenticate(string cardNumber, string password);   
    bool Transfer(string sourceCardNumber, string destinationCardNumber, decimal amount); 
    List<Transaction> GetTransactions(string cardNumber); 
}
