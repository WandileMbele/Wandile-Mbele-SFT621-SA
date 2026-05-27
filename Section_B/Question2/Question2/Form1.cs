namespace Question2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonGreet_Click(object sender, EventArgs e)
        {
            var name = textBoxName.Text?.Trim();
            if (string.IsNullOrEmpty(name))
            {
                labelGreeting.Text = "Please enter your name.";
            }
            else
            {
                labelGreeting.Text = $"Hello, {name}! Welcome.";
            }
        }
    }
}
