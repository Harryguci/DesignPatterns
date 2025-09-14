public class InventoryService
{
    // Lớp này chịu trách nhiệm quản lý các tác vụ
    // liên quan đến kho hàng, như kiểm tra tính sẵn có của sản phẩm.
    public void CheckInventory(string productId)
    {
        Console.WriteLine($"Dang kiem tra hang ton kho cho san pham {productId}");
    }
}

public class PaymentService
{
    // Lớp này xử lý việc thanh toán,
    // bao gồm việc xác minh và thực hiện thanh toán.
    public void ProcessPayment(string paymentDetails)
    {
        Console.WriteLine($"Xu ly thanh toán voi phuong thuc: {paymentDetails}");
    }
}

public class ShippingService
{
    // Lớp này quản lý các hoạt động vận chuyển,
    // chẳng hạn như giao sản phẩm đến khách hàng.
    public void ShipProduct(string productId)
    {
        Console.WriteLine($"Van chuyen san pham {productId}");
    }
}

// Facade Class: Lớp Facade này đơn giản hóa quá trình đặt hàng bằng cách
//               phối hợp giữa các dịch vụ kho, thanh toán, và vận chuyển.
public class OrderFacade
{
    private readonly InventoryService _inventoryService;
    private readonly PaymentService _paymentService;
    private readonly ShippingService _shippingService;

    public OrderFacade()
    {
        _inventoryService = new InventoryService();
        _paymentService = new PaymentService();
        _shippingService = new ShippingService();
    }

    public void PlaceOrder(string productId, string paymentDetails)
    {
        Console.WriteLine("Dat hang...");
        _inventoryService.CheckInventory(productId);
        _paymentService.ProcessPayment(paymentDetails);
        _shippingService.ShipProduct(productId);
        Console.WriteLine("Dat hang THANH CONG!!");
    }
}

// Client Code
class Program
{
    static void Main(string[] args)
    {
        // Sử dụng Facade để đơn giản hóa quá trình đặt hàng
        OrderFacade orderFacade = new OrderFacade();
        orderFacade.PlaceOrder("12345", "CreditCard");
    }
}
