using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_System
{
    // Base Question class: all types of questions will inherit from this
    public abstract class Question : ICloneable
    {

        public int Id { get; set; }
        // Short title of the question
        public string Header { get; set; }

        // The main text of the question
        public string Body { get; set; }

        // How many marks this question is worth
        public int Marks { get; set; }

        // Each question has a list of possible answers
        public AnswerList Answers { get; set; }

        // Constructor chaining: simple way to initialize a Question
        public Question(int id, string header, string body, int marks, AnswerList answers)
        {
            Id = id;
            Header = header;
            Body = body;
            Marks = marks;
            Answers = answers;
        }

        // Abstract method: each derived class must implement how to "Show" the question
        public abstract void Show();

        /// Clone method: makes a copy of the question(deep copy for Answers)
        public virtual object Clone()
        {
            return new
            {
                Id,
                Header,
                Body,
                Marks,
                Answer = (AnswerList)Answers.Clone()
            };
        }

        // ToString override: helpful for debugging/logging
        public override string ToString()
        {
            return $"{Header}\n{Body}\nMarks: {Marks}";
        }
    }

    // True/False question
    public class TrueFalseQuestion : Question
    {
        public TrueFalseQuestion(int id, string header, string body, int marks)
           : base(id, header, body, marks, new AnswerList()) 
        {
            // Add default True/False answers
            Answers.Add(new Answer("True", false));
            Answers.Add(new Answer("False", false));
        }

        /// Show implementation specific for True/False
        public override void Show()
        {
            Console.WriteLine($"{Header} - {Body} (Marks: {Marks})");
            Console.WriteLine("1) True");
            Console.WriteLine("2) False");
        }
    }

    //Choose One question
    public class ChooseOneQuestion : Question
    {
        public ChooseOneQuestion(int id, string header, string body, int marks)
           : base(id, header, body, marks, new AnswerList()) { }
        /// Show implementation specific for Choose One
        public override void Show()
        {
            Console.WriteLine($"{Header} - {Body} (Marks: {Marks})");
            int index = 1;
            foreach (var answer in Answers)
            {
                Console.WriteLine($"{index}) {answer.Text}");
                index++;
            }
        }
    }

    //Choose Multiple question
    public class ChooseAllQuestion : Question
    {
        public ChooseAllQuestion(int id, string header, string body, int marks)
           : base(id, header, body, marks, new AnswerList()) { }

        /// Show implementation specific for Choose All
        public override void Show()
        {
            Console.WriteLine($"{Header} - {Body} (Marks: {Marks})");
            int index = 1;
            foreach (var answer in Answers)
            {
                Console.WriteLine($"{index}) {answer.Text}");
                index++;
            }
            Console.WriteLine("Select all correct answers.");
        }
    }
}
