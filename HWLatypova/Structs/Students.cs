using System.ComponentModel.Design;

namespace HWLatypova.Structs
{
    struct Students
    {
        public static List<Students> storage = new List<Students>()
        {
            new Students{lastname = "Кустов", name = "Иван", birthday = new DateTime(2007, 5, 12), exameName = "информатика", points = 100},
            new Students{lastname = "Кожанов", name = "Кирилл", birthday = new DateTime(2007, 4, 19), exameName = "информатика", points = 93},
            new Students{lastname = "Шагиев", name = "Азат", birthday = new DateTime(2007, 3, 21), exameName = "физика", points = 89},
            new Students{lastname = "Архипов", name = "Кирилл", birthday = new DateTime(2007, 11, 11), exameName = "информатика", points = 85},
            new Students{lastname = "Давыдов", name = "Арсений", birthday = new DateTime(2007, 4, 1), exameName = "информатика", points = 100},
            new Students{lastname = "Елагин", name = "Глеб", birthday = new DateTime(2007, 7, 29), exameName = "информатика", points = 95},
            new Students{lastname = "Ракчеев", name = "Даниил", birthday = new DateTime(2005, 9, 11), exameName = "информатика", points = 85},
            new Students{lastname = "Валиулин", name = "Рафаэль", birthday = new DateTime(2005, 1, 21), exameName = "информатика", points = 91},
            new Students{lastname = "афанасьев", name = "кирилл", birthday = new DateTime(2007, 10, 10), exameName = "татарский", points = 100},
            new Students{lastname = "Сафин", name = "Нияз", birthday = new DateTime(2007, 11, 21), exameName = "информатика", points = 87}
        };
        public static List<Students> StudentCreate(List<Students> storege)
        {
            Console.WriteLine("введите: фамилию, имя, год рождения, сдачу экзамена, балы по нему");
            string lastName = Console.ReadLine();
            string name = Console.ReadLine();
            DateTime birthDay = new DateTime();
            if (!DateTime.TryParse(Console.ReadLine(), out birthDay) || (DateTime.Today - birthDay).TotalDays / 365 > 60 || (DateTime.Today - birthDay).TotalDays / 365 < 16)
            {
                throw new Exception("ошибка даты");
            }
            string examName = Console.ReadLine();
            if (Array.IndexOf([], examName) == -1)
            {
                throw new Exception("ошибка названия предмета");
            }
            byte points;
            if (!byte.TryParse(Console.ReadLine(), out points) || points > 100)
            {
                throw new Exception("ошибка введеных балов");
            }
            storage.Add(new Students { lastname = lastName, name = name, birthday = birthDay, exameName = examName, points = points });
            return storage;
        }
        public static List<Students> StudentDelet(List<Students> storage)
        {
            string lastname = Console.ReadLine();
            string name = Console.ReadLine();
            for (int i = 0; i < storage.Count; i++)
            {
                if (storage[i].lastname == lastname && storage[i].name == name)
                {
                    storage.RemoveAt(i);
                }
            }
            return storage;
        }
        public static List<Students> StudentsSort(List<Students> storage)
        {
            return storage.OrderBy(x => x.points).ToList();
        }
        public static void CommandReader()
        {
            Console.WriteLine("введите а для ввода нового студента");
            Console.WriteLine("введите b что бы удалить студента");
            Console.WriteLine("введите с для сортировки");
            char command;
            if (char.TryParse(Console.ReadLine(), out command));
            {
                switch (command)
                {
                    case 'a':
                        storage = StudentCreate(storage);
                        break;
                    case 'b':
                        Console.WriteLine("введите имя, фамили, кого хотите удаклить");
                        storage = StudentDelet(storage);
                        break;
                    case 'c':
                        storage = StudentsSort(storage);
                        break;
                    default:
                        Console.WriteLine("введеная вами команда не имеет функционала");
                        break;
                }
            }
            foreach (Students student in storage)
            {
                Console.WriteLine($"{student.lastname} {student.name}, {student.birthday}, {student.exameName}, {student.points}");
            }    
        }
        public string name;
        public string lastname;
        public DateTime birthday;
        public string exameName;
        public byte points;
        public Students(string lastname, string name, DateTime dirthday, string exameName, byte points)
        {
            this.name = name;
            this.lastname = lastname;
            this.birthday = dirthday;
            this.exameName = exameName;
            this.points = points;
        }
        
    }
}
