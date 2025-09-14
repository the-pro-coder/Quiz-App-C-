namespace QuizAppOOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Question[] questions = new Question[]
            {
                new Question("What is the capital of Germany?",
                new string[] {"Paris", "Berlin", "London", "Madrid"},
                1),
                new Question("What is 2 + 2?",
                new string[] {"2", "3", "4", "5"},
                2),
                new Question("Who wrote \"Hamlet\"?", // Question text
                new string[] {"Goethe", "Austen", "Dickens", "Shakespeare"}, // Answers array
                3)
            };
            Quiz myQuiz = new Quiz(questions);
            myQuiz.StartQuiz();
            Console.ReadKey();
        }
    }
}
