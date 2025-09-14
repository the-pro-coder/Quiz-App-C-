using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuizAppOOP
{
    internal class Quiz
    {
        private Question[] _questions;
        private int _score;

        public Quiz(Question[] questions)
        {
            this._questions = questions;
            _score = 0;
        }

        public void StartQuiz()
        {
            Console.WriteLine("Welcome to the Quiz!");
            int questionNumber = 0; // to display question numbers
            
            foreach (Question question in _questions)
            {
                if (questionNumber >= 1)
                {
                    Thread.Sleep(3200);
                    Console.Clear();
                }
                Console.WriteLine($"Question {++questionNumber}:");
                DisplayQuestion(question);
                int userChoice = GetUserChoice();
                if (question.IsCorrectAnswer(userChoice)) {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Correct!");
                    _score++;
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("Wrong!");
                    Console.ResetColor();
                    Console.Write(" The correct answer was ");
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.Write($"({question.CorrectAnswerIndex + 1}) ");
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"{ question.Answers[question.CorrectAnswerIndex]}");
                    Console.ResetColor();
                }

            }
            Thread.Sleep(3200);
            Console.Clear();
            DisplayResults();
        }

        private void DisplayResults()
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("  ┌───────────────────────────────────────────────┐");
            Console.WriteLine("  │                                               │");
            Console.WriteLine("  │                    Results                    │");
            Console.WriteLine("  │                                               │");
            Console.WriteLine("  └───────────────────────────────────────────────┘");
            Console.ResetColor();

            Console.WriteLine($"  Quiz finished. Your score is {_score} out of {_questions.Length}");

            double percentage =  (double) _score / (double) _questions.Length;

            if (percentage >= 0.8)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("  Excellent Work!");
            }
            else if (percentage >= 0.5)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("  Good effort!");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("  Keep practicing!");
            }
            Console.ResetColor();

        }

        private void DisplayQuestion(Question question)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  ┌────────────────────────────────────────────────┐");
            Console.WriteLine("  │                                                │");
            Console.WriteLine("  │                    Question                    │");
            Console.WriteLine("  │                                                │");
            Console.WriteLine("  └────────────────────────────────────────────────┘");
            Console.ResetColor();

            Console.Write("  ");
            Console.WriteLine(question.QuestionText);

            for (int i = 0; i < question.Answers.Length; i++)
            {
                Console.ForegroundColor = ConsoleColor.Cyan; // changes the text color
                Console.Write("   ");
                Console.Write(i + 1);
                Console.ResetColor(); // resets the foreground text color
                Console.WriteLine($". {question.Answers[i]}");
            }
        }
        private int GetUserChoice()
        {
            Console.Write("Your answer (number): ");
            string input = Console.ReadLine();
            int choice = 0;
            while (!int.TryParse(input, out choice) || choice < 1 || choice > 4)
            {
                Console.Write("Invalid choice. Please enter a number between 1 and 4: ");
                input = Console.ReadLine();
            }

            return choice - 1; // adjust to 0 indexed array
        }
    }
}
