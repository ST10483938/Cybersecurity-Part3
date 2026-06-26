using System.Media;

namespace CybersecurityChatbot
{
    public partial class MainForm : Form
    {
        private readonly ChatbotEngine chatbotEngine;

        public MainForm()
        {
            InitializeComponent();
            WireEvents();
            PlayVoiceGreeting();
            ShowWelcome();
            chatbotEngine = new ChatbotEngine();
        }

        private void WireEvents()
        {
            btnSend.Click += BtnSend_Click;
            txtInput.KeyDown += TxtInput_KeyDown;
            btnClear.Click += BtnClear_Click;
            {
                if (e.KeyCode == Keys.Enter)
                {
                    BtnSend_Click(this, EventArgs.Empty);
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                }
            }
            ;

            private void PlayVoiceGreeting()
        {
            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "greeting.wav");
                if (File.Exists(path))
                    using (var player = new SoundPlayer(path))
                    {
                        player.PlaySync();
                    }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not play voice greeting: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            private void ShowWelcome()
        {
            AppendBotMessage("Welcome to the Cybersecurity Awareness Bot!", Sentiment.Neutral);
            AppendBotMessage("I can help you with: password security, phishing awareness, and safe browsing tips.", Sentiment.Neutral);
            AppendBotMessage("You can also tell me your name" + "and I'll remember it", Sentiment.Neutral);
            AppendDivider();
        }

        private void SendMessage()
        {
            string userInput = txtInput.Text.Trim();
            if (string.IsNullOrEmpty(userInput))
                return;

            AppendUserMessage(userInput);
            txtInput.Clear();

            var (response, sentiment) = chatbotEngine.ProcessInput(userInput);
            AppendBotMessage(response, sentiment);
            UpdateStatusBar(sentiment);
            AppendDivider();
        }

        //Chat display methods
        private void AppendUserMessage(string message)
        {
            rtbChat.SelectStart(rtbChat.TextLength, 0);

            rtbChat.SelectionColor = Color.FromArgb(148, 163, 184);
            rtbChat.SelectionFont = new Font("Segoe UI", 10f, FontStyle.Bold);
            rtbChat.AppendText($"You: {text}\n");

        }

        private void AppendBotMessage(string message, Sentiment sentiment)
        {
            rtbChat.SelectStart(rtbChat.TextLength, 0);
            Color sentimentColor = sentiment switch
            {
                Sentiment.Worried => Color.FromArgb(251, 191, 37),
                sentiment.Curious => Color.FromArgb(74, 222, 128),
                Sentiment.Frestrated => Color.FromArgb(248, 113, 113),
                _ => Color.FromArgb(13, 148, 136)
            };
            rtbChat.SelectionColor = sentimentColor;
            rtbChat.SelectionFont = new Font("Segoe UI", 10f, FontStyle.Bold);
            rtbChat.AppendText($"Bot: {message}\n");

            rtbChat.SelectStart(rtbChat.TextLength, 0);
            rtbChat.SelectionColor = Color.FromArgb(226, 232, 240);
            rtbChat.AppendText($"[{text}]\n");

            rtbChat.ScrollToCaret();
        }

        private void AppendDivider()
        {

            rtbChat.SelectionColor = Color.FromArgb(51, 65, 85);
            rtbChat.AppendText(" " + new string('-', 55) + "\n");

        }
        private void UpdateStatusBar(Sentiment sentiment)
        {
            (string sentimentText, Color sentimentColor) = sentiment switch
            {
                Sentiment.Worried => ("Worried", Color.FromArgb(251, 191, 36)),
                Sentiment.Curious => ("Curious", Color.FromArgb(74, 222, 128)),
                Sentiment.Frestrated => ("Frustrated", Color.FromArgb(248, 113, 113)),
                _ => ("Neutral", Color.FromArgb(148, 210, 189))
            };

            lblSentiment.Text = $"Sentiment: {sentimentText}";
            lblSentiment.ForeColor = sentimentColor;

            // Update memory status
            string memoryStatus = chatbotEngine.MemoryStore.UserName != null ? $"Name stored: {chatbotEngine.MemoryStore.UserName}" : "Memory: No name stored yet";
        }

        // Add this field at the top of the class
        private bool _awaitingTaskTitle = false;
        private bool _awaitingTaskDesc = false;
        private bool _awaitingReminder = false;
        private string _pendingTitle = "";
        private string _pendingDesc = "";

        // Replace SendMessage() with this updated version:
        private void SendMessage()
        {
            string input = txtInput.Text.Trim();
            if (string.IsNullOrWhiteSpace(input)) return;

            AppendUserMessage(input);
            txtInput.Clear();

            string lower = input.ToLower();

            // Task creation flow 
            if (_awaitingTaskTitle)
            {
                _pendingTitle = input;
                _awaitingTaskTitle = false;
                _awaitingTaskDesc = true;
                AppendBotMessage("Got it! What's the description for this task?",
                                 Sentiment.Neutral);
                return;
            }

            if (_awaitingTaskDesc)
            {
                _pendingDesc = input;
                _awaitingTaskDesc = false;
                _awaitingReminder = true;
                AppendBotMessage("Would you like to set a reminder? (e.g. 'tomorrow', " +
                                 "'in 3 days') or type 'none'.", Sentiment.Neutral);
                return;
            }

            if (_awaitingReminder)
            {
                string reminder = input.ToLower() == "none" ? "" : input;
                _awaitingReminder = false;
                try
                {
                    _engine.Db.AddTask(_pendingTitle, _pendingDesc, reminder);
                    _engine.Db.LogAction($"Task added: '{_pendingTitle}'");
                    string msg = $" Task added: '{_pendingTitle}'";
                    if (!string.IsNullOrEmpty(reminder)) msg += $"\n Reminder set for '{reminder}'.";
                    AppendBotMessage(msg, Sentiment.Neutral);
                }
                catch (Exception ex)
                {
                    AppendBotMessage($"Database error: {ex.Message}", Sentiment.Neutral);
                }
                AppendDivider();
                return;
            }

            //  Task commands 
            if (lower.Contains("add task") || lower.Contains("add a task") ||
                lower.Contains("new task"))
            {
                _awaitingTaskTitle = true;
                AppendBotMessage("Sure! What's the title of the task?", Sentiment.Neutral);
                AppendDivider();
                return;
            }

            if (lower.Contains("show tasks") || lower.Contains("my tasks") ||
                lower.Contains("view tasks"))
            {
                ShowTasks();
                return;
            }

            if (lower.StartsWith("complete task ") || lower.StartsWith("done task "))
            {
                string numStr = lower.Replace("complete task", "")
                                     .Replace("done task", "").Trim();
                if (int.TryParse(numStr, out int id))
                {
                    _engine.Db.MarkComplete(id);
                    _engine.Db.LogAction($"Task {id} marked complete.");
                    AppendBotMessage($" Task {id} marked as complete!", Sentiment.Neutral);
                }
                else
                    AppendBotMessage("Please type 'complete task [number]'.",
                                     Sentiment.Neutral);
                AppendDivider();
                return;
            }

            if (lower.StartsWith("delete task "))
            {
                string numStr = lower.Replace("delete task", "").Trim();
                if (int.TryParse(numStr, out int id))
                {
                    _engine.Db.DeleteTask(id);
                    _engine.Db.LogAction($"Task {id} deleted.");
                    AppendBotMessage($"Task {id} deleted.", Sentiment.Neutral);
                }
                else
                    AppendBotMessage("Please type 'delete task [number]'.",
                                     Sentiment.Neutral);
                AppendDivider();
                return;
            }

            // Normal chatbot engine 
            var (reply, sentiment) = _engine.ProcessInput(input);
            AppendBotMessage(reply, sentiment);
            UpdateStatusBar(sentiment);
            AppendDivider();
        }

        private void ShowTasks()
        {
            try
            {
                var tasks = _engine.Db.GetTasks();
                if (tasks.Count == 0)
                {
                    AppendBotMessage("No tasks found. Type 'add task' to create one.",
                                     Sentiment.Neutral);
                    return;
                }
                AppendBotMessage(" Your Tasks:", Sentiment.Neutral);
                foreach (var t in tasks)
                {
                    string status = t.Done;
                    string reminder = string.IsNullOrEmpty(t.Reminder)
                        ? "" : $" |     gv{t.Reminder}";
                    AppendBotMessage($"  [{t.Id}] {status} {t.Title}{reminder}\n" +
                                     $"       {t.Description}", Sentiment.Neutral);
                }
            }
            catch (Exception ex)
            {
                AppendBotMessage($"Could not load tasks: {ex.Message}", Sentiment.Neutral);
            }
            AppendDivider();
        }

        private void ShowWelcome()
        {
            AppendBotMessage("Welcome to the Cybersecurity Awareness Bot! 🔐",
                             Sentiment.Neutral);
            AppendBotMessage("Commands you can use:", Sentiment.Neutral);
            AppendBotMessage(
                "  • 'add task' — add a cybersecurity task\n" +
                "  • 'show tasks' — view all tasks\n" +
                "  • 'complete task [id]' — mark a task done\n" +
                "  • 'delete task [id]' — remove a task\n" +
                "  • 'start quiz' — test your knowledge\n" +
                "  • 'show activity log' — see recent actions\n" +
                "  • Ask anything about cybersecurity!",
                Sentiment.Neutral);
            AppendDivider();
        }


