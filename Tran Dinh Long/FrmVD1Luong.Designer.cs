namespace Tran_Dinh_Long
{
    partial class FrmVD1Luong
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
            txthsl = new TextBox();
            txtluong = new TextBox();
            btnluong = new Button();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // txthsl
            // 
            txthsl.Location = new Point(264, 173);
            txthsl.Name = "txthsl";
            txthsl.Size = new Size(299, 27);
            txthsl.TabIndex = 0;
            txthsl.Text = "0";
            txthsl.TextAlign = HorizontalAlignment.Center;
            // 
            // txtluong
            // 
            txtluong.Enabled = false;
            txtluong.Location = new Point(264, 260);
            txtluong.Name = "txtluong";
            txtluong.Size = new Size(299, 27);
            txtluong.TabIndex = 1;
            txtluong.Text = "0";
            txtluong.TextAlign = HorizontalAlignment.Center;
            // 
            // btnluong
            // 
            btnluong.Location = new Point(114, 231);
            btnluong.Name = "btnluong";
            btnluong.Size = new Size(94, 85);
            btnluong.TabIndex = 2;
            btnluong.Text = "Lương";
            btnluong.UseVisualStyleBackColor = true;
            btnluong.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 25.8000011F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(200, 49);
            label1.Name = "label1";
            label1.Size = new Size(434, 51);
            label1.TabIndex = 3;
            label1.Text = "LƯƠNG NHÂN VIÊN";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(105, 168);
            label2.Name = "label2";
            label2.Size = new Size(123, 26);
            label2.TabIndex = 4;
            label2.Text = "Hệ số lương";
            // 
            // FrmVD1Luong
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnluong);
            Controls.Add(txtluong);
            Controls.Add(txthsl);
            Name = "FrmVD1Luong";
            Text = "FrmVD1Luong";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txthsl;
        private TextBox txtluong;
        private Button btnluong;
        private Label label1;
        private Label label2;
    }
}