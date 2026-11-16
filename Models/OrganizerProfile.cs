namespace EF02.Models
{
    public class OrganizerProfile
    {
        public int Id { get; set; }
        public string Bio { get; set; }
        public string WebsiteUrl { get; set; }
        public string LogoUrl { get; set; }

        public int OrganizerId { get; set; }
        public Organizer Organizer { get; set; }
    }
}
