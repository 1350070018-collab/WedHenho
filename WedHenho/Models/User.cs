namespace WedHenho.Models
{
    public class User
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int Age { get; set; }
        public string? Gender { get; set; }
        public string? Bio { get; set; }
        
        //  là ProfilePicture
        public string? ProfilePicture { get; set; } 
    }
}