namespace DesignPatternDemo.Patterns.interfaces
{
    public interface IWorkItemAdapter
    {
        Task<TimeSpan> CalculateEffort();
    }
}
