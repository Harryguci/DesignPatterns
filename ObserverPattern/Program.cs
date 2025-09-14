// Subject: Lớp Stock đại diện cho chứng khoán
public class Stock
{
    private List<IInvestor> _investors = new List<IInvestor>();
    private string _symbol;
    private double _price;

    public Stock(string symbol, double price)
    {
        _symbol = symbol;
        _price = price;
    }

    public void Attach(IInvestor investor)
    {
        _investors.Add(investor);
    }

    public void Detach(IInvestor investor)
    {
        _investors.Remove(investor);
    }

    public void Notify()
    {
        foreach (var investor in _investors)
        {
            investor.Update(this);
        }
    }

    public double Price
    {
        get { return _price; }
        set
        {
            if (_price != value)
            {
                _price = value;
                Notify();
            }
        }
    }

    public string Symbol
    {
        get { return _symbol; }
    }
}

// Observer: Giao diện cho các nhà đầu tư
public interface IInvestor
{
    void Update(Stock stock);
}

// Concrete Observer: Lớp Investor đại diện cho nhà đầu tư
public class Investor : IInvestor
{
    private string _name;

    public Investor(string name)
    {
        _name = name;
    }

    public void Update(Stock stock)
    {
        Console.WriteLine($"[Thong bao] cho nha dau tu {_name}: Gia cua {stock.Symbol} đa thay doi thanh {stock.Price}");
    }
}

// Client Code
class Program
{
    static void Main(string[] args)
    {
        // Tạo chứng khoán
        Stock googleStock = new Stock("GOOG", 1200.00);
        Console.WriteLine($"Tao chung khoan: GOOG 1200.00");

        // Tạo các nhà đầu tư
        Investor investor1 = new Investor("Alice");
        Investor investor2 = new Investor("Bob");

        // Đăng ký các nhà đầu tư quan tâm đến chứng khoán
        googleStock.Attach(investor1);
        googleStock.Attach(investor2);

        // Thay đổi giá chứng khoán và thông báo cho các nhà đầu tư
        googleStock.Price = 1210.00;
        googleStock.Price = 1230.50;

        // Hủy đăng ký một nhà đầu tư
        googleStock.Detach(investor1);

        // Thay đổi giá chứng khoán và chỉ thông báo cho nhà đầu tư còn lại
        googleStock.Price = 1250.00;
    }
}
