namespace Stadium_Proj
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
            calcButton = new Button();
            clearButton = new Button();
            exitButton = new Button();
            textBoxA = new TextBox();
            textBoxB = new TextBox();
            textBoxC = new TextBox();
            labelA = new Label();
            labelB = new Label();
            labelC = new Label();
            labelT = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // calcButton
            // 
            calcButton.Location = new Point(122, 550);
            calcButton.Name = "calcButton";
            calcButton.Size = new Size(164, 133);
            calcButton.TabIndex = 0;
            calcButton.Text = "Calculate Revenue";
            calcButton.UseVisualStyleBackColor = true;
            calcButton.Click += calcButton_Click;
            // 
            // clearButton
            // 
            clearButton.Location = new Point(345, 550);
            clearButton.Name = "clearButton";
            clearButton.Size = new Size(164, 133);
            clearButton.TabIndex = 1;
            clearButton.Text = "Clear";
            clearButton.UseVisualStyleBackColor = true;
            clearButton.Click += clearButton_Click;
            // 
            // exitButton
            // 
            exitButton.Location = new Point(574, 550);
            exitButton.Name = "exitButton";
            exitButton.Size = new Size(164, 133);
            exitButton.TabIndex = 2;
            exitButton.Text = "Exit";
            exitButton.UseVisualStyleBackColor = true;
            exitButton.Click += exitButton_Click;
            // 
            // textBoxA
            // 
            textBoxA.Location = new Point(219, 49);
            textBoxA.Name = "textBoxA";
            textBoxA.Size = new Size(140, 39);
            textBoxA.TabIndex = 3;
            // 
            // textBoxB
            // 
            textBoxB.Location = new Point(219, 142);
            textBoxB.Name = "textBoxB";
            textBoxB.Size = new Size(140, 39);
            textBoxB.TabIndex = 4;
            // 
            // textBoxC
            // 
            textBoxC.Location = new Point(219, 246);
            textBoxC.Name = "textBoxC";
            textBoxC.Size = new Size(140, 39);
            textBoxC.TabIndex = 5;
            // 
            // labelA
            // 
            labelA.BorderStyle = BorderStyle.FixedSingle;
            labelA.Location = new Point(158, 45);
            labelA.Name = "labelA";
            labelA.Size = new Size(184, 39);
            labelA.TabIndex = 6;
            // 
            // labelB
            // 
            labelB.BorderStyle = BorderStyle.FixedSingle;
            labelB.Location = new Point(158, 113);
            labelB.Name = "labelB";
            labelB.Size = new Size(184, 45);
            labelB.TabIndex = 7;
            // 
            // labelC
            // 
            labelC.BorderStyle = BorderStyle.FixedSingle;
            labelC.Location = new Point(158, 184);
            labelC.Name = "labelC";
            labelC.Size = new Size(184, 43);
            labelC.TabIndex = 8;
            // 
            // labelT
            // 
            labelT.BorderStyle = BorderStyle.FixedSingle;
            labelT.Location = new Point(158, 266);
            labelT.Name = "labelT";
            labelT.Size = new Size(184, 47);
            labelT.TabIndex = 9;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(56, 56);
            label1.Name = "label1";
            label1.Size = new Size(94, 32);
            label1.TabIndex = 10;
            label1.Text = "Class A:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(57, 149);
            label2.Name = "label2";
            label2.Size = new Size(93, 32);
            label2.TabIndex = 11;
            label2.Text = "Class B:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(57, 253);
            label3.Name = "label3";
            label3.Size = new Size(94, 32);
            label3.TabIndex = 12;
            label3.Text = "Class C:";
            // 
            // label4
            // 
            label4.BorderStyle = BorderStyle.FixedSingle;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(59, 29);
            label4.Name = "label4";
            label4.Size = new Size(386, 84);
            label4.TabIndex = 13;
            label4.Text = "Enter the number of tickets sold each class of seat.";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 52);
            label5.Name = "label5";
            label5.Size = new Size(94, 32);
            label5.TabIndex = 14;
            label5.Text = "Class A:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(6, 114);
            label6.Name = "label6";
            label6.Size = new Size(93, 32);
            label6.TabIndex = 15;
            label6.Text = "Class B:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(6, 195);
            label7.Name = "label7";
            label7.Size = new Size(94, 32);
            label7.TabIndex = 16;
            label7.Text = "Class C:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(6, 266);
            label8.Name = "label8";
            label8.Size = new Size(70, 32);
            label8.TabIndex = 17;
            label8.Text = "Total:";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(textBoxC);
            groupBox1.Controls.Add(textBoxB);
            groupBox1.Controls.Add(textBoxA);
            groupBox1.Location = new Point(28, 156);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(415, 362);
            groupBox1.TabIndex = 18;
            groupBox1.TabStop = false;
            groupBox1.Text = "Tickets Sold";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(labelT);
            groupBox2.Controls.Add(labelC);
            groupBox2.Controls.Add(labelB);
            groupBox2.Controls.Add(labelA);
            groupBox2.Location = new Point(493, 153);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(364, 361);
            groupBox2.TabIndex = 19;
            groupBox2.TabStop = false;
            groupBox2.Text = "Revenue Generated";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(882, 738);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(label4);
            Controls.Add(exitButton);
            Controls.Add(clearButton);
            Controls.Add(calcButton);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button calcButton;
        private Button clearButton;
        private Button exitButton;
        private TextBox textBoxA;
        private TextBox textBoxB;
        private TextBox textBoxC;
        private Label labelA;
        private Label labelB;
        private Label labelC;
        private Label labelT;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
    }
}
