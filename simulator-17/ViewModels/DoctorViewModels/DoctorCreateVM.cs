namespace simulator_17.ViewModels.DoctorViewModels
{
    public class DoctorCreateVM
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public IFormFile Image { get; set; } = null!;

    }
}
