namespace Section_C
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
        private System.Windows.Forms.Label lblOutput;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.TextBox txtMake;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnFind;
        private System.Windows.Forms.Label lblCodeLabel;
        private System.Windows.Forms.Label lblMakeLabel;
        private System.Windows.Forms.Label lblQuantityLabel;

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Text = "Form1";

            // Output label (large single-line area at top)
            this.lblOutput = new System.Windows.Forms.Label();
            this.lblOutput.Location = new Point(20, 20);
            this.lblOutput.Size = new Size(740, 36);
            this.lblOutput.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblOutput.AutoSize = false;
            this.lblOutput.Name = "lblOutput";
            this.lblOutput.Text = string.Empty;

            // Mobile Code label and textbox
            this.lblCodeLabel = new System.Windows.Forms.Label();
            this.lblCodeLabel.Location = new Point(40, 80);
            this.lblCodeLabel.Size = new Size(100, 23);
            this.lblCodeLabel.Text = "Mobile Code";

            this.txtCode = new System.Windows.Forms.TextBox();
            this.txtCode.Location = new Point(160, 78);
            this.txtCode.Size = new Size(200, 23);
            this.txtCode.Name = "txtCode";

            // Make label and textbox
            this.lblMakeLabel = new System.Windows.Forms.Label();
            this.lblMakeLabel.Location = new Point(40, 120);
            this.lblMakeLabel.Size = new Size(100, 23);
            this.lblMakeLabel.Text = "Make";

            this.txtMake = new System.Windows.Forms.TextBox();
            this.txtMake.Location = new Point(160, 118);
            this.txtMake.Size = new Size(200, 23);
            this.txtMake.Name = "txtMake";

            // Quantity label and textbox
            this.lblQuantityLabel = new System.Windows.Forms.Label();
            this.lblQuantityLabel.Location = new Point(40, 160);
            this.lblQuantityLabel.Size = new Size(100, 23);
            this.lblQuantityLabel.Text = "Quantity";

            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.txtQuantity.Location = new Point(160, 158);
            this.txtQuantity.Size = new Size(200, 23);
            this.txtQuantity.Name = "txtQuantity";

            // Buttons: Add, Delete, Find
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnAdd.Location = new Point(80, 210);
            this.btnAdd.Size = new Size(100, 36);
            this.btnAdd.Text = "Add";
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            this.btnDelete = new System.Windows.Forms.Button();
            this.btnDelete.Location = new Point(300, 210);
            this.btnDelete.Size = new Size(100, 36);
            this.btnDelete.Text = "Delete";
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            this.btnFind = new System.Windows.Forms.Button();
            this.btnFind.Location = new Point(520, 210);
            this.btnFind.Size = new Size(100, 36);
            this.btnFind.Text = "Find";
            this.btnFind.Name = "btnFind";
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);

            // Add controls to the form
            this.Controls.Add(this.lblOutput);
            this.Controls.Add(this.lblCodeLabel);
            this.Controls.Add(this.txtCode);
            this.Controls.Add(this.lblMakeLabel);
            this.Controls.Add(this.txtMake);
            this.Controls.Add(this.lblQuantityLabel);
            this.Controls.Add(this.txtQuantity);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnFind);
        }

        #endregion
    }
}
