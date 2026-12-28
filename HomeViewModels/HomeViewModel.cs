using Test261226.Model;

namespace Test261226_2.HomeViewModels
{
    public class HomeViewModel
    {

        public string Titel { get; set; } = String.Empty;

        public Person Opa { get; set; }

        public List<Person> Personen = new List<Person>();
    }
}
