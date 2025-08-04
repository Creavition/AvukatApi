namespace AvukatApi.Models
{
    public class UserRole
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        // Navigation property
        public ICollection<User> Users { get; set; } = new List<User>();
    }

    // Enum'u sabit değerler için kullanmaya devam edebiliriz
    public enum UserRoleType
    {
        Avukat = 1,
        StajyerAvukat = 2,
        OfisAsistani = 3,
        MuhasebePersoneli = 4,
        SadeceGoruntuleme = 5,
        Mudur = 6
    }
}
