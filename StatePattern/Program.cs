// Khái niệm
// State Pattern là một mẫu thiết kế thuộc nhóm Behavioral Patterns (Mẫu thiết kế hành vi), cho phép đối tượng thay đổi hành vi của nó khi trạng thái nội bộ thay đổi.
// Mẫu này cho phép trạng thái của đối tượng được thay đổi linh hoạt mà không cần sử dụng quá nhiều câu lệnh điều kiện phức tạp (như if-else hoặc switch-case).

// Bài toán
// Vấn đề thực tế: Quản lý trạng thái của máy bán hàng tự động.
// Máy bán hàng tự động có thể có nhiều trạng thái khác nhau như: Chờ tiền (Waiting for Money), Đã nhận tiền (Has Money), và Đang bán hàng (Dispensing). Mẫu State sẽ giúp quản lý các trạng thái này và chuyển đổi một cách dễ dàng khi có sự kiện xảy ra.

// State: Giao diện cho các trạng thái của máy bán hàng
public interface IState
{
    void InsertMoney();
    void EjectMoney();
    void SelectProduct();
    void Dispense();
}

// Concrete State: Lớp WaitingForMoney đại diện cho trạng thái chờ tiền
public class WaitingForMoney : IState
{
    private readonly VendingMachine _vendingMachine;

    public WaitingForMoney(VendingMachine vendingMachine)
    {
        _vendingMachine = vendingMachine;
    }

    public void InsertMoney()
    {
        Console.WriteLine("Tien da duoc chen vao.");
        _vendingMachine.SetState(_vendingMachine.HasMoneyState);
    }

    public void EjectMoney()
    {
        Console.WriteLine("Khong co tien de tra lai.");
    }

    public void SelectProduct()
    {
        Console.WriteLine("Ban can chen tien truoc khi chon san pham.");
    }

    public void Dispense()
    {
        Console.WriteLine("Khong the ban hang khi chua co tien.");
    }
}

// Concrete State: Lớp HasMoney đại diện cho trạng thái đã nhận tiền
public class HasMoney : IState
{
    private readonly VendingMachine _vendingMachine;

    public HasMoney(VendingMachine vendingMachine)
    {
        _vendingMachine = vendingMachine;
    }

    public void InsertMoney()
    {
        Console.WriteLine("Tien da duoc chen, vui long chon san pham.");
    }

    public void EjectMoney()
    {
        Console.WriteLine("Tien da đuoc tra lai.");
        _vendingMachine.SetState(_vendingMachine.WaitingForMoneyState);
    }

    public void SelectProduct()
    {
        Console.WriteLine("San pham da duoc chon.");
        _vendingMachine.SetState(_vendingMachine.DispensingState);
    }

    public void Dispense()
    {
        Console.WriteLine("Khong the ban hang truoc khi chon san pham.");
    }
}

// Concrete State: Lớp Dispensing đại diện cho trạng thái đang bán hàng
public class Dispensing : IState
{
    private readonly VendingMachine _vendingMachine;

    public Dispensing(VendingMachine vendingMachine)
    {
        _vendingMachine = vendingMachine;
    }

    public void InsertMoney()
    {
        Console.WriteLine("Vui long doi, dang ban hang.");
    }

    public void EjectMoney()
    {
        Console.WriteLine("Khong the tra lai tien, dang ban hang.");
    }

    public void SelectProduct()
    {
        Console.WriteLine("Dang ban hang, vui long doi.");
    }

    public void Dispense()
    {
        Console.WriteLine("San pham cua ban da duoc ban ra.");
        _vendingMachine.SetState(_vendingMachine.WaitingForMoneyState);
    }
}

// Context: Lớp VendingMachine đại diện cho máy bán hàng tự động
public class VendingMachine
{
    public IState WaitingForMoneyState { get; private set; }
    public IState HasMoneyState { get; private set; }
    public IState DispensingState { get; private set; }

    private IState _currentState;

    public VendingMachine()
    {
        WaitingForMoneyState = new WaitingForMoney(this);
        HasMoneyState = new HasMoney(this);
        DispensingState = new Dispensing(this);

        _currentState = WaitingForMoneyState;
    }

    public void SetState(IState state)
    {
        _currentState = state;
    }

    public void InsertMoney()
    {
        _currentState.InsertMoney();
    }

    public void EjectMoney()
    {
        _currentState.EjectMoney();
    }

    public void SelectProduct()
    {
        _currentState.SelectProduct();
    }

    public void Dispense()
    {
        _currentState.Dispense();
    }
}

// Client Code
class Program
{
    static void Main(string[] args)
    {
        // Tạo đối tượng máy bán hàng tự động
        VendingMachine vendingMachine = new VendingMachine();
        
        // Chèn tiền vào máy
        vendingMachine.InsertMoney();

        // Chọn sản phẩm
        vendingMachine.SelectProduct();

        // Nhận sản phẩm
        vendingMachine.Dispense();
    }
}
