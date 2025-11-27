namespace latypova.Classes
{
    internal class ManagerEvent
    {
        private List<Person> people;
        private List<string> availableEvents;
        public ManagerEvent()
        {
            people = new List<Person>();
            availableEvents = new List<string>();
            InitializePeople();
            InitializeEvents();
        }
        private void InitializePeople()
        {
            people.Add(new Person("Александр", "фильмы"));
            people.Add(new Person("Дмитрий", "концерты"));
            people.Add(new Person("Сергей", "игры"));
            people.Add(new Person("Мария", "книги"));
            people.Add(new Person("Алексей", "сериалы"));
        }
        private void InitializeEvents()
        {
            availableEvents.Add("выход нового сезона сериала Бумажный дом");
            availableEvents.Add("концерт группы Руки ВВерх в Волжске");
            availableEvents.Add("выход новой игры GTA 6 ");
            availableEvents.Add("выход новой книги Гарри Поттер и принц полукровка");
            availableEvents.Add("премьера фильма Гарри Поттер");
           
        }
        public void ShowAvailableEvents()
        {
            Console.WriteLine("\nДоступные события:");
            for (int i = 0; i < availableEvents.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {availableEvents[i]}");
            }
        }
        public void ProcessEvent(string eventName)
        {
            Console.WriteLine($"\nСобытие: {eventName}");
            Console.WriteLine("Реакции людей:");

            bool someoneInterested = false;

            foreach (Person person in people)
            {
                if (eventName.ToLower().Contains(person.Hobby.ToLower()))
                {
                    person.ReactToEvent(eventName);
                    someoneInterested = true;
                }
            }
            if (!someoneInterested)
            {
                Console.WriteLine("Никто не проявил интереса к этому событию.");
            }
        }
        public void ShowAllPeople()
        {
            Console.WriteLine("\nВсе люди и их увлечения:");
            foreach (Person person in people)
            {
                Console.WriteLine($"{person.Name} - увлекается {person.Hobby}");
            }
        }
    }
}
