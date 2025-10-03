
using Quiz2Week13.Entities;
using Quiz2Week13.Infrastructure;

public interface ICardRepository
{
    Card? GetByCardNumber(string cardNumber);
    void Update(Card card);                
    List<Card> GetAll();             
}
