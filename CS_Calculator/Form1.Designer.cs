namespace CS_Calculator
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
            firstValue = new TextBox();
            btnAdd = new Button();
            label2 = new Label();
            secondValue = new TextBox();
            label3 = new Label();
            txtresult = new TextBox();
            btnSubstract = new Button();
            btnMultiply = new Button();
            btnDivide = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(84, 63);
            label1.Name = "label1";
            label1.Size = new Size(76, 20);
            label1.TabIndex = 0;
            label1.Text = "First Value";
            label1.Click += label1_Click;
            // 
            // firstValue
            // 
            firstValue.Location = new Point(224, 56);
            firstValue.Name = "firstValue";
            firstValue.Size = new Size(267, 27);
            firstValue.TabIndex = 1;
            firstValue.Text = "0.00";
            firstValue.KeyPress += firstValue_KeyPress;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(84, 223);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(84, 104);
            label2.Name = "label2";
            label2.Size = new Size(98, 20);
            label2.TabIndex = 3;
            label2.Text = "Second Value";
            // 
            // secondValue
            // 
            secondValue.Location = new Point(224, 97);
            secondValue.Name = "secondValue";
            secondValue.Size = new Size(267, 27);
            secondValue.TabIndex = 4;
            secondValue.Text = "0.00";
            secondValue.TextChanged += secondValue_TextChanged;
            secondValue.KeyPress += secondValue_KeyPress;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(84, 153);
            label3.Name = "label3";
            label3.Size = new Size(55, 20);
            label3.TabIndex = 5;
            label3.Text = "Results";
            // 
            // txtresult
            // 
            txtresult.Location = new Point(224, 142);
            txtresult.Name = "txtresult";
            txtresult.Size = new Size(267, 27);
            txtresult.TabIndex = 6;
            // 
            // btnSubstract
            // 
            btnSubstract.Location = new Point(214, 223);
            btnSubstract.Name = "btnSubstract";
            btnSubstract.Size = new Size(94, 29);
            btnSubstract.TabIndex = 7;
            btnSubstract.Text = "Substract";
            btnSubstract.UseVisualStyleBackColor = true;
            btnSubstract.Click += btnSubstract_Click;
            // 
            // btnMultiply
            // 
            btnMultiply.Location = new Point(323, 223);
            btnMultiply.Name = "btnMultiply";
            btnMultiply.Size = new Size(94, 29);
            btnMultiply.TabIndex = 8;
            btnMultiply.Text = "Multiply";
            btnMultiply.UseVisualStyleBackColor = true;
            btnMultiply.Click += btnMultiply_Click;
            // 
            // btnDivide
            // 
            btnDivide.Location = new Point(437, 223);
            btnDivide.Name = "btnDivide";
            btnDivide.Size = new Size(94, 29);
            btnDivide.TabIndex = 9;
            btnDivide.Text = "Divide";
            btnDivide.UseVisualStyleBackColor = true;
            btnDivide.Click += btnDivide_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnDivide);
            Controls.Add(btnMultiply);
            Controls.Add(btnSubstract);
            Controls.Add(txtresult);
            Controls.Add(label3);
            Controls.Add(secondValue);
            Controls.Add(label2);
            Controls.Add(btnAdd);
            Controls.Add(firstValue);
            Controls.Add(label1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Simple Calculator";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox firstValue;
        private Button btnAdd;
        private Label label2;
        private TextBox secondValue;
        private Label label3;
        private TextBox txtresult;
        private Button btnSubstract;
        private Button btnMultiply;
        private Button btnDivide;
    }
}
