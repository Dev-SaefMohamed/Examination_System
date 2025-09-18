using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_System
{
    public class Student
    {
        // Unique identifier for each student
        public int Id { get; set; }

        // Student's name
        public string Name { get; set; }

        // A dictionary to store student's answers
        // Key   -> Question Id
        // Value -> The student's chosen Answer
        public Dictionary<int, Answer> StudentAnswers { get; set; }

        // Constructor to initialize Student with Id and Name
        public Student(int id, string name)
        {
            Id = id;
            Name = name;

            // Initialize dictionary so it's ready to store answers
            StudentAnswers = new Dictionary<int, Answer>();
        }
        // Method to allow student to submit an answer for a question
        public void SubmitAnswer(int questionId, Answer answer)
        {
            // If the student already answered, update the answer
            if (StudentAnswers.ContainsKey(questionId))
            {
                StudentAnswers[questionId] = answer;
            }
            else
            {
                // Otherwise, add a new entry for this question
                StudentAnswers.Add(questionId, answer);
            }
        }

        // Method to display all answers submitted by the student
        public void ShowAnswers()
        {
            Console.WriteLine($"Answers by Student: {Name}");
            foreach (var entry in StudentAnswers)
            {
                Console.WriteLine($"Question {entry.Key} -> Answer: {entry.Value.Text}");
            }
        }
    }
}
