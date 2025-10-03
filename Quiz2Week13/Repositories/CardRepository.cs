using Quiz2Week13.Entities;
using Quiz2Week13.Infrastructure;

public class CardRepository : ICardRepository
{
    private readonly AppDbContext _context; // کانتکست دیتابیس

    public CardRepository(AppDbContext context)
    {
        _context = context;
    }

    public Card? GetByCardNumber(string cardNumber) // جستجوی کارت بر اساس شماره
    {
        return _context.Cards.FirstOrDefault(c => c.CardNumber == cardNumber);
    }

    public void Update(Card card) // بروزرسانی کارت (ذخیره تغییرات)
    {
        _context.Cards.Update(card);
        _context.SaveChanges();
    }

    public List<Card> GetAll() // گرفتن همه کارت‌ها
    {
        return _context.Cards.ToList();
    }
}