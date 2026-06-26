using System;

namespace CybersecurityChatbot
{
    public class ChatbotEngine
    {

        private readonly ResponseHandler _responseHandler = new();
        private readonly SentimentDetector _sentimentDetector = new();
        private readonly NlpProcessor _nlp = new();
        public readonly MemoryStore Memory = new();
        public readonly QuizEngine Quiz = new();
        public readonly DatabaseHelper Db = new();

        private string _lastTopic = "";
        public bool QuizActive = false;

        public (string reply, Sentiment sentiment) ProcessInput(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return ("Please type a message first.", Sentiment.Neutral);

            string lower = input.ToLower();

            // Active quiz
            if (QuizActive)
            {
                if (Quiz.IsFinished)
                {
                    QuizActive = false;
                    return (Quiz.FinalMessage(), Sentiment.Neutral);
                }

                // Accept A/B/C/D or 0/1/2/3
                int choice = -1;
                if (lower == "a" || lower == "1") choice = 0;
                else if (lower == "b" || lower == "2") choice = 1;
                else if (lower == "c" || lower == "3") choice = 2;
                else if (lower == "d" || lower == "4") choice = 3;

                if (choice == -1)
                    return ("Please answer A, B, C or D.", Sentiment.Neutral);

                var (_, feedback) = Quiz.Answer(choice);
                Db.LogAction("Quiz question answered.");

                if (Quiz.IsFinished)
                {
                    QuizActive = false;
                    return (feedback + "\n\n" + Quiz.FinalMessage(), Sentiment.Neutral);
                }

                var next = Quiz.Current;
                string nextQ = $"{feedback}\n\n❓ {next.Question}\n" +
                               string.Join("\n", next.Options);
                return (nextQ, Sentiment.Neutral);
            }

            // NLP intent detection
            string intent = _nlp.DetectIntent(input);

            // Start quiz
            if (intent == "quiz")
            {
                Quiz.Reset();
                QuizActive = true;
                Db.LogAction("Quiz started.");
                var first = Quiz.Current;
                return ($" Quiz started! {Quiz.Total} questions.\n\n" +
                        $"{first.Question}\n" +
                        string.Join("\n", first.Options), Sentiment.Neutral);
            }

            // Show activity log
            if (intent == "log")
            {
                var log = Db.GetRecentLog(10);
                if (log.Count == 0)
                    return ("No activity recorded yet.", Sentiment.Neutral);
                return ("Here's a summary of recent actions:\n" +
                        string.Join("\n", log.Select((l, i) => "{i + 1}. {l}")),
                        Sentiment.Neutral);
            }

            // Memory: store name
            if (lower.Contains("my name is"))
            {
                string name = input.ToLower().Replace("my name is", "").Trim();
                name = char.ToUpper(name[0]) + name[1..];
                Memory.UserName = name;
                Memory.Remember("name", name);
                Db.LogAction($"User name stored: {name}");
                return ("Nice to meet you, {name}! I'll remember that.", Sentiment.Neutral);
            }

            // Memory recall
            if (lower.Contains("what do you remember"))
                return ("Here's what I know: {Memory.Recall()}", Sentiment.Neutral);

            // Follow-up conversation flow
            if ((lower.Contains("tell me more") || lower.Contains("give me another tip") ||
                 lower.Contains("explain") || lower.Contains("more details")) &&
                !string.IsNullOrEmpty(_lastTopic))
            {
                return ($"More about {_lastTopic}: " +
                        _responseHandler.GetResponse(_lastTopic), Sentiment.Neutral);
            }

            // Sentiment
            Sentiment sentiment = _sentimentDetector.Detect(input);
            string sentimentMsg = _sentimentDetector.GetSentimentResponse(sentiment);

            // Cybersecurity response
            string response = _responseHandler.GetResponse(input);

            foreach (string topic in new[] { "password","phishing","scam",
                                             "privacy","malware","vpn","2fa" })
                if (lower.Contains(topic)) { _lastTopic = topic; break; }

            Db.LogAction($"User asked: {input[..Math.Min(50, input.Length)]}");

            string full = string.IsNullOrEmpty(sentimentMsg)
                ? response
                : "{sentimentMsg}\n\n{response}";

            return (full, sentiment);
        }
    }
}

