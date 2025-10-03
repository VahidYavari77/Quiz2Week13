using Quiz2Week13.Entities;

public interface ITransactionRepository
{
    void Add(Transaction transaction);           
    List<Transaction> GetByCardNumber(string cardNumber);
}