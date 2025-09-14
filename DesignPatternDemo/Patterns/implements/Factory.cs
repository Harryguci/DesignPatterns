using DesignPatternDemo.WorkItems.Entities;

namespace DesignPatternDemo.Patterns.implements;

//Factory Method: Cung cấp một giao diện để tạo đối tượng, nhưng để các lớp con quyết định lớp nào sẽ được khởi tạo.
public abstract class Creator
{
    public abstract WorkItem FactoryMethod();
}

//public class ConcreteCreator : Creator
//{
//    public override WorkItem FactoryMethod()
//    {
//        return new ConcreteProduct();
//    }
//}

