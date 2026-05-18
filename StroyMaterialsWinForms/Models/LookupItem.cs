namespace StroyMaterialsWinForms.Models
{
    public sealed class LookupItem
    {
        public LookupItem()
        {
        }

        public LookupItem(int id, string name)
        {
            Id = id;
            Name = name;
        }

        public int Id { get; set; }
        public string Name { get; set; }

        public override string ToString()
        {
            return Name;
        }
    }
}
