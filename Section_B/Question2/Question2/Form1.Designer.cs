namespace Question2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            this.labelPrompt = new System.Windows.Forms.Label();
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.buttonGreet = new System.Windows.Forms.Button();
            this.labelGreeting = new System.Windows.Forms.Label();
            SuspendLayout();
            // 
            // labelPrompt
            // 
            this.labelPrompt.AutoSize = true;
            this.labelPrompt.Location = new System.Drawing.Point(24, 24);
            this.labelPrompt.Name = "labelPrompt";
            this.labelPrompt.Size = new System.Drawing.Size(95, 15);
            this.labelPrompt.TabIndex = 0;
            this.labelPrompt.Text = "Enter your name:";
            // 
            // textBoxName
            // 
            this.textBoxName.Location = new System.Drawing.Point(24, 48);
            this.textBoxName.Name = "textBoxName";
            this.textBoxName.Size = new System.Drawing.Size(300, 23);
            this.textBoxName.TabIndex = 1;
            // 
            // buttonGreet
            // 
            this.buttonGreet.Location = new System.Drawing.Point(24, 88);
            this.buttonGreet.Name = "buttonGreet";
            this.buttonGreet.Size = new System.Drawing.Size(100, 30);
            this.buttonGreet.TabIndex = 2;
            this.buttonGreet.Text = "Greet";
            this.buttonGreet.UseVisualStyleBackColor = true;
            this.buttonGreet.Click += new System.EventHandler(this.buttonGreet_Click);
            // 
            // labelGreeting
            // 
            this.labelGreeting.AutoSize = true;
            this.labelGreeting.Location = new System.Drawing.Point(24, 136);
            this.labelGreeting.Name = "labelGreeting";
            this.labelGreeting.Size = new System.Drawing.Size(0, 15);
            this.labelGreeting.TabIndex = 3;
            // 
            // Form1
            // 
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(360, 200);
            Controls.Add(this.labelGreeting);
            Controls.Add(this.buttonGreet);
            Controls.Add(this.textBoxName);
            Controls.Add(this.labelPrompt);
            this.AcceptButton = this.buttonGreet;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Greeting App";
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label labelPrompt;
        private System.Windows.Forms.TextBox textBoxName;
        private System.Windows.Forms.Button buttonGreet;
        private System.Windows.Forms.Label labelGreeting;

        #endregion
    }
}
