using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Program.Classes
{
    public class EventManager
    {
        private readonly string dataDirectory;
        private readonly string studentsFile;
        private readonly string eventsDirectory;

        private readonly Random random = new Random();

        public EventManager()
        {
            dataDirectory = Path.Combine(AppContext.BaseDirectory, "Data");
            studentsFile = Path.Combine(dataDirectory, "students.txt");
            eventsDirectory = Path.Combine(dataDirectory, "Events");

            Directory.CreateDirectory(dataDirectory);
            Directory.CreateDirectory(eventsDirectory);
        }

        public List<Student> LoadStudents()
        {
            List<Student> students = new List<Student>();

            if (!File.Exists(studentsFile))
            {
                throw new FileNotFoundException(
                    $"Файл со студентами не найден: {studentsFile}"
                );
            }

            string[] lines = File.ReadAllLines(studentsFile);

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] parts = line.Split('|');

                if (parts.Length != 3)
                    continue;

                if (!int.TryParse(parts[0], out int id))
                    continue;

                string name = parts[1].Trim();
                string group = parts[2].Trim();

                if (name.Length == 0 || group.Length == 0)
                    continue;

                students.Add(new Student(id, name, group));
            }

            return students;
        }

        private HashSet<int> GetRecentParticipantIds()
        {
            HashSet<int> participantIds = new HashSet<int>();

            string[] eventFiles = Directory.GetFiles(eventsDirectory, "*.txt")
                .OrderByDescending(Path.GetFileName)
                .Take(3)
                .ToArray();

            foreach (string file in eventFiles)
            {
                string[] lines = File.ReadAllLines(file);

                foreach (string line in lines)
                {
                    if (!line.StartsWith("Участник:"))
                        continue;

                    string participantData = line.Substring("Участник:".Length).Trim();

                    string[] parts = participantData.Split('|');

                    if (parts.Length > 0 &&
                        int.TryParse(parts[0], out int id))
                    {
                        participantIds.Add(id);
                    }
                }
            }

            return participantIds;
        }

        public List<Student> SelectParticipants(
            List<Student> students,
            int requiredParticipants)
        {
            if (requiredParticipants <= 0)
                throw new ArgumentException(
                    "Количество участников должно быть положительным."
                );

            if (requiredParticipants > students.Count)
                throw new ArgumentException(
                    "Количество участников превышает число доступных студентов."
                );

            HashSet<int> recentParticipants = GetRecentParticipantIds();

            List<Student> candidates = new List<Student>(students);

            List<Student> selected = new List<Student>();

            for (int i = 0; i < requiredParticipants; i++)
            {
                int totalWeight = 0;

                foreach (Student student in candidates)
                {
                    totalWeight += recentParticipants.Contains(student.Id) ? 1 : 3;
                }

                int randomValue = random.Next(totalWeight);

                int currentWeight = 0;

                for (int j = 0; j < candidates.Count; j++)
                {
                    Student student = candidates[j];

                    int weight = recentParticipants.Contains(student.Id) ? 1 : 3;

                    currentWeight += weight;

                    if (randomValue < currentWeight)
                    {
                        selected.Add(student);
                        candidates.RemoveAt(j);
                        break;
                    }
                }
            }

            return selected;
        }

        public string CreateEventFile(Event eventInfo)
        {
            string safeName = string.Join(
                "_",
                eventInfo.Name.Split(Path.GetInvalidFileNameChars())
            );

            string fileName =
                $"{eventInfo.Date:yyyyMMdd_HHmmssfff}_{safeName}.txt";

            string filePath = Path.Combine(eventsDirectory, fileName);

            using (StreamWriter writer = new StreamWriter(filePath))
            {
                writer.WriteLine($"Мероприятие: {eventInfo.Name}");
                writer.WriteLine($"Дата: {eventInfo.Date}");
                writer.WriteLine(
                    $"Необходимое количество участников: {eventInfo.RequiredParticipants}"
                );
                writer.WriteLine();
                writer.WriteLine("Участники:");
            }

            return filePath;
        }

        public void AppendParticipants(string filePath, List<Student> participants)
        {
            using (StreamWriter writer = new StreamWriter(filePath, true))
            {
                foreach (Student student in participants)
                {
                    writer.WriteLine(
                        $"Участник: {student.Id}|{student.Name}|{student.Group}"
                    );
                }
            }
        }
    }
}