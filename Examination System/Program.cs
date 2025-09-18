using Examination_System;
using System;

class Program
{
    static void Main()
    {
        // Step 1: Create a subject
        Subject subject = new Subject("ABC123", "Programming");

        // Step 2: Create a practice exam
        PracticeExam exam = new PracticeExam(subject, 60);

        // Step 3: Create questions (using subclasses, not abstract class)

        // Question 1 -> True/False
        TrueFalseQuestion q1 = new TrueFalseQuestion(1, "Basics", "C# is a programming language.", 5);
        Answer a1 = new Answer("True", true);
        Answer a2 = new Answer("False", false);
        exam.AddQuestion(q1, a1); // correct answer is True

        // Question 2 -> Choose One
        ChooseOneQuestion q2 = new ChooseOneQuestion(2, "OOP", "Which is NOT an OOP concept?", 5);
        Answer a3 = new Answer("Encapsulation", false);
        Answer a4 = new Answer("Polymorphism", false);
        Answer a5 = new Answer("Compilation", true);
        exam.AddQuestion(q2, a5); // correct answer is Compilation

        // Step 4: Create a student
        Student student = new Student(101, "Saef Mohamed");

        // Step 5: Student answers
        student.SubmitAnswer(1, a1); // correct
        student.SubmitAnswer(2, a3); // wrong

        // Step 6: Show Exam
        exam.ShowExam();

        Console.WriteLine("\n--- Student Answers ---");
        student.ShowAnswers();
    }
}
