// Khái niệm
// Command Pattern là một mẫu thiết kế thuộc nhóm Behavioral Patterns (Mẫu thiết kế hành vi), được sử dụng để đóng gói các yêu cầu hoặc lệnh thành các đối tượng riêng biệt.
// Điều này cho phép chúng ta tham số hóa các đối tượng với các yêu cầu khác nhau, trì hoãn hoặc xếp lịch thực hiện chúng, và hỗ trợ việc hoàn tác (undo) lệnh khi cần thiết.

// Bài toán
// Vấn đề thực tế: Quản lý các thao tác điều khiển thiết bị thông minh trong một ngôi nhà thông minh.
// Hệ thống cần hỗ trợ nhiều loại thiết bị như đèn, quạt, điều hòa, và các thao tác như bật, tắt. Mẫu Command sẽ giúp đóng gói các thao tác này thành các đối tượng lệnh riêng biệt để dễ dàng quản lý và điều khiển.

// Command: Giao diện cho các lệnh
public interface ICommand
{
    void Execute();
    void Undo();
}

// Concrete Command: Lớp TurnOnLightCommand để bật đèn
public class TurnOnLightCommand : ICommand
{
    private readonly Light _light;

    public TurnOnLightCommand(Light light)
    {
        _light = light;
    }

    public void Execute()
    {
        _light.TurnOn();
    }

    public void Undo()
    {
        _light.TurnOff();
    }
}

// Concrete Command: Lớp TurnOffLightCommand để tắt đèn
public class TurnOffLightCommand : ICommand
{
    private readonly Light _light;

    public TurnOffLightCommand(Light light)
    {
        _light = light;
    }

    public void Execute()
    {
        _light.TurnOff();
    }

    public void Undo()
    {
        _light.TurnOn();
    }
}

// Receiver: Lớp Light đại diện cho đèn
public class Light
{
    public void TurnOn()
    {
        Console.WriteLine("Den da duoc bat.");
    }

    public void TurnOff()
    {
        Console.WriteLine("Den da duoc tat.");
    }
}

// Invoker: Lớp RemoteControl để điều khiển các lệnh
public class RemoteControl
{
    private ICommand _command;

    public void SetCommand(ICommand command)
    {
        _command = command;
    }

    public void PressButton()
    {
        _command.Execute();
    }

    public void PressUndo()
    {
        _command.Undo();
    }
}

// Client Code
class Program
{
    static void Main(string[] args)
    {
        // Tạo đối tượng đèn
        Light livingRoomLight = new Light();

        // Tạo các lệnh bật và tắt đèn
        ICommand turnOnLight = new TurnOnLightCommand(livingRoomLight);
        ICommand turnOffLight = new TurnOffLightCommand(livingRoomLight);

        // Tạo bộ điều khiển từ xa
        RemoteControl remote = new RemoteControl();

        // Bật đèn
        remote.SetCommand(turnOnLight);
        remote.PressButton();

        // Tắt đèn
        remote.SetCommand(turnOffLight);
        remote.PressButton();

        // Hoàn tác lệnh tắt đèn (bật đèn lại)
        remote.PressUndo();
    }
}
