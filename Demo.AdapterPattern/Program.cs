// Giao diện (Target)
public interface IPaymentProcessor
{
    void ProcessPayment();
}

// Lớp không tương thích (Adaptee)
public class LegacyBank
{
    public void ExecuteTransaction()
    {
        Console.WriteLine("Transaction executed by LegacyBank");
    }
}

// Adapter chuyển đổi từ LegacyBank sang IPaymentProcessor
public class BankAdapter : IPaymentProcessor
{
    private readonly LegacyBank _legacyBank;

    public BankAdapter(LegacyBank legacyBank)
    {
        _legacyBank = legacyBank;
    }

    public void ProcessPayment()
    {
        // Chuyển lời gọi từ ProcessPayment thành ExecuteTransaction
        _legacyBank.ExecuteTransaction();
    }
}

// Client sử dụng giao diện IPaymentProcessor
class Program
{
    static void Main(string[] args)
    {
        // Tạo đối tượng LegacyBank
        LegacyBank legacyBank = new LegacyBank();

        // Sử dụng Adapter để chuyển đổi sang IPaymentProcessor
        IPaymentProcessor paymentProcessor = new BankAdapter(legacyBank);

        // Client gọi phương thức thông qua Adapter
        paymentProcessor.ProcessPayment();
    }
}
