namespace Test261226.Model
{
    public class Person
    {
        public Guid Id { get; set; }

        public String Vorname { get; set; }

        public String Nachname { get; set; }

        public DateTime Geburtstdatum { get; set; }

        public int getAlter()
        {
            var dateTime = DateTime.Now - this.Geburtstdatum;

            double years = dateTime.TotalDays / 365.2425;

            return (int)years;
        }
    }
}

