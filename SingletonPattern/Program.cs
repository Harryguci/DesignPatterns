// Vấn đề thực tế: Quản lý kết nối tới cơ sở dữ liệu trong một ứng dụng
// Trong một ứng dụng, chỉ nên có một đối tượng quản lý kết nối đến cơ sở dữ liệu để đảm bảo việc truy cập nhất quán và tiết kiệm tài nguyên.
// Mẫu Singleton sẽ được sử dụng để đảm bảo chỉ có một thể hiện duy nhất của lớp quản lý kết nối.

// Singleton: Lớp quản lý kết nối cơ sở dữ liệu
public class DatabaseConnection
{
    private static DatabaseConnection _instance;
    private static readonly object _lock = new object();

    // Thuộc tính ví dụ về kết nối
    public string ConnectionString { get; private set; }

    // Constructor private để ngăn việc khởi tạo từ bên ngoài
    private DatabaseConnection()
    {
        // Thiết lập chuỗi kết nối mặc định
        ConnectionString = "Server=myServerAddress;Database=myDataBase;User Id=myUsername;Password=myPassword;";
    }

    // Phương thức tĩnh để lấy thể hiện duy nhất của lớp
    public static DatabaseConnection GetInstance()
    {
        if (_instance == null)
        {
            lock (_lock)
            {
                if (_instance == null)
                {
                    _instance = new DatabaseConnection();
                }
            }
        }
        return _instance;
    }

    // Phương thức để hiển thị thông tin kết nối
    public void DisplayConnectionInfo()
    {
        Console.WriteLine($"Connection String: {ConnectionString}");
    }
}

// Client Code
class Program
{
    static void Main(string[] args)
    {
        // Lấy thể hiện của DatabaseConnection
        DatabaseConnection dbConnection1 = DatabaseConnection.GetInstance();
        Console.WriteLine("Tao ket noi 1:");
        dbConnection1.DisplayConnectionInfo();
        
        // Lấy lại thể hiện của DatabaseConnection và kiểm tra
        DatabaseConnection dbConnection2 = DatabaseConnection.GetInstance();
        Console.WriteLine("Tao ket noi 2:");
        dbConnection2.DisplayConnectionInfo();

        // Kiểm tra hai thể hiện có giống nhau không
        if (dbConnection1 == dbConnection2)
        {
            Console.WriteLine("Kiem Tra: Ca 2 instances giong nhau.");
        }
    }
}
