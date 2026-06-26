namespace CybersecurityChatbot
{
    public class NlpProcessor
    {
        // Keyword variations mapped to intent
        private static readonly Dictionary<string, string> _intents = new()
        {
            // Task intent
            { "add task","add_task"},
            { "add a task","add_task"},
            { "create task","add_task"},
            { "new task","add_task"},

            // Reminder intent
            { "remind me","reminder"},
            { "set reminder","reminder"},
            { "set a reminder","reminder"},
            { "reminder for","reminder"},

            // Quiz intent
            { "start quiz","quiz"},
            { "take quiz","quiz"},
            { "quiz","quiz"},

            // Log intent
            { "show activity","log"},
            { "activity log","log"},
            { "what have you done","log"},
            { "show log","log"},

            // Cybersecurity keywords
            { "password","cyber"},
            { "phishing","cyber"},
            { "2fa","cyber"},
            { "two-factor","cyber"},
            { "malware","cyber"},
            { "vpn","cyber"},
            { "scam","cyber"},
            { "privacy","cyber"},
        };

        public string DetectIntent(string input)
        {
            string lower = input.ToLower();
            foreach (var kvp in _intents)
                if (lower.Contains(kvp.Key))
                    return kvp.Value;
            return "unknown";
        }
    }
}