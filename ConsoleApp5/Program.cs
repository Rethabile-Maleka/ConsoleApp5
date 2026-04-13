using System;
using System.Speech.Synthesis;

namespace CybersecurityAwarenessBot
{
    class Program
    {
        static void Main(string[] args)
        {
            // Initialize the chatbot
            Chatbot chatbot = new Chatbot();

            // Play voice greeting
            PlayVoiceGreeting();

            // Display ASCII image
            DisplayAsciiImage();

            // Start the chatbot
            chatbot.Start();
        }

        static void PlayVoiceGreeting()
        {
            SpeechSynthesizer speech = new SpeechSynthesizer();
            speech.Volume = 100;
            speech.Rate = 0;
            speech.Speak("Hello! Welcome to the Cybersecurity Awareness Bot. I'm here to help you stay safe online.");
        }

        static void DisplayAsciiImage()
        {
            Console.WriteLine(@"
 _____ _____ _____ _____ _____ _____ _____ _____ 
/  _  \  _  |  _  |  _  |  _  |  _  |  _  |  _  \
|  |  |  |  |  _  | |_| | |_| | |_| | |_| | |_) |
|  |  |  |  | |_| |  _  |  _  |  _  |  _  |  _  /
|  |__|  |__|  _  | | | | | | | | | | | | | | \ \
\_____/_____/_____/_/   \_/   \_/   \_/   \_/ \_\_/
");
        }
    }
}

namespace CybersecurityAwarenessBot
{
    public class Chatbot
    {
        private string _username;

        public void Start()
        {
            Console.WriteLine("Please enter your name:");
            _username = Console.ReadLine();

            Console.WriteLine($"Hello, {_username}! How can I assist you today?");

            while (true)
            {
                string input = Console.ReadLine();

                if (string.IsNullOrEmpty(input))
                {
                    Console.WriteLine("I didn't quite understand that. Could you rephrase?");
                    continue;
                }

                string response = GetResponse(input);

                Console.WriteLine(response);
            }
        }

        private string GetResponse(string input)
        {
            // TO DO: Implement response logic
            switch (input.ToLower())
            {
                case "how are you?":
                    return "I'm doing well, thank you for asking!";
                case "what's your purpose?":
                    return "I'm here to help you stay safe online.";
                case "what can i ask you about?":
                    return "You can ask me about password safety, phishing, and safe browsing.";
                default:
                    return "I didn't quite understand that. Could you rephrase?";
            }
        }
    }
}

namespace CybersecurityAwarenessBot
{
    public class Responses
    {
        public static string Greeting(string username)
        {
            return $"Hello, {username}! How can I assist you today?";
        }

        public static string PasswordSafety()
        {
            return "To stay safe online, use strong and unique passwords for all accounts.";
        }

        public static string Phishing()
        {
            return "Be cautious of suspicious emails and links, and never provide personal information to unknown sources.";
        }

        public static string SafeBrowsing()
        {
            return "Always use a reputable antivirus program and keep your browser up to date.";
        }
    }
}
