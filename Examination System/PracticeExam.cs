using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_System
{
    public class PracticeExam : Exam
    {
        // Constructor - pass subject and duration to base Exam constructor
        public PracticeExam(Subject subject, int durationMinutes)
            : base(subject, durationMinutes) { }

        // Implementation of abstract method ShowExam()
        public override void ShowExam()
        {
            Console.WriteLine($"--- Practice Exam for {Subject.Name} ---");
            Console.WriteLine($"Duration: {DurationMinutes} minutes");

            // Display all questions
            foreach (var question in Questions)
            {
                Console.WriteLine($"\nQuestion {question.Id}: {question.Header}");
                Console.WriteLine(question.Body);

                // After the exam ends, show the correct answer
                if (QuestionAnswerKey.ContainsKey(question.Id))
                {
                    Console.WriteLine($"[Correct Answer]: {QuestionAnswerKey[question.Id].Text}");
                }
            }
        }
    }
}
