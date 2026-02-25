namespace MDK0702Task1Forms
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtBase = new TextBox();
            txtSide = new TextBox();
            txtHeight = new TextBox();
            lblPerimeter = new Label();
            lblArea = new Label();
            btnCalculate = new Button();
            btnClear = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(159, 30);
            label1.TabIndex = 0;
            label1.Text = "Основание *а\":";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 58);
            label2.Name = "label2";
            label2.Size = new Size(215, 30);
            label2.TabIndex = 1;
            label2.Text = "Боковая сторона \"b\":";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 104);
            label3.Name = "label3";
            label3.Size = new Size(117, 30);
            label3.TabIndex = 2;
            label3.Text = "Высота (h):";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 208);
            label4.Name = "label4";
            label4.Size = new Size(126, 30);
            label4.TabIndex = 3;
            label4.Text = "Результаты:";
            // 
            // txtBase
            // 
            txtBase.Location = new Point(241, 4);
            txtBase.Name = "txtBase";
            txtBase.Size = new Size(175, 35);
            txtBase.TabIndex = 4;
            // 
            // txtSide
            // 
            txtSide.Location = new Point(241, 45);
            txtSide.Name = "txtSide";
            txtSide.Size = new Size(175, 35);
            txtSide.TabIndex = 5;
            // 
            // txtHeight
            // 
            txtHeight.Location = new Point(241, 99);
            txtHeight.Name = "txtHeight";
            txtHeight.Size = new Size(175, 35);
            txtHeight.TabIndex = 6;
            // 
            // lblPerimeter
            // 
            lblPerimeter.BorderStyle = BorderStyle.FixedSingle;
            lblPerimeter.Location = new Point(12, 249);
            lblPerimeter.Name = "lblPerimeter";
            lblPerimeter.Size = new Size(150, 30);
            lblPerimeter.TabIndex = 7;
            lblPerimeter.Text = "Периметр:";
            // 
            // lblArea
            // 
            lblArea.BorderStyle = BorderStyle.FixedSingle;
            lblArea.Location = new Point(255, 249);
            lblArea.Name = "lblArea";
            lblArea.Size = new Size(150, 30);
            lblArea.TabIndex = 8;
            lblArea.Text = "Площадь:";
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(12, 152);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(131, 40);
            btnCalculate.TabIndex = 9;
            btnCalculate.Text = "Вычислить";
            btnCalculate.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(285, 152);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(131, 40);
            btnClear.TabIndex = 10;
            btnClear.Text = "Очистить";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(476, 336);
            Controls.Add(btnClear);
            Controls.Add(btnCalculate);
            Controls.Add(lblArea);
            Controls.Add(lblPerimeter);
            Controls.Add(txtHeight);
            Controls.Add(txtSide);
            Controls.Add(txtBase);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Калькулятор параллелограмма";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtBase;
        private TextBox txtSide;
        private TextBox txtHeight;
        private Label lblPerimeter;
        private Label lblArea;
        private Button btnCalculate;
        private Button btnClear;
    }
}
