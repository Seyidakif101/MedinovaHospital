using simulator_17.Models.Common;

namespace simulator_17.Models
{
    public class Blog:BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;
        public int DoctorId { get; set; }
        public Doctor? Doctor { get; set; }

    }
}
