namespace EcoQuestLogin
{
    partial class Form35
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
            dgvBrindes = new System.Windows.Forms.DataGridView();
            label1 = new System.Windows.Forms.Label();
            button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)dgvBrindes).BeginInit();
            SuspendLayout();
            // 
            // dgvBrindes
            // 
            dgvBrindes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBrindes.Location = new System.Drawing.Point(69, 140);
            dgvBrindes.Name = "dgvBrindes";
            dgvBrindes.RowHeadersWidth = 51;
            dgvBrindes.RowTemplate.Height = 29;
            dgvBrindes.Size = new System.Drawing.Size(624, 425);
            dgvBrindes.TabIndex = 0;
            dgvBrindes.CellContentClick += dataGridView1_CellContentClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            label1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            label1.FlatStyle = System.Windows.Forms.FlatStyle.System;
            label1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            label1.Location = new System.Drawing.Point(218, 115);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(297, 22);
            label1.TabIndex = 1;
            label1.Text = "Esses são os brindes disponiveis no sistema";
            label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            label1.Click += label1_Click;
            // 
            // button1
            // 
            button1.Location = new System.Drawing.Point(742, 333);
            button1.Name = "button1";
            button1.Size = new System.Drawing.Size(139, 37);
            button1.TabIndex = 0;
            button1.Text = "Atualizar tabela";
            // 
            // Form35
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1453, 688);
            Controls.Add(button1);
            Controls.Add(label1);
            Controls.Add(dgvBrindes);
            Name = "Form35";
            Text = "Form35";
            Load += Form35_Load;
            ((System.ComponentModel.ISupportInitialize)dgvBrindes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridView dgvBrindes;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
    }
}