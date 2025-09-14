// Vấn đề thực tế: Quản lý cấu trúc menu trong một ứng dụng
// Trong một ứng dụng, mỗi menu có thể chứa các mục menu hoặc các menu con.
// Chúng ta cần xây dựng một chương trình cho phép xử lý các mục menu và menu con theo một cách thống nhất.

// Component: Định nghĩa giao diện chung cho các thành phần trong hệ thống menu
public abstract class MenuComponent
{
    protected string Name;

    public MenuComponent(string name)
    {
        Name = name;
    }

    public abstract void Display(int depth);
}

// Leaf: Đại diện cho mục menu, không chứa các thành phần con
public class MenuItem : MenuComponent
{
    public MenuItem(string name) : base(name) { }

    public override void Display(int depth)
    {
        Console.WriteLine(new string('-', depth) + Name);
    }
}

// Composite: Đại diện cho menu, có thể chứa các mục menu hoặc menu con
public class Menu : MenuComponent
{
    private readonly List<MenuComponent> _children = new List<MenuComponent>();

    public Menu(string name) : base(name) { }

    public void Add(MenuComponent component)
    {
        _children.Add(component);
    }

    public void Remove(MenuComponent component)
    {
        _children.Remove(component);
    }

    public override void Display(int depth)
    {
        Console.WriteLine(new string('-', depth) + Name);
        foreach (var component in _children)
        {
            component.Display(depth + 2);
        }
    }
}

// Client Code
class Program
{
    static void Main(string[] args)
    {
        // Tạo menu gốc
        Menu rootMenu = new Menu("Main Menu");

        // Tạo các mục menu và menu con
        MenuItem menuItem1 = new MenuItem("Home");
        MenuItem menuItem2 = new MenuItem("About");
        Menu subMenu1 = new Menu("Services");
        Menu subMenu2 = new Menu("Contact");

        // Thêm mục menu và menu con vào menu gốc
        rootMenu.Add(menuItem1);
        rootMenu.Add(subMenu1);

        // Thêm mục menu vào menu con
        subMenu1.Add(menuItem2);
        subMenu1.Add(subMenu2);

        // Thêm mục menu vào menu con thứ 2
        MenuItem menuItem3 = new MenuItem("Email");
        subMenu2.Add(menuItem3);

        // Hiển thị cấu trúc menu
        rootMenu.Display(1);
    }
}
