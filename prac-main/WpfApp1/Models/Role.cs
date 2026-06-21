namespace WpfApp1.Models
{
    public class Role
    {
        public int Id { get; set; }
        public string RoleName { get; set; }
        public override string ToString() => RoleName;
    }
}
