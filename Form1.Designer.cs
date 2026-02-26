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
            lstDebug = new ListBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(8, 10);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(114, 20);
            label1.TabIndex = 0;
            label1.Text = "Основание *а\":";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(8, 43);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(156, 20);
            label2.TabIndex = 1;
            label2.Text = "Боковая сторона \"b\":";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(8, 73);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(84, 20);
            label3.TabIndex = 2;
            label3.Text = "Высота (h):";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(8, 139);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(89, 20);
            label4.TabIndex = 3;
            label4.Text = "Результаты:";
            // 
            // txtBase
            // 
            txtBase.Location = new Point(337, 3);
            txtBase.Margin = new Padding(2);
            txtBase.Name = "txtBase";
            txtBase.Size = new Size(131, 27);
            txtBase.TabIndex = 4;
            // 
            // txtSide
            // 
            txtSide.Location = new Point(337, 36);
            txtSide.Margin = new Padding(2);
            txtSide.Name = "txtSide";
            txtSide.Size = new Size(131, 27);
            txtSide.TabIndex = 5;
            // 
            // txtHeight
            // 
            txtHeight.Location = new Point(337, 70);
            txtHeight.Margin = new Padding(2);
            txtHeight.Name = "txtHeight";
            txtHeight.Size = new Size(131, 27);
            txtHeight.TabIndex = 6;
            // 
            // lblPerimeter
            // 
            lblPerimeter.BorderStyle = BorderStyle.FixedSingle;
            lblPerimeter.Location = new Point(8, 166);
            lblPerimeter.Margin = new Padding(2, 0, 2, 0);
            lblPerimeter.Name = "lblPerimeter";
            lblPerimeter.Size = new Size(200, 60);
            lblPerimeter.TabIndex = 7;
            lblPerimeter.Text = "Периметр:";
            // 
            // lblArea
            // 
            lblArea.BorderStyle = BorderStyle.FixedSingle;
            lblArea.Location = new Point(276, 166);
            lblArea.Margin = new Padding(2, 0, 2, 0);
            lblArea.Name = "lblArea";
            lblArea.Size = new Size(200, 60);
            lblArea.TabIndex = 8;
            lblArea.Text = "Площадь:";
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(8, 101);
            btnCalculate.Margin = new Padding(2);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(131, 36);
            btnCalculate.TabIndex = 9;
            btnCalculate.Text = "Вычислить";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click_1;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(337, 101);
            btnClear.Margin = new Padding(2);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(131, 36);
            btnClear.TabIndex = 10;
            btnClear.Text = "Очистить";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click_1;
            // 
            // lstDebug
            // 
            lstDebug.FormattingEnabled = true;
            lstDebug.Location = new Point(20, 257);
            lstDebug.Name = "lstDebug";
            lstDebug.Size = new Size(450, 284);
            lstDebug.TabIndex = 11;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(482, 553);
            Controls.Add(lstDebug);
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
            Margin = new Padding(2);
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
        private ListBox lstDebug;
    }
}
