using DesignPatternDemo.Patterns.interfaces;

namespace DesignPatternDemo.Patterns.implements
{
    public class WorkItemAdapter : IWorkItemAdapter
    {
        public int MyProperty { get; set; }
        public Task<TimeSpan> CalculateEffort()
        {
            throw new NotImplementedException();
        }
    }
}
