# Examination System
Project Summary – Examination System
What We Built

We developed a small Examination System in C# using Object-Oriented Programming (OOP) principles.
The system models the core components of an exam:

Subject: Represents a course or subject (e.g., "Programming").

Question (abstract class): Base class for all question types, containing shared properties (Id, Header, Body, Marks, Answers).

TrueFalseQuestion: A question type with two fixed options (True / False).

ChooseOneQuestion: A multiple-choice question where only one answer is correct.

ChooseAllQuestion: A multiple-choice question where multiple answers can be correct.

Answer: Represents a possible answer, containing text and a flag for correctness.

AnswerList: A custom list that stores answers and supports cloning.

Student: Represents the exam taker (basic implementation, not fully functional yet).

Exam / PracticeExam: Represents an exam session (structure is created, but functionality is incomplete).

Key Features Implemented

Abstract classes and inheritance: Question is abstract, and each question type provides its own Show() implementation.

Encapsulation: Used properties with getters and setters (Id, Body, Marks).

Polymorphism: Different behavior for Show() in True/False, Choose One, and Choose All questions.

Cloning: Supports deep copy of AnswerList.

ToString overrides: Easier debugging and logging.

What’s Missing / Needs Improvement

Student Logic: The Student class still lacks methods to properly answer and store responses.

Exam Flow: The Exam and PracticeExam classes are not fully implemented. Missing features include:

Starting and running the exam.

Displaying questions to the student.

Collecting and saving student answers.

Calculating scores and showing results.

Validation: No validation for invalid answers or incorrect input.

Answer Handling: Some constructors (e.g., TrueFalseQuestion) ignore the passed AnswerList and always create a new one. This should be refactored.

Naming Consistency: For example, using AnswerText instead of Text caused confusion.

Nullability Warnings: Need to properly handle object? in Equals() and Clone() methods.

Namespaces: Classes should be organized under a proper namespace (e.g., ExaminationSystem).

Next Steps

Complete exam execution logic (start exam, iterate through questions, evaluate, and calculate score).

Improve the Student class with methods like AnswerQuestion() and answer tracking.

Add validation and error handling.

Refactor constructors to avoid redundant parameters.

Write unit tests to validate the behavior of different question types and exam logic.
