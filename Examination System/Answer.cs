using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_System
{ 
// Represents a single Answer option for a Question
public class Answer : ICloneable
{
    // The text of the answer (e.g., "Cairo", "True", "Option A")
    public string Text { get; set; }

    // A flag to indicate if this answer is the correct one
    public bool IsCorrect { get; set; }

    // Constructor to initialize the answer with text and correctness
    public Answer(string text, bool isCorrect = false)
    {
        Text = text;
        IsCorrect = isCorrect;
    }

    // Clone method (from ICloneable) to create a deep copy of the object
    public object Clone() => new Answer(Text, IsCorrect);

    // Override ToString() for easy printing of the Answer object
    public override string ToString() => $"{Text}{(IsCorrect ? " (Correct)" : "")}";
}

// A collection of Answer objects
public class AnswerList : List<Answer>, ICloneable
{
    // Clone method to create a deep copy of the whole AnswerList
    public object Clone()
    {
        var newList = new AnswerList();
        // Clone each Answer in the list and add it to the new list
        foreach (var a in this) newList.Add((Answer)a.Clone());
        return newList;
    }
}
}