namespace ScriptureGenerator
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            TypeCombo = new ComboBox();
            TypeLabel = new Label();
            VerseLabel = new Label();
            ScriptureLabel = new Label();
            MeaningLabel = new Label();
            SelectButton = new Button();
            ScriptureButton = new Button();
            MeaningButton = new Button();
            VerseButton = new Button();
            SuspendLayout();
            // 
            // TypeCombo
            // 
            TypeCombo.BackColor = Color.Gold;
            TypeCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            TypeCombo.FlatStyle = FlatStyle.Popup;
            TypeCombo.FormattingEnabled = true;
            TypeCombo.Location = new Point(75, 28);
            TypeCombo.Name = "TypeCombo";
            TypeCombo.Size = new Size(200, 33);
            TypeCombo.TabIndex = 0;
            // 
            // TypeLabel
            // 
            TypeLabel.AutoSize = true;
            TypeLabel.BackColor = Color.Transparent;
            TypeLabel.Font = new Font("Monotype Corsiva", 12F, FontStyle.Bold);
            TypeLabel.ForeColor = Color.Gold;
            TypeLabel.Location = new Point(12, 28);
            TypeLabel.Name = "TypeLabel";
            TypeLabel.Size = new Size(64, 28);
            TypeLabel.TabIndex = 1;
            TypeLabel.Text = "Type:";
            TypeLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // VerseLabel
            // 
            VerseLabel.Anchor = AnchorStyles.Top;
            VerseLabel.AutoSize = true;
            VerseLabel.BackColor = Color.FromArgb(120, 192, 155, 35);
            VerseLabel.Font = new Font("Georgia", 10F, FontStyle.Bold);
            VerseLabel.ForeColor = Color.FromArgb(30, 21, 17);
            VerseLabel.Location = new Point(248, 400);
            VerseLabel.MaximumSize = new Size(400, 28);
            VerseLabel.Name = "VerseLabel";
            VerseLabel.Size = new Size(74, 24);
            VerseLabel.TabIndex = 5;
            VerseLabel.Text = "Verse:";
            VerseLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ScriptureLabel
            // 
            ScriptureLabel.AutoSize = true;
            ScriptureLabel.BackColor = Color.FromArgb(120, 192, 155, 35);
            ScriptureLabel.Font = new Font("Georgia", 10F, FontStyle.Bold);
            ScriptureLabel.ForeColor = Color.FromArgb(30, 21, 17);
            ScriptureLabel.Location = new Point(75, 169);
            ScriptureLabel.MaximumSize = new Size(300, 400);
            ScriptureLabel.Name = "ScriptureLabel";
            ScriptureLabel.Size = new Size(114, 24);
            ScriptureLabel.TabIndex = 6;
            ScriptureLabel.Text = "Scripture:";
            // 
            // MeaningLabel
            // 
            MeaningLabel.AutoSize = true;
            MeaningLabel.BackColor = Color.FromArgb(120, 192, 155, 35);
            MeaningLabel.Font = new Font("Georgia", 10F, FontStyle.Bold);
            MeaningLabel.ForeColor = Color.FromArgb(30, 21, 17);
            MeaningLabel.Location = new Point(425, 169);
            MeaningLabel.MaximumSize = new Size(300, 400);
            MeaningLabel.Name = "MeaningLabel";
            MeaningLabel.Size = new Size(107, 24);
            MeaningLabel.TabIndex = 7;
            MeaningLabel.Text = "Meaning:";
            // 
            // SelectButton
            // 
            SelectButton.BackColor = Color.FromArgb(120, 192, 155, 35);
            SelectButton.FlatAppearance.BorderColor = Color.Gold;
            SelectButton.FlatAppearance.BorderSize = 0;
            SelectButton.FlatStyle = FlatStyle.Popup;
            SelectButton.Font = new Font("Monotype Corsiva", 12F, FontStyle.Bold);
            SelectButton.Location = new Point(601, 28);
            SelectButton.Margin = new Padding(0);
            SelectButton.Name = "SelectButton";
            SelectButton.Size = new Size(112, 34);
            SelectButton.TabIndex = 8;
            SelectButton.Text = "Select";
            SelectButton.UseVisualStyleBackColor = false;
            SelectButton.Click += SelectButton_Click;
            // 
            // ScriptureButton
            // 
            ScriptureButton.BackColor = Color.FromArgb(120, 192, 155, 35);
            ScriptureButton.FlatStyle = FlatStyle.Popup;
            ScriptureButton.Image = (Image)resources.GetObject("ScriptureButton.Image");
            ScriptureButton.Location = new Point(250, 169);
            ScriptureButton.Name = "ScriptureButton";
            ScriptureButton.Size = new Size(25, 25);
            ScriptureButton.TabIndex = 9;
            ScriptureButton.UseVisualStyleBackColor = false;
            ScriptureButton.Click += ScriptureButton_Click;
            // 
            // MeaningButton
            // 
            MeaningButton.BackColor = Color.FromArgb(120, 192, 155, 35);
            MeaningButton.FlatStyle = FlatStyle.Popup;
            MeaningButton.Image = (Image)resources.GetObject("MeaningButton.Image");
            MeaningButton.Location = new Point(589, 168);
            MeaningButton.Name = "MeaningButton";
            MeaningButton.Size = new Size(25, 25);
            MeaningButton.TabIndex = 10;
            MeaningButton.UseVisualStyleBackColor = false;
            MeaningButton.Click += MeaningButton_Click;
            // 
            // VerseButton
            // 
            VerseButton.BackColor = Color.FromArgb(120, 192, 155, 35);
            VerseButton.FlatStyle = FlatStyle.Popup;
            VerseButton.Image = (Image)resources.GetObject("VerseButton.Image");
            VerseButton.Location = new Point(369, 400);
            VerseButton.Name = "VerseButton";
            VerseButton.Size = new Size(25, 25);
            VerseButton.TabIndex = 11;
            VerseButton.UseVisualStyleBackColor = false;
            VerseButton.Click += VerseButton_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(VerseButton);
            Controls.Add(MeaningButton);
            Controls.Add(ScriptureButton);
            Controls.Add(SelectButton);
            Controls.Add(MeaningLabel);
            Controls.Add(ScriptureLabel);
            Controls.Add(VerseLabel);
            Controls.Add(TypeLabel);
            Controls.Add(TypeCombo);
            DoubleBuffered = true;
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "Scripture Generator";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox TypeCombo;
        private Label TypeLabel;
        private Label VerseLabel;
        private Label ScriptureLabel;
        private Label MeaningLabel;
        private Button SelectButton;
        private Button ScriptureButton;
        private Button MeaningButton;
        private Button VerseButton;
    }
}
