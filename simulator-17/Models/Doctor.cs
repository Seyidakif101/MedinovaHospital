using simulator_17.Models.Common;

namespace simulator_17.Models
{
    public class Doctor:BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public ICollection<Blog> Blog { get; set; } = [];
    }
}
