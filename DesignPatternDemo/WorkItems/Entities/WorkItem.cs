using DesignPatternDemo.Efforts.Entities;

namespace DesignPatternDemo.WorkItems.Entities
{
    public class WorkItem : Entity
    {
        public string Name { get; set; }
        public IList<Effort> Efforts { get; set; } = [];
    }
}
