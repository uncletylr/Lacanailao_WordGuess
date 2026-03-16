namespace WordGuessApplication
{
    partial class frmGuessWord
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmGuessWord));
            button1 = new Button();
            lblScore = new Label();
            lblWord = new Label();
            txtGuess = new TextBox();
            ListWrongGuess = new ListView();
            lblAttempts = new Label();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(192, 64, 0);
            button1.Location = new Point(270, 408);
            button1.Margin = new Padding(3, 4, 3, 4);
            button1.Name = "button1";
            button1.Size = new Size(210, 64);
            button1.TabIndex = 0;
            button1.Text = "ENTER";
            button1.UseVisualStyleBackColor = false;
            button1.Click += btnGuess_Click;
            // 
            // lblScore
            // 
            lblScore.AutoSize = true;
            lblScore.Location = new Point(360, 106);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(0, 20);
            lblScore.TabIndex = 1;
            // 
            // lblWord
            // 
            lblWord.AutoSize = true;
            lblWord.BackColor = Color.Transparent;
            lblWord.Font = new Font("Microsoft Sans Serif", 48F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblWord.ForeColor = Color.FromArgb(192, 64, 0);
            lblWord.Location = new Point(244, 169);
            lblWord.Name = "lblWord";
            lblWord.Size = new Size(269, 91);
            lblWord.TabIndex = 2;
            lblWord.Text = "Guess";
            // 
            // txtGuess
            // 
            txtGuess.Location = new Point(270, 346);
            txtGuess.Margin = new Padding(3, 4, 3, 4);
            txtGuess.Name = "txtGuess";
            txtGuess.Size = new Size(210, 27);
            txtGuess.TabIndex = 3;
            // 
            // ListWrongGuess
            // 
            ListWrongGuess.Location = new Point(569, 88);
            ListWrongGuess.Margin = new Padding(3, 4, 3, 4);
            ListWrongGuess.Name = "ListWrongGuess";
            ListWrongGuess.Size = new Size(219, 333);
            ListWrongGuess.TabIndex = 4;
            ListWrongGuess.UseCompatibleStateImageBehavior = false;
            // 
            // lblAttempts
            // 
            lblAttempts.AutoSize = true;
            lblAttempts.Location = new Point(657, 41);
            lblAttempts.Name = "lblAttempts";
            lblAttempts.Size = new Size(0, 20);
            lblAttempts.TabIndex = 5;
            // 
            // frmGuessWord
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 562);
            Controls.Add(lblAttempts);
            Controls.Add(ListWrongGuess);
            Controls.Add(txtGuess);
            Controls.Add(lblWord);
            Controls.Add(lblScore);
            Controls.Add(button1);
            DoubleBuffered = true;
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmGuessWord";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label lblWord;
        private System.Windows.Forms.TextBox txtGuess;
        private System.Windows.Forms.ListView ListWrongGuess;
        private System.Windows.Forms.Label lblAttempts;
    }
}
