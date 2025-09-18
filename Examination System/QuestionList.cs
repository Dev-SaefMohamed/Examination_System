using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_System
{
    internal class QuestionList : List<Question>
    {
        // QuestionList inherits List<Question> and adds logging behavior.
        // Note: List<T>.Add is NOT virtual, so we hide it with "new" keyword.
        // This class keeps default Add behavior and additionally writes each added
        // question to a text file (LogFilePath). Each QuestionList instance uses
        // its own log file.

        // (1)Path to the log file for this QuestionList instance
        public string LogFilePath { get; }

        // Constructor requires a log file path.
        // We store the path; the file will be created when the first question is logged.
        public QuestionList(string logFilePath)
        {
            if (string.IsNullOrWhiteSpace(logFilePath))
                throw new ArgumentException("logFilePath must be provided", nameof(logFilePath));

            LogFilePath = logFilePath;
        }
        
        // We hide List<Question>.Add using "new".
        // This preserves the built-in Add behavior (via base.Add) and adds logging.
        public new void Add(Question q)
        {
            if (q == null) throw new ArgumentNullException(nameof(q));

            // Keep the default list behavior
            base.Add(q);

            // Try to log the question; do not let logging exceptions crash the app.
            try
            {
                LogQuestion(q);
            }
            catch (Exception ex)
            {
                // For a console MVP, we print the error. In production, prefer centralized logging.
                Console.WriteLine($"[Warning] Could not write question to log: {ex.Message}");
            }
        }

        // Private helper that appends a readable representation of the question
        // and its answers to the log file.
        private void LogQuestion(Question q)
        {
            // Ensure directory exists (if a folder is part of the path).
            var directory = Path.GetDirectoryName(LogFilePath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            // Append text using UTF8 to support non-ASCII characters if needed.
            // We write a simple, human-readable format. You can change to JSON later.
            using (var sw = new StreamWriter(LogFilePath, append: true, encoding: Encoding.UTF8))
            {
                sw.WriteLine("--------------------------------------------------");
                sw.WriteLine($"Timestamp: {DateTime.UtcNow:o}"); // ISO 8601 format (UTC)
                sw.WriteLine($"Question: {q.Header}");
                sw.WriteLine($"Body: {q.Body}");
                sw.WriteLine($"Marks: {q.Marks}");
                sw.WriteLine("Answers:");
                foreach (var a in q.Answers)
                {
                    // Print the answer text and whether it is correct
                    sw.WriteLine($"  - {a.Text} | IsCorrect: {a.IsCorrect}");
                }
                sw.WriteLine(); // blank line for readability
            }
        }

        // Utility: read log file lines lazily.
        // Caller can iterate over the lines for debugging or inspection.
        public IEnumerable<string> ReadLogLines()
        {
            if (!File.Exists(LogFilePath)) yield break;

            foreach (var line in File.ReadLines(LogFilePath, Encoding.UTF8))
            {
                yield return line;
            }
        }

        // Utility: clear the log file (delete it).
        // Use with caution: this deletes the file for this QuestionList.
        public void ClearLog()
        {
            if (File.Exists(LogFilePath))
            {
                File.Delete(LogFilePath);
            }
        }

        // Note about thread-safety:
        // - For a simple console app this implementation is fine.
        // - If multiple threads may call Add simultaneously, consider adding a lock
        //   around LogQuestion or use a concurrent queue + a single writer task.
    }
}
