using latypova.Classes;

namespace latypova
{
    class Program
    {
        static void Main(string[] args)
        {
            ManagerEvent tracker = new ManagerEvent();

            Console.WriteLine("Система отслеживания событий и реакций");

            bool continueProgram2 = true;

            while (continueProgram2)
            {
                Console.WriteLine("\n=== Меню ===");
                Console.WriteLine("1. Показать всех людей");
                Console.WriteLine("2. Показать доступные события");
                Console.WriteLine("3. Ввести событие");
                Console.WriteLine("4. Выход");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        tracker.ShowAllPeople();
                        break;

                    case "2":
                        tracker.ShowAvailableEvents();
                        break;

                    case "3":
                        ProcessUserEvent(tracker);
                        break;

                    case "4":
                        Console.WriteLine("Программа завершена");
                        continueProgram2 = false;
                        break;

                    default:
                        Console.WriteLine("Неверный выбор");
                        break;
                }
            }
        }

        static void ProcessUserEvent(ManagerEvent tracker)
        {
            Console.WriteLine("\nВыберите способ ввода события:");
            Console.WriteLine("1. Выбрать из списка");
            Console.WriteLine("2. Ввести вручную");
            Console.Write("Ваш выбор: ");

            string inputChoice = Console.ReadLine();

            if (inputChoice == "1")
            {
                tracker.ShowAvailableEvents();
                Console.Write("Введите номер события: ");
                string numberInput = Console.ReadLine();

                if (int.TryParse(numberInput, out int eventNumber) && eventNumber >= 1 && eventNumber <= 7)
                {
                    string[] events = {
                    "выход нового сезона сериала Игра престолов",
                    "концерт группы Сплин в Москве",
                    "выход новой игры Cyberpunk 2077",
                    "выход новой книги Стивена Кинга",
                    "премьера фильма Мстители",
                    "фестиваль комиксов",
                    "выставка современного искусства"
                };

                    tracker.ProcessEvent(events[eventNumber - 1]);
                }
                else
                {
                    Console.WriteLine("Неверный номер события");
                }
            }
            else if (inputChoice == "2")
            {
                Console.Write("Введите событие: ");
                string customEvent = Console.ReadLine();

                if (!string.IsNullOrEmpty(customEvent))
                {
                    tracker.ProcessEvent(customEvent);
                }
                else
                {
                    Console.WriteLine("Событие не может быть пустым");
                }
            }
            else
            {
                Console.WriteLine("Неверный выбор");
            }
        }
    }
}
