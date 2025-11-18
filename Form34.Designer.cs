namespace EcoQuestLogin
{
    partial class Form34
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form34));
            listBoxUsuarios = new System.Windows.Forms.ListBox();
            txtPontos = new System.Windows.Forms.TextBox();
            button1 = new System.Windows.Forms.Button();
            label1 = new System.Windows.Forms.Label();
            button2 = new System.Windows.Forms.Button();
            txtSenhaNova = new System.Windows.Forms.TextBox();
            listBoxLogins = new System.Windows.Forms.ListBox();
            button3 = new System.Windows.Forms.Button();
            button4 = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // listBoxUsuarios
            // 
            listBoxUsuarios.FormattingEnabled = true;
            listBoxUsuarios.ItemHeight = 20;
            listBoxUsuarios.Location = new System.Drawing.Point(12, 348);
            listBoxUsuarios.Name = "listBoxUsuarios";
            listBoxUsuarios.Size = new System.Drawing.Size(312, 184);
            listBoxUsuarios.TabIndex = 0;
            listBoxUsuarios.SelectedIndexChanged += listBoxUsuarios_SelectedIndexChanged;
            // 
            // txtPontos
            // 
            txtPontos.Location = new System.Drawing.Point(33, 46);
            txtPontos.Name = "txtPontos";
            txtPontos.Size = new System.Drawing.Size(146, 27);
            txtPontos.TabIndex = 1;
            txtPontos.TextChanged += textBox1_TextChanged;
            // 
            // button1
            // 
            button1.Location = new System.Drawing.Point(33, 89);
            button1.Name = "button1";
            button1.Size = new System.Drawing.Size(94, 29);
            button1.TabIndex = 2;
            button1.Text = "Dar Pontos";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(12, 316);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(312, 20);
            label1.TabIndex = 3;
            label1.Text = "O ultimo usuario logado está listado a abaixo";
            label1.Click += label1_Click;
            // 
            // button2
            // 
            button2.Location = new System.Drawing.Point(384, 89);
            button2.Name = "button2";
            button2.Size = new System.Drawing.Size(106, 29);
            button2.TabIndex = 5;
            button2.Text = "Alterar Senha";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // txtSenhaNova
            // 
            txtSenhaNova.Location = new System.Drawing.Point(384, 46);
            txtSenhaNova.Name = "txtSenhaNova";
            txtSenhaNova.Size = new System.Drawing.Size(125, 27);
            txtSenhaNova.TabIndex = 6;
            // 
            // listBoxLogins
            // 
            listBoxLogins.FormattingEnabled = true;
            listBoxLogins.ItemHeight = 20;
            listBoxLogins.Location = new System.Drawing.Point(537, 348);
            listBoxLogins.Name = "listBoxLogins";
            listBoxLogins.Size = new System.Drawing.Size(313, 184);
            listBoxLogins.TabIndex = 7;
            listBoxLogins.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // button3
            // 
            button3.Location = new System.Drawing.Point(33, 236);
            button3.Name = "button3";
            button3.Size = new System.Drawing.Size(146, 29);
            button3.TabIndex = 8;
            button3.Text = "Excluir Conta";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Location = new System.Drawing.Point(537, 307);
            button4.Name = "button4";
            button4.Size = new System.Drawing.Size(137, 29);
            button4.TabIndex = 9;
            button4.Text = "Atualizar Logs";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // Form34
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1070, 560);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(listBoxLogins);
            Controls.Add(txtSenhaNova);
            Controls.Add(button2);
            Controls.Add(label1);
            Controls.Add(button1);
            Controls.Add(txtPontos);
            Controls.Add(listBoxUsuarios);
            Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            Name = "Form34";
            Text = "Gerenciamento de Usuarios";
            Load += Form34_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion


        private System.Windows.Forms.ListBox listBoxUsuarios;
        private System.Windows.Forms.TextBox txtPontos;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.TextBox txtSenhaNova;
        private System.Windows.Forms.ListBox listBoxLogins;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
    }
}