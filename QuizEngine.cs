namespace CybersecurityChatbot
{
    public class QuizQuestion
    {
        public string Question { get; set; } = "";
        public string[] Options { get; set; } = Array.Empty<string>();
        public int Answer { get; set; }  // 0-based index
        public string Explanation { get; set; } = "";
    }

    public class QuizEngine
    {
        private int _current = 0;
        private int _score = 0;

        public readonly List<QuizQuestion> Questions = new()
        {
            new() {
                Question    = "What should you do if you receive an email asking for your password?",
                Options     = new[]{"A) Reply with it","B) Delete it","C) Report as phishing","D) Ignore it"},
                Answer      = 2,
                Explanation = "Reporting phishing emails helps prevent scams."
            },
            new() {
                Question    = "What does 2FA stand for?",
                Options     = new[]{"A) Two-Factor Authentication","B) Two-File Access","C) Trusted File Authority","D) Two-Form Authorisation"},
                Answer      = 0,
                Explanation = "2FA adds a second login step for extra security."
            },
            new() {
                Question    = "What makes a strong password?",
                Options     = new[]{"A) Your name","B) 12+ chars with symbols","C) 1234","D) Your birthday"},
                Answer      = 1,
                Explanation = "Strong passwords use 12+ characters with mixed types."
            },
            new() {
                Question    = "What is phishing?",
                Options     = new[]{"A) A sport","B) Safe browsing","C) A fake email to steal info","D) A VPN feature"},
                Answer      = 2,
                Explanation = "Phishing tricks users into revealing personal data."
            },
            new() {
                Question    = "What does a VPN do?",
                Options     = new[]{"A) Speeds up internet","B) Encrypts your traffic","C) Deletes malware","D) Creates passwords"},
                Answer      = 1,
                Explanation = "VPNs encrypt internet traffic to protect your privacy."
            },
            new() {
                Question    = "Which is safest on public Wi-Fi?",
                Options     = new[]{"A) Online banking","B) Shopping","C) Using a VPN","D) Sharing files"},
                Answer      = 2,
                Explanation = "A VPN protects your data on unsecured networks."
            },
            new() {
                Question    = "What is malware?",
                Options     = new[]{"A) A browser","B) Harmful software","C) A firewall","D) A search engine"},
                Answer      = 1,
                Explanation = "Malware is software designed to harm your device."
            },
            new() {
                Question    = "How often should you update passwords?",
                Options     = new[]{"A) Never","B) Every 10 years","C) Regularly (every 3-6 months)","D) Only when hacked"},
                Answer      = 2,
                Explanation = "Regular updates reduce the risk of account breaches."
            },
            new() {
                Question    = "What is social engineering?",
                Options     = new[]{"A) Building websites","B) Tricking people for info","C) Coding apps","D) Network setup"},
                Answer      = 1,
                Explanation = "Social engineering manipulates people into revealing data."
            },
            new() {
                Question    = "True or False: Antivirus software removes all threats.",
                Options     = new[]{"A) True","B) False"},
                Answer      = 1,
                Explanation = "Antivirus helps but cannot catch every new threat."
            },
        };

        public bool IsFinished => _current >= Questions.Count;
        public int Score => _score;
        public int Total => Questions.Count;
        public QuizQuestion Current => Questions[_current];

        public (bool correct, string feedback) Answer(int choice)
        {
            var q = Questions[_current];
            bool correct = choice == q.Answer;
            if (correct) _score++;
            _current++;
            string msg = correct
                ? "Correct! {q.Explanation}"
                : "Wrong. {q.Explanation}";
            return (correct, msg);
        }

        public string FinalMessage()
        {
            if (_score >= 9) return " {_score}/{Total} — Cybersecurity Pro!";
            if (_score >= 7) return " {_score}/{Total} — Great job! Keep learning.";
            if (_score >= 5) return " {_score}/{Total} — Good effort. Review the topics.";
            return " {_score}/{Total} — Keep practising to stay safe online!";
        }

        public void Reset() { _current = 0; _score = 0; }
    }
