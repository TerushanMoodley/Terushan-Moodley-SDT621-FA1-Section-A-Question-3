namespace FavouriteLanguagesApp
{
    partial class Form1
    {
        // This variable helps the form keep track of background components that need to be cleaned up later.
        private System.ComponentModel.IContainer components = null;

        // --- UI CONTROLS DECLARATION ---
        // Here we are declaring all the visual pieces we plan to put on the screen. 
        // We declare them up here at the "class level" so that any other method in Form1 can access them.
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.ListBox lstLanguages;
        private System.Windows.Forms.TextBox txtLanguage;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Label lblRemoved;

        // --- MEMORY CLEANUP ---
        // This method automatically runs when the form is closed to free up the computer's memory.
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        // --- THE UI BUILDER ---
        // This is the engine that actually constructs the visual layout when the application starts.
        private void InitializeComponent()
        {
            // This temporarily pauses the form from drawing itself until we finish adding all the pieces.
            SuspendLayout();

            // 1. Build the Main Title Label
            lblTitle = new Label
            {
                AutoSize = true, // Lets the label grow to fit the text automatically
                Font = new Font("Segoe UI", 12F, FontStyle.Bold), // Sets a nice, bold header font
                Location = new Point(197, 9), // Positions it near the top center
                Name = "lblTitle",
                Size = new Size(458, 32),
                TabIndex = 0,
                Text = "My Favourite Programming Languages"
            };

            // 2. Build the ListBox for the languages
            lstLanguages = new ListBox
            {
                FormattingEnabled = true,
                Location = new Point(269, 44),
                Name = "lstLanguages",
                Size = new Size(300, 172), // Makes it a nice big box
                TabIndex = 1
            };
            // Automatically populate the list with some default starting languages
            lstLanguages.Items.AddRange(new object[] { "C#", "Python", "Java", "JavaScript", "Go" });

            // 3. Build the TextBox where the user will type new languages
            txtLanguage = new TextBox
            {
                Location = new Point(269, 222),
                Name = "txtLanguage",
                Size = new Size(300, 34),
                TabIndex = 2
            };

            // 4. Build the Blue "Add Language" Button
            btnAdd = new Button
            {
                BackColor = Color.Blue,
                Location = new Point(291, 262),
                Name = "btnAdd",
                Size = new Size(120, 40),
                TabIndex = 3,
                Text = "Add Language",
                UseVisualStyleBackColor = false
            };
            // This line wires up the button so that clicking it triggers the 'btnAdd_Click' code block.
            btnAdd.Click += btnAdd_Click;

            // 5. Build the Red "Remove" Button
            btnRemove = new Button
            {
                BackColor = Color.IndianRed,
                Location = new Point(417, 262),
                Name = "btnRemove",
                Size = new Size(120, 40),
                TabIndex = 4,
                Text = "Remove",
                UseVisualStyleBackColor = false
            };
            // Wires up the button to trigger the 'btnRemove_Click' code block.
            btnRemove.Click += btnRemove_Click;

            // 6. Build the hidden status label at the bottom
            lblRemoved = new Label
            {
                AutoSize = true,
                ForeColor = Color.DarkRed, // Makes the text dark red for emphasis
                Location = new Point(20, 330),
                Name = "lblRemoved",
                Size = new Size(0, 28),
                TabIndex = 5
                // Notice there is no 'Text' property set here, so it starts out blank/invisible!
            };

            // --- CONFIGURE THE MAIN WINDOW (THE CANVAS) ---
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(834, 480); // Sets the overall width and height of the window
            Font = new Font("Segoe UI", 10F); // Sets the default font for the whole window
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen; // Forces the app to open exactly in the middle of the user's monitor
            Text = "Favourite Programming Languages";

            // --- ATTACH EVERYTHING TO THE CANVAS ---
            // Up to this point, all the buttons and boxes existed only in memory. 
            // These lines actually "glue" them onto the form so the user can see them.
            Controls.Add(lblTitle);
            Controls.Add(lstLanguages);
            Controls.Add(txtLanguage);
            Controls.Add(btnAdd);
            Controls.Add(btnRemove);
            Controls.Add(lblRemoved);

            // Wires up an event for when the form first loads up
            Load += Form1_Load;

            // Tells the form it is allowed to draw itself on the screen now that we are done building it.
            ResumeLayout(false);
            PerformLayout();
        }
    }
}