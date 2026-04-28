using System;
using System.Windows.Forms;

namespace FavouriteLanguagesApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string lang = txtLanguage.Text.Trim();

            if (string.IsNullOrWhiteSpace(lang))
            {
                MessageBox.Show("Please enter a programming language.");
                return;
            }

            if (lstLanguages.Items.Contains(lang))
            {
                MessageBox.Show("This language is already in the list.");
                return;
            }

            lstLanguages.Items.Add(lang);
            txtLanguage.Clear();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (lstLanguages.SelectedItem == null)
            {
                MessageBox.Show("Please select a language to remove.");
                return;
            }

            string removed = lstLanguages.SelectedItem.ToString();
            lstLanguages.Items.Remove(removed);

            lblRemoved.Text = $"Removed '{removed}' at {DateTime.Now:dd MMM yyyy HH:mm:ss}";
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}