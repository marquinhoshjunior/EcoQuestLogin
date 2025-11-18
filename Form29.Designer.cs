namespace EcoQuestLogin
{
    partial class Form29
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form29));
            button1 = new System.Windows.Forms.Button();
            button2 = new System.Windows.Forms.Button();
            button3 = new System.Windows.Forms.Button();
            button4 = new System.Windows.Forms.Button();
            pictureBox2 = new System.Windows.Forms.PictureBox();
            lblSaldo = new System.Windows.Forms.Label();
            button5 = new System.Windows.Forms.Button();
            button7 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            button1.Location = new System.Drawing.Point(579, 437);
            button1.Name = "button1";
            button1.Size = new System.Drawing.Size(215, 71);
            button1.TabIndex = 0;
            button1.Text = "Onça-pintada";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            button2.Location = new System.Drawing.Point(1056, 437);
            button2.Name = "button2";
            button2.Size = new System.Drawing.Size(215, 71);
            button2.TabIndex = 1;
            button2.Text = "Rinoceronte-de-java";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            button3.Location = new System.Drawing.Point(579, 583);
            button3.Name = "button3";
            button3.Size = new System.Drawing.Size(215, 71);
            button3.TabIndex = 2;
            button3.Text = "Arara-azul";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            button4.Location = new System.Drawing.Point(1056, 583);
            button4.Name = "button4";
            button4.Size = new System.Drawing.Size(215, 71);
            button4.TabIndex = 3;
            button4.Text = "Mico-leão-dourado";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources._22;
            pictureBox2.Location = new System.Drawing.Point(-10, -38);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new System.Drawing.Size(1920, 1084);
            pictureBox2.TabIndex = 5;
            pictureBox2.TabStop = false;
            // 
            // lblSaldo
            // 
            lblSaldo.AutoSize = true;
            lblSaldo.Location = new System.Drawing.Point(1627, 866);
            lblSaldo.Name = "lblSaldo";
            lblSaldo.Size = new System.Drawing.Size(50, 20);
            lblSaldo.TabIndex = 6;
            lblSaldo.Text = "label1";
            lblSaldo.Click += lblPontos_Click;
            // 
            // button5
            // 
            button5.BackgroundImage = Properties.Resources.signout_106525;
            button5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            button5.Location = new System.Drawing.Point(29, 954);
            button5.Name = "button5";
            button5.Size = new System.Drawing.Size(60, 57);
            button5.TabIndex = 7;
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button7
            // 
            button7.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            button7.BackgroundImage = (System.Drawing.Image)resources.GetObject("button7.BackgroundImage");
            button7.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            button7.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            button7.Location = new System.Drawing.Point(1638, 848);
            button7.Name = "button7";
            button7.Size = new System.Drawing.Size(60, 57);
            button7.TabIndex = 29;
            button7.UseVisualStyleBackColor = false;
            button7.Click += button7_Click;
            // 
            // Form29
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1902, 1033);
            Controls.Add(button7);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(pictureBox2);
            Controls.Add(lblSaldo);
            Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            Name = "Form29";
            Text = "Quiz Difícil: 3/5";
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label lblSaldo;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button7;
    }
}