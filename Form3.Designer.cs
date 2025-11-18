namespace EcoQuestLogin
{
    partial class Form3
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form3));
            pictureBox1 = new System.Windows.Forms.PictureBox();
            criar_bt = new System.Windows.Forms.Button();
            usuario_txtb = new System.Windows.Forms.MaskedTextBox();
            senha_txtb = new System.Windows.Forms.MaskedTextBox();
            confirmarSenha_txtb = new System.Windows.Forms.MaskedTextBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.llogin;
            pictureBox1.Location = new System.Drawing.Point(-15, -7);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new System.Drawing.Size(1181, 685);
            pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // criar_bt
            // 
            criar_bt.Location = new System.Drawing.Point(507, 566);
            criar_bt.Name = "criar_bt";
            criar_bt.Size = new System.Drawing.Size(135, 42);
            criar_bt.TabIndex = 1;
            criar_bt.Text = "Criar ";
            criar_bt.UseVisualStyleBackColor = true;
            criar_bt.Click += criar_bt_Click;
            // 
            // usuario_txtb
            // 
            usuario_txtb.Location = new System.Drawing.Point(464, 341);
            usuario_txtb.Name = "usuario_txtb";
            usuario_txtb.Size = new System.Drawing.Size(226, 27);
            usuario_txtb.TabIndex = 3;
            usuario_txtb.MaskInputRejected += usuario_txtb_MaskInputRejected;
            // 
            // senha_txtb
            // 
            senha_txtb.Location = new System.Drawing.Point(464, 439);
            senha_txtb.Name = "senha_txtb";
            senha_txtb.Size = new System.Drawing.Size(226, 27);
            senha_txtb.TabIndex = 4;
            senha_txtb.MaskInputRejected += senha_txtb_MaskInputRejected;
            // 
            // confirmarSenha_txtb
            // 
            confirmarSenha_txtb.Location = new System.Drawing.Point(464, 509);
            confirmarSenha_txtb.Name = "confirmarSenha_txtb";
            confirmarSenha_txtb.Size = new System.Drawing.Size(226, 27);
            confirmarSenha_txtb.TabIndex = 5;
            confirmarSenha_txtb.MaskInputRejected += confirmarSenha_txtb_MaskInputRejected;
            // 
            // Form3
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1169, 667);
            Controls.Add(confirmarSenha_txtb);
            Controls.Add(senha_txtb);
            Controls.Add(usuario_txtb);
            Controls.Add(criar_bt);
            Controls.Add(pictureBox1);
            Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            Name = "Form3";
            Text = "Tela de Cadastro";
            Load += Form3_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button criar_bt;
        private System.Windows.Forms.MaskedTextBox usuario_txtb;
        private System.Windows.Forms.MaskedTextBox senha_txtb;
        private System.Windows.Forms.MaskedTextBox confirmarSenha_txtb;
    }
}