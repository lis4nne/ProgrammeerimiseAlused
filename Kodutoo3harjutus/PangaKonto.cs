public class PangaKonto
{
    private double _balance = 0;

    public double Balance
    {
        get { return _balance; }
    }

    public const double MaxWithdraw = 1000;

    public void Deposit(double summa)
    {
        if (summa > 0)
        {
            _balance += summa;
        }
    }

    public void Withdraw(double summa)
    {
        if (summa <= 0)
        {
            Console.WriteLine("Vigane summa!");
        }
        else if (summa > MaxWithdraw)
        {
            Console.WriteLine("Väljamakse limiit on 1000 eurot!");
        }
        else if (summa > _balance)
        {
            Console.WriteLine("Kontol pole piisavalt raha!");
        }
        else
        {
            _balance -= summa;
        }
    }
}