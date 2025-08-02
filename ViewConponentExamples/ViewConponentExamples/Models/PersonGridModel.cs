namespace ViewConponentExamples.Models
{
    public class PersonGridModel
    {
        public string? Gridtitle { get; set; }=string.Empty;
        public List<Person> Persons { get; set; } = new List<Person>();
    }
}
