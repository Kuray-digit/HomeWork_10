using System;
using System.Collections.Generic;

namespace Program.Classes
{
    public class Event
    {
        public string Name { get; private set; }
        public DateTime Date { get; private set; }
        public int RequiredParticipants { get; private set; }

        public List<Student> Participants { get; private set; }

        public Event(string name, int requiredParticipants)
        {
            Name = name;
            Date = DateTime.Now;
            RequiredParticipants = requiredParticipants;
            Participants = new List<Student>();
        }

        public void AddParticipants(List<Student> students)
        {
            Participants.AddRange(students);
        }
    }
}