namespace simulator_17.ViewModels.BlogViewModels
{
    public class BlogUpdateVM
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public IFormFile? Image { get; set; }
        public int DoctorId { get; set; }
    }
}
