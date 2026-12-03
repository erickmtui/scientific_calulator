namespace WinFormsApp1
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
            btnDel = new Button();
            txtResult = new TextBox();
            btnCE = new Button();
            btn7 = new Button();
            btnAdd = new Button();
            btnC = new Button();
            btn5 = new Button();
            btnMinus = new Button();
            btn6 = new Button();
            btn4 = new Button();
            btn1 = new Button();
            btn2 = new Button();
            btn3 = new Button();
            btnMultipy = new Button();
            btn0 = new Button();
            btnDot = new Button();
            btnEquals = new Button();
            btnDiv = new Button();
            btn8 = new Button();
            btn9 = new Button();
            btnPie = new Button();
            SuspendLayout();
            // 
            // btnDel
            // 
            btnDel.BackColor = SystemColors.ButtonHighlight;
            btnDel.Font = new Font("Wingdings", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 2);
            btnDel.ForeColor = SystemColors.MenuHighlight;
            btnDel.Location = new Point(25, 67);
            btnDel.Name = "btnDel";
            btnDel.Size = new Size(79, 56);
            btnDel.TabIndex = 10;
            btnDel.Text = "";
            btnDel.UseVisualStyleBackColor = false;
            btnDel.Click += btnDel_Click;
            // 
            // txtResult
            // 
            txtResult.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtResult.Location = new Point(25, 22);
            txtResult.Multiline = true;
            txtResult.Name = "txtResult";
            txtResult.Size = new Size(652, 39);
            txtResult.TabIndex = 18;
            txtResult.Text = "0";
            txtResult.TextAlign = HorizontalAlignment.Right;
            // 
            // btnCE
            // 
            btnCE.BackColor = SystemColors.ButtonHighlight;
            btnCE.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            btnCE.ForeColor = SystemColors.MenuHighlight;
            btnCE.Location = new Point(111, 67);
            btnCE.Name = "btnCE";
            btnCE.Size = new Size(79, 56);
            btnCE.TabIndex = 23;
            btnCE.Text = "CE";
            btnCE.UseVisualStyleBackColor = false;
            btnCE.Click += btnCE_Click;
            // 
            // btn7
            // 
            btn7.BackColor = SystemColors.ButtonHighlight;
            btn7.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            btn7.ForeColor = SystemColors.MenuHighlight;
            btn7.Location = new Point(25, 129);
            btn7.Name = "btn7";
            btn7.Size = new Size(79, 56);
            btn7.TabIndex = 22;
            btn7.Text = "7";
            btn7.UseVisualStyleBackColor = false;
            btn7.Click += EnterNumbers;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = SystemColors.ButtonHighlight;
            btnAdd.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            btnAdd.ForeColor = SystemColors.MenuHighlight;
            btnAdd.Location = new Point(280, 67);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(79, 56);
            btnAdd.TabIndex = 25;
            btnAdd.Text = "+";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += numOperators;
            // 
            // btnC
            // 
            btnC.BackColor = SystemColors.ButtonHighlight;
            btnC.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            btnC.ForeColor = SystemColors.MenuHighlight;
            btnC.Location = new Point(196, 67);
            btnC.Name = "btnC";
            btnC.Size = new Size(79, 56);
            btnC.TabIndex = 24;
            btnC.Text = "C";
            btnC.UseVisualStyleBackColor = false;
            btnC.Click += btnC_Click;
            // 
            // btn5
            // 
            btn5.BackColor = SystemColors.ButtonHighlight;
            btn5.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            btn5.ForeColor = SystemColors.MenuHighlight;
            btn5.Location = new Point(110, 191);
            btn5.Name = "btn5";
            btn5.Size = new Size(79, 56);
            btn5.TabIndex = 27;
            btn5.Text = "5";
            btn5.UseVisualStyleBackColor = false;
            btn5.Click += EnterNumbers;
            // 
            // btnMinus
            // 
            btnMinus.BackColor = SystemColors.ButtonHighlight;
            btnMinus.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            btnMinus.ForeColor = SystemColors.MenuHighlight;
            btnMinus.Location = new Point(280, 129);
            btnMinus.Name = "btnMinus";
            btnMinus.Size = new Size(79, 56);
            btnMinus.TabIndex = 29;
            btnMinus.Text = "-";
            btnMinus.UseVisualStyleBackColor = false;
            btnMinus.Click += numOperators;
            // 
            // btn6
            // 
            btn6.BackColor = SystemColors.ButtonHighlight;
            btn6.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            btn6.ForeColor = SystemColors.MenuHighlight;
            btn6.Location = new Point(195, 191);
            btn6.Name = "btn6";
            btn6.Size = new Size(79, 56);
            btn6.TabIndex = 28;
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = false;
            btn6.Click += EnterNumbers;
            // 
            // btn4
            // 
            btn4.BackColor = SystemColors.ButtonHighlight;
            btn4.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            btn4.ForeColor = SystemColors.MenuHighlight;
            btn4.Location = new Point(25, 191);
            btn4.Name = "btn4";
            btn4.Size = new Size(79, 56);
            btn4.TabIndex = 26;
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = false;
            btn4.Click += EnterNumbers;
            // 
            // btn1
            // 
            btn1.BackColor = SystemColors.ButtonHighlight;
            btn1.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            btn1.ForeColor = SystemColors.MenuHighlight;
            btn1.Location = new Point(25, 253);
            btn1.Name = "btn1";
            btn1.Size = new Size(79, 56);
            btn1.TabIndex = 26;
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = false;
            btn1.Click += EnterNumbers;
            // 
            // btn2
            // 
            btn2.BackColor = SystemColors.ButtonHighlight;
            btn2.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            btn2.ForeColor = SystemColors.MenuHighlight;
            btn2.Location = new Point(110, 253);
            btn2.Name = "btn2";
            btn2.RightToLeft = RightToLeft.Yes;
            btn2.Size = new Size(79, 56);
            btn2.TabIndex = 27;
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = false;
            btn2.Click += EnterNumbers;
            // 
            // btn3
            // 
            btn3.BackColor = SystemColors.ButtonHighlight;
            btn3.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            btn3.ForeColor = SystemColors.MenuHighlight;
            btn3.Location = new Point(195, 253);
            btn3.Name = "btn3";
            btn3.Size = new Size(79, 56);
            btn3.TabIndex = 28;
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = false;
            btn3.Click += EnterNumbers;
            // 
            // btnMultipy
            // 
            btnMultipy.BackColor = SystemColors.ButtonHighlight;
            btnMultipy.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            btnMultipy.ForeColor = SystemColors.MenuHighlight;
            btnMultipy.Location = new Point(280, 191);
            btnMultipy.Name = "btnMultipy";
            btnMultipy.Size = new Size(79, 56);
            btnMultipy.TabIndex = 29;
            btnMultipy.Text = "*";
            btnMultipy.UseVisualStyleBackColor = false;
            btnMultipy.Click += numOperators;
            // 
            // btn0
            // 
            btn0.BackColor = SystemColors.ButtonHighlight;
            btn0.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            btn0.ForeColor = SystemColors.MenuHighlight;
            btn0.Location = new Point(26, 315);
            btn0.Name = "btn0";
            btn0.Size = new Size(79, 56);
            btn0.TabIndex = 26;
            btn0.Text = "0";
            btn0.UseVisualStyleBackColor = false;
            btn0.Click += EnterNumbers;
            // 
            // btnDot
            // 
            btnDot.BackColor = SystemColors.ButtonHighlight;
            btnDot.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDot.ForeColor = SystemColors.MenuHighlight;
            btnDot.Location = new Point(111, 315);
            btnDot.Name = "btnDot";
            btnDot.Size = new Size(79, 56);
            btnDot.TabIndex = 27;
            btnDot.Text = "·";
            btnDot.UseVisualStyleBackColor = false;
            btnDot.Click += EnterNumbers;
            // 
            // btnEquals
            // 
            btnEquals.BackColor = SystemColors.ButtonHighlight;
            btnEquals.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            btnEquals.ForeColor = SystemColors.MenuHighlight;
            btnEquals.Location = new Point(280, 315);
            btnEquals.Name = "btnEquals";
            btnEquals.Size = new Size(79, 56);
            btnEquals.TabIndex = 28;
            btnEquals.Text = "=";
            btnEquals.UseVisualStyleBackColor = false;
            btnEquals.Click += btnEquals_Click;
            // 
            // btnDiv
            // 
            btnDiv.BackColor = SystemColors.ButtonHighlight;
            btnDiv.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            btnDiv.ForeColor = SystemColors.MenuHighlight;
            btnDiv.Location = new Point(280, 253);
            btnDiv.Name = "btnDiv";
            btnDiv.Size = new Size(79, 56);
            btnDiv.TabIndex = 29;
            btnDiv.Text = "/";
            btnDiv.UseVisualStyleBackColor = false;
            btnDiv.Click += numOperators;
            // 
            // btn8
            // 
            btn8.BackColor = SystemColors.ButtonHighlight;
            btn8.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            btn8.ForeColor = SystemColors.MenuHighlight;
            btn8.Location = new Point(111, 129);
            btn8.Name = "btn8";
            btn8.Size = new Size(79, 56);
            btn8.TabIndex = 23;
            btn8.Text = "8";
            btn8.UseVisualStyleBackColor = false;
            btn8.Click += EnterNumbers;
            // 
            // btn9
            // 
            btn9.BackColor = SystemColors.ButtonHighlight;
            btn9.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            btn9.ForeColor = SystemColors.MenuHighlight;
            btn9.Location = new Point(196, 129);
            btn9.Name = "btn9";
            btn9.Size = new Size(79, 56);
            btn9.TabIndex = 24;
            btn9.Text = "9";
            btn9.UseVisualStyleBackColor = false;
            btn9.Click += EnterNumbers;
            // 
            // btnPie
            // 
            btnPie.BackColor = SystemColors.ButtonHighlight;
            btnPie.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnPie.ForeColor = SystemColors.MenuHighlight;
            btnPie.Location = new Point(196, 315);
            btnPie.Name = "btnPie";
            btnPie.Size = new Size(79, 56);
            btnPie.TabIndex = 30;
            btnPie.Text = "π";
            btnPie.UseVisualStyleBackColor = false;
            btnPie.Click += btnPie_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(689, 490);
            Controls.Add(btnPie);
            Controls.Add(btnDiv);
            Controls.Add(btnMultipy);
            Controls.Add(btnMinus);
            Controls.Add(btnEquals);
            Controls.Add(btn3);
            Controls.Add(btnDot);
            Controls.Add(btn6);
            Controls.Add(btn0);
            Controls.Add(btn2);
            Controls.Add(btn1);
            Controls.Add(btn5);
            Controls.Add(btn4);
            Controls.Add(btnAdd);
            Controls.Add(btn9);
            Controls.Add(btnC);
            Controls.Add(btn8);
            Controls.Add(btnCE);
            Controls.Add(btn7);
            Controls.Add(txtResult);
            Controls.Add(btnDel);
            Name = "Form1";
            Text = "Scientific Calculator";
            Load += Form1_Load;
            Click += EnterNumbers;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnDel;
        private TextBox txtResult;
        private Button btn8;
        private Button btn9;
        private Button btn7;
        private Button btnAdd;
        private Button btnC;
        private Button btn5;
        private Button btnMinus;
        private Button btnDot;
        private Button btnDiv;
        private Button btn6;
        private Button btn4;
        private Button btn1;
        private Button btn2;
        private Button btn3;
        private Button btnMultipy;
        private Button btn0;
        private Button btnEquals;
        private Button btnCE;
        private Button btnPie;
    }
}
