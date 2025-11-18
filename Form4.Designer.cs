namespace EcoQuestLogin
{
    partial class Form4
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form4));
            sair_bt = new System.Windows.Forms.Button();
            nome_txt = new System.Windows.Forms.Label();
            entrarquiz_bt = new System.Windows.Forms.Button();
            button1 = new System.Windows.Forms.Button();
            button2 = new System.Windows.Forms.Button();
            pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // sair_bt
            // 
            sair_bt.BackgroundImage = Properties.Resources.signout_106525;
            sair_bt.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            sair_bt.Location = new System.Drawing.Point(837, 431);
            sair_bt.Name = "sair_bt";
            sair_bt.Size = new System.Drawing.Size(62, 59);
            sair_bt.TabIndex = 1;
            sair_bt.UseVisualStyleBackColor = true;
            sair_bt.Click += sair_bt_Click;
            // 
            // nome_txt
            // 
            nome_txt.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            nome_txt.Location = new System.Drawing.Point(33, 34);
            nome_txt.Name = "nome_txt";
            nome_txt.Size = new System.Drawing.Size(181, 45);
            nome_txt.TabIndex = 2;
            nome_txt.Click += nome_txt_Click;
            // 
            // entrarquiz_bt
            // 
            entrarquiz_bt.BackColor = System.Drawing.Color.Transparent;
            entrarquiz_bt.BackgroundImage = Properties.Resources._11;
            entrarquiz_bt.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            entrarquiz_bt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            entrarquiz_bt.Location = new System.Drawing.Point(363, 152);
            entrarquiz_bt.Name = "entrarquiz_bt";
            entrarquiz_bt.Size = new System.Drawing.Size(212, 210);
            entrarquiz_bt.TabIndex = 3;
            entrarquiz_bt.UseVisualStyleBackColor = false;
            entrarquiz_bt.Click += entrarquiz_bt_Click;
            // 
            // button1
            // 
            button1.BackColor = System.Drawing.Color.Transparent;
            button1.BackgroundImage = Properties.Resources._31;
            button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            button1.Location = new System.Drawing.Point(647, 152);
            button1.Name = "button1";
            button1.Size = new System.Drawing.Size(212, 209);
            button1.TabIndex = 4;
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackgroundImage = Properties.Resources._21;
            button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            button2.Location = new System.Drawing.Point(73, 152);
            button2.Name = "button2";
            button2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            button2.Size = new System.Drawing.Size(213, 208);
            button2.TabIndex = 5;
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            pictureBox1.Image = (System.Drawing.Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new System.Drawing.Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new System.Drawing.Size(922, 502);
            pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // Form4
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(922, 502);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(entrarquiz_bt);
            Controls.Add(nome_txt);
            Controls.Add(sair_bt);
            Controls.Add(pictureBox1);
            Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            Name = "Form4";
            Text = "Menu";
            Load += Form4_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private System.Windows.Forms.Button sair_bt;
        private System.Windows.Forms.Label nome_txt;
        private System.Windows.Forms.Button entrarquiz_bt;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}