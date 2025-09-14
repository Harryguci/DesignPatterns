// Product: Lớp Meal đại diện cho bữa ăn
public class Meal
{
    public string MainItem { get; set; }
    public string Drink { get; set; }
    public string Dessert { get; set; }

    public void DisplayMeal()
    {
        Console.WriteLine($"Mon chinh: {MainItem}");
        Console.WriteLine($"Do uong: {Drink}");
        Console.WriteLine($"Trang mieng: {Dessert}");
    }
}

// Builder: Giao diện cho các Builder cụ thể
public interface IMealBuilder
{
    void BuildMainItem();
    void BuildDrink();
    void BuildDessert();
    Meal GetMeal();
}

// Concrete Builder: Lớp BreakfastBuilder
public class BreakfastBuilder : IMealBuilder
{
    private Meal _meal = new Meal();

    public void BuildMainItem()
    {
        _meal.MainItem = "Pancakes";
    }

    public void BuildDrink()
    {
        _meal.Drink = "Orange Juice";
    }

    public void BuildDessert()
    {
        _meal.Dessert = "Fruit Salad";
    }

    public Meal GetMeal()
    {
        return _meal;
    }
}

// Concrete Builder: Lớp LunchBuilder
public class LunchBuilder : IMealBuilder
{
    private Meal _meal = new Meal();

    public void BuildMainItem()
    {
        _meal.MainItem = "Burger";
    }

    public void BuildDrink()
    {
        _meal.Drink = "Soda";
    }

    public void BuildDessert()
    {
        _meal.Dessert = "Ice Cream";
    }

    public Meal GetMeal()
    {
        return _meal;
    }
}

// Director: Lớp chỉ đạo quá trình xây dựng
public class MealDirector
{
    private IMealBuilder _mealBuilder;

    public MealDirector(IMealBuilder mealBuilder)
    {
        _mealBuilder = mealBuilder;
    }

    public void ConstructMeal()
    {
        _mealBuilder.BuildMainItem();
        _mealBuilder.BuildDrink();
        _mealBuilder.BuildDessert();
    }

    public Meal GetMeal()
    {
        return _mealBuilder.GetMeal();
    }
}

// Client Code
class Program
{
    static void Main(string[] args)
    {
        // Tạo bữa sáng
        IMealBuilder breakfastBuilder = new BreakfastBuilder();
        MealDirector director = new MealDirector(breakfastBuilder);
        director.ConstructMeal();
        Meal breakfast = director.GetMeal();
        Console.WriteLine("Breakfast:");
        breakfast.DisplayMeal();

        // Tạo bữa trưa
        IMealBuilder lunchBuilder = new LunchBuilder();
        director = new MealDirector(lunchBuilder);
        director.ConstructMeal();
        Meal lunch = director.GetMeal();
        Console.WriteLine("\nLunch:");
        lunch.DisplayMeal();
    }
}
