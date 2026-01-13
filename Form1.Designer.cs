namespace dodajPracownika
{
    partial class Form1
    {
        /// <summary>
        /// Wymagana zmienna projektanta.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Wyczyść wszystkie używane zasoby.
        /// </summary>
        /// <param name="disposing">prawda, jeżeli zarządzane zasoby powinny zostać zlikwidowane; Fałsz w przeciwnym wypadku.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Kod generowany przez Projektanta formularzy systemu Windows

        /// <summary>
        /// Metoda wymagana do obsługi projektanta — nie należy modyfikować
        /// jej zawartości w edytorze kodu.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.positionInput = new System.Windows.Forms.ComboBox();
            this.surnameInput = new System.Windows.Forms.TextBox();
            this.nameInput = new System.Windows.Forms.TextBox();
            this.postitionLabel = new System.Windows.Forms.Label();
            this.surnameLabel = new System.Windows.Forms.Label();
            this.nameLabel = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.specialCharsCheckbox = new System.Windows.Forms.CheckBox();
            this.digitCheckbox = new System.Windows.Forms.CheckBox();
            this.smallAndBigCharsCheckbox = new System.Windows.Forms.CheckBox();
            this.charsCountInput = new System.Windows.Forms.TextBox();
            this.charsCountLabel = new System.Windows.Forms.Label();
            this.generatePasswordButton = new System.Windows.Forms.Button();
            this.confirmButton = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.positionInput);
            this.groupBox1.Controls.Add(this.surnameInput);
            this.groupBox1.Controls.Add(this.nameInput);
            this.groupBox1.Controls.Add(this.postitionLabel);
            this.groupBox1.Controls.Add(this.surnameLabel);
            this.groupBox1.Controls.Add(this.nameLabel);
            this.groupBox1.Location = new System.Drawing.Point(35, 57);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(561, 463);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Dane pracownika:";
            // 
            // positionInput
            // 
            this.positionInput.FormattingEnabled = true;
            this.positionInput.Items.AddRange(new object[] {
            "Kierownik",
            "Starszy programista",
            "Młodszy programista",
            "Tester"});
            this.positionInput.Location = new System.Drawing.Point(100, 225);
            this.positionInput.Name = "positionInput";
            this.positionInput.Size = new System.Drawing.Size(414, 21);
            this.positionInput.TabIndex = 5;
            // 
            // surnameInput
            // 
            this.surnameInput.Location = new System.Drawing.Point(100, 140);
            this.surnameInput.Name = "surnameInput";
            this.surnameInput.Size = new System.Drawing.Size(414, 20);
            this.surnameInput.TabIndex = 4;
            // 
            // nameInput
            // 
            this.nameInput.Location = new System.Drawing.Point(100, 62);
            this.nameInput.Name = "nameInput";
            this.nameInput.Size = new System.Drawing.Size(414, 20);
            this.nameInput.TabIndex = 3;
            // 
            // postitionLabel
            // 
            this.postitionLabel.AutoSize = true;
            this.postitionLabel.Location = new System.Drawing.Point(32, 225);
            this.postitionLabel.Name = "postitionLabel";
            this.postitionLabel.Size = new System.Drawing.Size(65, 13);
            this.postitionLabel.TabIndex = 2;
            this.postitionLabel.Text = "Stanowisko:";
            // 
            // surnameLabel
            // 
            this.surnameLabel.AutoSize = true;
            this.surnameLabel.Location = new System.Drawing.Point(32, 143);
            this.surnameLabel.Name = "surnameLabel";
            this.surnameLabel.Size = new System.Drawing.Size(56, 13);
            this.surnameLabel.TabIndex = 1;
            this.surnameLabel.Text = "Nazwisko:";
            // 
            // nameLabel
            // 
            this.nameLabel.AutoSize = true;
            this.nameLabel.Location = new System.Drawing.Point(32, 65);
            this.nameLabel.Name = "nameLabel";
            this.nameLabel.Size = new System.Drawing.Size(29, 13);
            this.nameLabel.TabIndex = 0;
            this.nameLabel.Text = "Imię:";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.specialCharsCheckbox);
            this.groupBox2.Controls.Add(this.digitCheckbox);
            this.groupBox2.Controls.Add(this.smallAndBigCharsCheckbox);
            this.groupBox2.Controls.Add(this.charsCountInput);
            this.groupBox2.Controls.Add(this.charsCountLabel);
            this.groupBox2.Controls.Add(this.generatePasswordButton);
            this.groupBox2.Location = new System.Drawing.Point(641, 57);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(561, 463);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Generowanie hasła:";
            // 
            // specialCharsCheckbox
            // 
            this.specialCharsCheckbox.AutoSize = true;
            this.specialCharsCheckbox.Location = new System.Drawing.Point(46, 266);
            this.specialCharsCheckbox.Name = "specialCharsCheckbox";
            this.specialCharsCheckbox.Size = new System.Drawing.Size(101, 17);
            this.specialCharsCheckbox.TabIndex = 12;
            this.specialCharsCheckbox.Text = "Znaki specjalne";
            this.specialCharsCheckbox.UseVisualStyleBackColor = true;
            // 
            // digitCheckbox
            // 
            this.digitCheckbox.AutoSize = true;
            this.digitCheckbox.Location = new System.Drawing.Point(46, 194);
            this.digitCheckbox.Name = "digitCheckbox";
            this.digitCheckbox.Size = new System.Drawing.Size(49, 17);
            this.digitCheckbox.TabIndex = 11;
            this.digitCheckbox.Text = "Cyfry";
            this.digitCheckbox.UseVisualStyleBackColor = true;
            // 
            // smallAndBigCharsCheckbox
            // 
            this.smallAndBigCharsCheckbox.AutoSize = true;
            this.smallAndBigCharsCheckbox.Checked = true;
            this.smallAndBigCharsCheckbox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.smallAndBigCharsCheckbox.Location = new System.Drawing.Point(46, 130);
            this.smallAndBigCharsCheckbox.Name = "smallAndBigCharsCheckbox";
            this.smallAndBigCharsCheckbox.Size = new System.Drawing.Size(115, 17);
            this.smallAndBigCharsCheckbox.TabIndex = 10;
            this.smallAndBigCharsCheckbox.Text = "Małe i wielkie litery";
            this.smallAndBigCharsCheckbox.UseVisualStyleBackColor = true;
            // 
            // charsCountInput
            // 
            this.charsCountInput.Location = new System.Drawing.Point(136, 57);
            this.charsCountInput.Name = "charsCountInput";
            this.charsCountInput.Size = new System.Drawing.Size(385, 20);
            this.charsCountInput.TabIndex = 9;
            // 
            // charsCountLabel
            // 
            this.charsCountLabel.AutoSize = true;
            this.charsCountLabel.Location = new System.Drawing.Point(43, 62);
            this.charsCountLabel.Name = "charsCountLabel";
            this.charsCountLabel.Size = new System.Drawing.Size(64, 13);
            this.charsCountLabel.TabIndex = 8;
            this.charsCountLabel.Text = "Ile znaków?";
            // 
            // generatePasswordButton
            // 
            this.generatePasswordButton.Location = new System.Drawing.Point(198, 395);
            this.generatePasswordButton.Name = "generatePasswordButton";
            this.generatePasswordButton.Size = new System.Drawing.Size(166, 34);
            this.generatePasswordButton.TabIndex = 7;
            this.generatePasswordButton.Text = "Generuj hasło";
            this.generatePasswordButton.UseVisualStyleBackColor = true;
            this.generatePasswordButton.Click += new System.EventHandler(this.generatePasswordButton_Click);
            // 
            // confirmButton
            // 
            this.confirmButton.Location = new System.Drawing.Point(431, 585);
            this.confirmButton.Name = "confirmButton";
            this.confirmButton.Size = new System.Drawing.Size(401, 42);
            this.confirmButton.TabIndex = 6;
            this.confirmButton.Text = "Zatwierdź";
            this.confirmButton.UseVisualStyleBackColor = true;
            this.confirmButton.Click += new System.EventHandler(this.confirmButton_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightSteelBlue;
            this.ClientSize = new System.Drawing.Size(1241, 673);
            this.Controls.Add(this.confirmButton);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.Text = "Dodaj pracownika - Daniel Polus";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label surnameLabel;
        private System.Windows.Forms.Label nameLabel;
        private System.Windows.Forms.Label postitionLabel;
        private System.Windows.Forms.TextBox surnameInput;
        private System.Windows.Forms.TextBox nameInput;
        private System.Windows.Forms.ComboBox positionInput;
        private System.Windows.Forms.Button confirmButton;
        private System.Windows.Forms.Label charsCountLabel;
        private System.Windows.Forms.Button generatePasswordButton;
        private System.Windows.Forms.CheckBox specialCharsCheckbox;
        private System.Windows.Forms.CheckBox digitCheckbox;
        private System.Windows.Forms.CheckBox smallAndBigCharsCheckbox;
        private System.Windows.Forms.TextBox charsCountInput;
    }
}

