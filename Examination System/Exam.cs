using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_System
{
    // Base class that represents a general Exam
    public abstract class Exam
    {
        // Each exam belongs to a subject (e.g., Math, Programming, etc.)
        public Subject Subject { get; set; }

        // Total time allowed for the exam (e.g., 60 minutes)
        public int DurationMinutes { get; set; }

        // List of questions inside this exam
        public List<Question> Questions { get; set; }

        // A dictionary that maps each Question to its correct Answer
        // This is important for correction
        public Dictionary<int, Answer> QuestionAnswerKey { get; set; }

        // Possible states of the exam (queued, started, finished)
        public ExamMode Mode { get; set; }

        // Constructor - initializes the exam with subject, duration, and empty lists
        public Exam(Subject subject, int durationMinutes)
        {
            Subject = subject;
            DurationMinutes = durationMinutes;
            Questions = new List<Question>();
            QuestionAnswerKey = new Dictionary<int, Answer>();
            Mode = ExamMode.Queued; // Default mode when exam is first created
        }

        // Virtual method - will be implemented differently in PracticeExam and FinalExam
        public abstract void ShowExam();

        // Add a question and its correct answer to the exam
        public void AddQuestion(Question question, Answer correctAnswer)
        {
            Questions.Add(question);
            QuestionAnswerKey[question.Id] = correctAnswer;
        }

        // Start the exam - change mode and notify students
        public void StartExam(List<Student> students)
        {
            Mode = ExamMode.Starting;
            Console.WriteLine($"Exam for {Subject.Name} has started!");

            // Notify each student (later we can implement Events/Delegates for this)
            foreach (var student in students)
            {
                Console.WriteLine($"Notifying student: {student.Name}");
            }
        }

        // Finish the exam - change mode
        public void FinishExam()
        {
            Mode = ExamMode.Finished;
            Console.WriteLine($"Exam for {Subject.Name} has finished.");
        }
    }

    // Enum to represent the status of the exam
    public enum ExamMode
    {
        Queued,   // Exam is prepared but not started
        Starting, // Exam is in progress
        Finished  // Exam is over
    }
}
