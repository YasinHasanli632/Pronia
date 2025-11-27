namespace Pronia.Models
{
    public class Positions
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<Employe>? Employes { get; set; }
    }
}
