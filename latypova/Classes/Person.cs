namespace latypova.Classes
{
    internal class Person
    {
        public string Name { get; set; }
        public string Hobby { get; set; }

        public Person(string name, string hobby)
        {
            Name = name;
            Hobby = hobby;
        }
        public void ReactToEvent(string eventName)
        {
            if (eventName.ToLower().Contains(Hobby.ToLower()))
            {
                Console.WriteLine($"{Name} ({Hobby}): {eventName}! Это просто прекрасно!'");
            }
            else
            {
                Console.WriteLine($"{Name} ({Hobby}): '{eventName}...  Мне всё равно.'");
            }
        }
    }
}
