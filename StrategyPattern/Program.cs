// Strategy: Giao diện cho các thuật toán thanh toán
public interface IPaymentStrategy
{
    void Pay(double amount);
}

// Concrete Strategy: Lớp CreditCardPayment đại diện cho thanh toán bằng thẻ tín dụng
public class CreditCardPayment : IPaymentStrategy
{
    public void Pay(double amount)
    {
        Console.WriteLine($"Thanh toan {amount} bang the tin dung.");
    }
}

// Concrete Strategy: Lớp PayPalPayment đại diện cho thanh toán bằng PayPal
public class PayPalPayment : IPaymentStrategy
{
    public void Pay(double amount)
    {
        Console.WriteLine($"Thanh toan {amount} bang PayPal.");
    }
}

// Concrete Strategy: Lớp CashPayment đại diện cho thanh toán bằng tiền mặt
public class CashPayment : IPaymentStrategy
{
    public void Pay(double amount)
    {
        Console.WriteLine($"Thanh toan {amount} bang tien mat.");
    }
}

// Context: Lớp Order đại diện cho đơn hàng
public class Order
{
    private IPaymentStrategy _paymentStrategy;

    public Order(IPaymentStrategy paymentStrategy)
    {
        _paymentStrategy = paymentStrategy;
    }

    public void SetPaymentStrategy(IPaymentStrategy paymentStrategy)
    {
        _paymentStrategy = paymentStrategy;
    }

    public void ProcessOrder(double amount)
    {
        _paymentStrategy.Pay(amount);
    }
}

// Client Code
class Program
{
    static void Main(string[] args)
    {
        // Tạo đơn hàng với phương thức thanh toán bằng thẻ tín dụng
        IPaymentStrategy creditCardPayment = new CreditCardPayment();
        Order order = new Order(creditCardPayment);
        order.ProcessOrder(250.00);

        // Thay đổi phương thức thanh toán sang PayPal
        IPaymentStrategy paypalPayment = new PayPalPayment();
        order.SetPaymentStrategy(paypalPayment);
        order.ProcessOrder(300.00);

        // Thay đổi phương thức thanh toán sang tiền mặt
        IPaymentStrategy cashPayment = new CashPayment();
        order.SetPaymentStrategy(cashPayment);
        order.ProcessOrder(150.00);
    }
}
