namespace EcoQuestLogin
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            entrar_bt = new System.Windows.Forms.Button();
            criarlogin_bt = new System.Windows.Forms.Button();
            login_txtb = new System.Windows.Forms.MaskedTextBox();
            senha1_txtb = new System.Windows.Forms.MaskedTextBox();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            pictureBox2 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // entrar_bt
            // 
            entrar_bt.Font = new System.Drawing.Font("Times New Roman", 28.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            entrar_bt.Location = new System.Drawing.Point(1294, 614);
            entrar_bt.Name = "entrar_bt";
            entrar_bt.Size = new System.Drawing.Size(248, 76);
            entrar_bt.TabIndex = 1;
            entrar_bt.Text = "Entrar";
            entrar_bt.UseVisualStyleBackColor = true;
            entrar_bt.Click += button1_Click;
            // 
            // criarlogin_bt
            // 
            criarlogin_bt.FlatStyle = System.Windows.Forms.FlatStyle.System;
            criarlogin_bt.Font = new System.Drawing.Font("Times New Roman", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            criarlogin_bt.Location = new System.Drawing.Point(1296, 702);
            criarlogin_bt.Name = "criarlogin_bt";
            criarlogin_bt.Size = new System.Drawing.Size(248, 79);
            criarlogin_bt.TabIndex = 2;
            criarlogin_bt.Text = "Criar Login";
            criarlogin_bt.UseVisualStyleBackColor = true;
            criarlogin_bt.Click += button2_Click;
            // 
            // login_txtb
            // 
            login_txtb.Font = new System.Drawing.Font("Times New Roman", 28.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            login_txtb.Location = new System.Drawing.Point(1184, 444);
            login_txtb.Name = "login_txtb";
            login_txtb.Size = new System.Drawing.Size(459, 62);
            login_txtb.TabIndex = 3;
            login_txtb.Text = "Login:";
            login_txtb.MaskInputRejected += login_txtb_MaskInputRejected;
            login_txtb.Click += login_txtb_Click;
            // 
            // senha1_txtb
            // 
            senha1_txtb.Font = new System.Drawing.Font("Times New Roman", 28.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            senha1_txtb.Location = new System.Drawing.Point(1184, 538);
            senha1_txtb.Name = "senha1_txtb";
            senha1_txtb.Size = new System.Drawing.Size(459, 62);
            senha1_txtb.TabIndex = 4;
            senha1_txtb.Text = "Senha:";
            senha1_txtb.MaskInputRejected += senha1_txtb_MaskInputRejected;
            senha1_txtb.Click += senha1_txtb_Click;
            // 
            // backgroundWorker1
            // 
            backgroundWorker1.DoWork += backgroundWorker1_DoWork;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = System.Drawing.Color.Transparent;
            pictureBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            pictureBox2.Image = Properties.Resources._1;
            pictureBox2.Location = new System.Drawing.Point(0, 0);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new System.Drawing.Size(1902, 1033);
            pictureBox2.TabIndex = 5;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.MediumSeaGreen;
            ClientSize = new System.Drawing.Size(1902, 1033);
            Controls.Add(senha1_txtb);
            Controls.Add(login_txtb);
            Controls.Add(criarlogin_bt);
            Controls.Add(entrar_bt);
            Controls.Add(pictureBox2);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            Name = "Form1";
            StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            Text = "ECO QUEST";
            WindowState = System.Windows.Forms.FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        private System.Windows.Forms.Label lblLogin;
        private System.Windows.Forms.Label lblSenha;
        private System.Windows.Forms.TextBox txtLogin;
        private System.Windows.Forms.TextBox txtSenha;
        private System.Windows.Forms.Button btnEntrar;
        private System.Windows.Forms.Button btnCriarLogin;
        private System.Windows.Forms.Button entrar_bt;
        private System.Windows.Forms.Button criarlogin_bt;
        private System.Windows.Forms.MaskedTextBox login_txtb;
        private System.Windows.Forms.MaskedTextBox senha1_txtb;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.PictureBox pictureBox2;
    }
}
