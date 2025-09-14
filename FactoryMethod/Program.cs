// Khái niệm
// Factory Method Pattern là một mẫu thiết kế thuộc nhóm Creational Patterns (Mẫu thiết kế khởi tạo), được sử dụng để cung cấp một giao diện để tạo ra đối tượng, nhưng để cho các lớp con quyết định lớp nào sẽ được khởi tạo. Nó cho phép một lớp trì hoãn việc khởi tạo cho đến khi lớp con thực hiện.

// Bài toán
// Vấn đề thực tế: Quản lý việc tạo đối tượng thông báo (Notification) cho một hệ thống thông báo.
// Hệ thống có thể tạo ra nhiều loại thông báo khác nhau như EmailNotification, SMSNotification, và việc quyết định loại thông báo nào sẽ được tạo ra phụ thuộc vào yêu cầu cụ thể.
// Mẫu Factory Method sẽ được sử dụng để đảm bảo việc khởi tạo thông báo phù hợp mà không cần sửa đổi mã nguồn của lớp cơ sở.

// Product: Giao diện cho các thông báo
public interface INotification
{
    void NotifyUser();
}

// Concrete Product: Lớp EmailNotification
public class EmailNotification : INotification
{
    public void NotifyUser()
    {
        Console.WriteLine("Gui 1 thong bao Email");
    }
}

// Concrete Product: Lớp SMSNotification
public class SMSNotification : INotification
{
    public void NotifyUser()
    {
        Console.WriteLine("Gui 1 thong bao SMS");
    }
}

// Creator: Lớp cơ sở cho Factory Method
public abstract class NotificationService
{
    // Factory Method
    public abstract INotification CreateNotification();

    public void SendNotification()
    {
        INotification notification = CreateNotification();
        notification.NotifyUser();
    }
}

// Concrete Creator: Lớp EmailNotificationService
public class EmailNotificationService : NotificationService
{
    public override INotification CreateNotification()
    {
        return new EmailNotification();
    }
}

// Concrete Creator: Lớp SMSNotificationService
public class SMSNotificationService : NotificationService
{
    public override INotification CreateNotification()
    {
        return new SMSNotification();
    }
}

// Client Code
class Program
{
    static void Main(string[] args)
    {
        // Tạo thông báo bằng Email
        NotificationService emailService = new EmailNotificationService();
        emailService.SendNotification();

        // Tạo thông báo bằng SMS
        NotificationService smsService = new SMSNotificationService();
        smsService.SendNotification();
    }
}
