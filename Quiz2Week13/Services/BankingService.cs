using Quiz2Week13.Entities;
using Quiz2Week13.LocalStorage;


public class BankingService : IBankingService
{
    private readonly ICardRepository _cardRepo;               // ریپازیتوری کارت
    private readonly ITransactionRepository _transactionRepo; // ریپازیتوری تراکنش

    // لیست برای ذخیره کارت‌هایی که پسوردشون اشتباه وارد شده
    private readonly List<(string CardNumber, int FailedCount)> _failedAttempts
        = new List<(string, int)>();

    public BankingService(ICardRepository cardRepo, ITransactionRepository transactionRepo)
    {
        _cardRepo = cardRepo;
        _transactionRepo = transactionRepo;
    }

    // متد پیدا کردن کارت در لیست
    private (string CardNumber, int FailedCount)? GetFailedAttempt(string cardNumber)
    {
        return _failedAttempts.FirstOrDefault(f => f.CardNumber == cardNumber);
    }

    // متد بروزرسانی دفعات خطا
    private void UpdateFailedAttempt(string cardNumber, bool reset = false)
    {
        var item = _failedAttempts.FirstOrDefault(f => f.CardNumber == cardNumber);

        if (item.CardNumber == null) // اگر وجود نداشت اضافه کن
        {
            _failedAttempts.Add((cardNumber, reset ? 0 : 1));
        }
        else
        {
            _failedAttempts.Remove(item);
            _failedAttempts.Add((cardNumber, reset ? 0 : item.FailedCount + 1));
        }
    }

    // احراز هویت
    public bool Authenticate(string cardNumber, string password)
    {
        var card = _cardRepo.GetByCardNumber(cardNumber);
        InMemoryDb.Currentcurd = card;

        if (card == null || !card.IsActive) throw new Exception("Your card is blocked");

        if (card.Password == password) // رمز درست
        {
            UpdateFailedAttempt(cardNumber, reset: true); // ریست دفعات خطا
            return true;
        }
        else
        {
            UpdateFailedAttempt(cardNumber); // یکی اضافه بشه

            var failed = GetFailedAttempt(cardNumber);
            if (failed.HasValue && failed.Value.FailedCount >= 3)
            {
                card.IsActive = false; // کارت بلاک
                _cardRepo.Update(card);
            }

            throw new Exception("Your card has been blocked");
        }
    }

    // انتقال وجه
    public bool Transfer(string sourceCardNumber, string destinationCardNumber, decimal amount)
    {
        if (amount <= 0) return false;
        if (sourceCardNumber.Length != 16 || destinationCardNumber.Length != 16) return false;

        var sourceCard = _cardRepo.GetByCardNumber(sourceCardNumber);
        var destCard = _cardRepo.GetByCardNumber(destinationCardNumber);

        if (sourceCard == null || destCard == null) return false;
        if (!sourceCard.IsActive || !destCard.IsActive) return false;
        if (sourceCard.Balance < (float)amount) return false;

        // تغییر موجودی‌ها
        sourceCard.Balance -= (float)amount;
        destCard.Balance += (float)amount;

        _cardRepo.Update(sourceCard);
        _cardRepo.Update(destCard);

        // ذخیره تراکنش
        Transaction transaction =new Transaction()
        {
            SourceCardNumber = sourceCardNumber,
            DestinationCardNumber = destinationCardNumber,
            Amount = (float)amount,
            IsSuccessful = true,
            TransactionDate = DateTime.Now,
            SourceCardId = sourceCard.Id,
            DestinationCardId = destCard.Id
        };

        _transactionRepo.Add(transaction);

        return true;
    }

    // لیست تراکنش‌های یک کارت
    public List<Transaction> GetTransactions(string cardNumber)
    {
        return _transactionRepo.GetByCardNumber(cardNumber);
    }
}
