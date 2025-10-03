using Quiz2Week13.Entities;
using Quiz2Week13.Infrastructure;
// ریپازیتوری تراکنش – پیاده‌سازی ارتباط تراکنش با دیتابیس
public class TransactionRepository : ITransactionRepository
{
    private readonly AppDbContext _context; // کانتکست دیتابیس

    public TransactionRepository(AppDbContext context)
    {
        _context = context;
    }

    public void Add(Transaction transaction) // اضافه کردن تراکنش جدید
    {
        _context.Transactions.Add(transaction);
        _context.SaveChanges();
    }

    public List<Transaction> GetByCardNumber(string cardNumber) // گرفتن تراکنش‌های مربوط به یک کارت
    {
        return _context.Transactions
            .Where(t => t.SourceCardNumber == cardNumber || t.DestinationCardNumber == cardNumber)
            .ToList();
    }
}