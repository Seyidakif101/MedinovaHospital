namespace simulator_17.ViewModels.BlogViewModels
{
    public class BlogCreateVM
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public IFormFile Image { get; set; } = null!;
        public int DoctorId { get; set; }

    }
}
