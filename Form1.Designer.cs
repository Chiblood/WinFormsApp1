namespace WinFormsApp1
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
            Names = new Label();
            lstNames = new ListBox();
            txtName = new TextBox();
            btnADD = new Button();
            SuspendLayout();
            // 
            // Names
            // 
            Names.AutoSize = true;
            Names.Location = new Point(12, 9);
            Names.Name = "Names";
            Names.Size = new Size(44, 15);
            Names.TabIndex = 0;
            Names.Text = "Names";
            // 
            // lstNames
            // 
            lstNames.FormattingEnabled = true;
            lstNames.ItemHeight = 15;
            lstNames.Location = new Point(12, 27);
            lstNames.Name = "lstNames";
            lstNames.Size = new Size(120, 94);
            lstNames.TabIndex = 1;
            // 
            // txtName
            // 
            txtName.Location = new Point(138, 27);
            txtName.Name = "txtName";
            txtName.Size = new Size(100, 23);
            txtName.TabIndex = 2;
            // 
            // btnADD
            // 
            btnADD.Location = new Point(138, 55);
            btnADD.Name = "btnADD";
            btnADD.Size = new Size(100, 23);
            btnADD.TabIndex = 3;
            btnADD.Text = "Add Name";
            btnADD.UseVisualStyleBackColor = true;
            btnADD.Click += btnADD_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(252, 141);
            Controls.Add(btnADD);
            Controls.Add(txtName);
            Controls.Add(lstNames);
            Controls.Add(Names);
            Name = "Form1";
            Text = "Names";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Names;
        private ListBox lstNames;
        private TextBox txtName;
        private Button btnADD;
    }
}
