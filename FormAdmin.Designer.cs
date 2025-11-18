namespace EcoQuestAdmin
{
    partial class FormAdmin
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Button btnUsuarios;
        private System.Windows.Forms.Button btnMateriais;
        private System.Windows.Forms.Button btnSair;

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
            lblTitulo = new System.Windows.Forms.Label();
            btnUsuarios = new System.Windows.Forms.Button();
            btnMateriais = new System.Windows.Forms.Button();
            btnSair = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            lblTitulo.ForeColor = System.Drawing.Color.Green;
            lblTitulo.Location = new System.Drawing.Point(50, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new System.Drawing.Size(329, 25);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Painel Administrativo - EcoQuest";
            // 
            // btnUsuarios
            // 
            btnUsuarios.Location = new System.Drawing.Point(131, 84);
            btnUsuarios.Name = "btnUsuarios";
            btnUsuarios.Size = new System.Drawing.Size(200, 40);
            btnUsuarios.TabIndex = 1;
            btnUsuarios.Text = "Gerenciar Usuários";
            btnUsuarios.UseVisualStyleBackColor = true;
            btnUsuarios.Click += btnUsuarios_Click;
            // 
            // btnMateriais
            // 
            btnMateriais.Location = new System.Drawing.Point(131, 130);
            btnMateriais.Name = "btnMateriais";
            btnMateriais.Size = new System.Drawing.Size(200, 40);
            btnMateriais.TabIndex = 2;
            btnMateriais.Text = "Gerenciar Brindes";
            btnMateriais.UseVisualStyleBackColor = true;
            btnMateriais.Click += btnMateriais_Click;
            // 
            // btnSair
            // 
            btnSair.Location = new System.Drawing.Point(131, 204);
            btnSair.Name = "btnSair";
            btnSair.Size = new System.Drawing.Size(200, 40);
            btnSair.TabIndex = 4;
            btnSair.Text = "Sair";
            btnSair.UseVisualStyleBackColor = true;
            btnSair.Click += btnSair_Click;
            // 
            // FormAdmin
            // 
            ClientSize = new System.Drawing.Size(466, 280);
            Controls.Add(lblTitulo);
            Controls.Add(btnUsuarios);
            Controls.Add(btnMateriais);
            Controls.Add(btnSair);
            Name = "FormAdmin";
            Text = "Administração - EcoQuest";
            Load += FormAdmin_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
