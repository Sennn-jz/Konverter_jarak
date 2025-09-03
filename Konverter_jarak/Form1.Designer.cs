namespace Konverter_jarak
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
            label3 = new Label();
            label4 = new Label();
            txtImperialInput = new TextBox();
            label5 = new Label();
            label7 = new Label();
            label6 = new Label();
            txtMetricOutput = new TextBox();
            label2 = new Label();
            label1 = new Label();
            txtMetricInput = new TextBox();
            txtImperialOutput = new TextBox();
            btnKonvert = new Button();
            chkMile = new CheckBox();
            chkYard = new CheckBox();
            chkInch = new CheckBox();
            chkM = new CheckBox();
            chkCm = new CheckBox();
            chkKm = new CheckBox();
            SuspendLayout();
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label3.Location = new Point(312, 56);
            label3.Name = "label3";
            label3.Size = new Size(137, 23);
            label3.TabIndex = 10;
            label3.Text = "Konverter Jarak";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(165, 145);
            label4.Name = "label4";
            label4.Size = new Size(51, 20);
            label4.TabIndex = 11;
            label4.Text = "Metric";
            label4.Click += label4_Click;
            // 
            // txtImperialInput
            // 
            txtImperialInput.Location = new Point(165, 356);
            txtImperialInput.Margin = new Padding(3, 4, 3, 4);
            txtImperialInput.Name = "txtImperialInput";
            txtImperialInput.Size = new Size(150, 27);
            txtImperialInput.TabIndex = 13;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(370, 169);
            label5.Name = "label5";
            label5.Size = new Size(19, 20);
            label5.TabIndex = 12;
            label5.Text = ">";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(165, 332);
            label7.Name = "label7";
            label7.Size = new Size(64, 20);
            label7.TabIndex = 17;
            label7.Text = "Imperial";
            label7.Click += label7_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(370, 364);
            label6.Name = "label6";
            label6.Size = new Size(19, 20);
            label6.TabIndex = 16;
            label6.Text = ">";
            // 
            // txtMetricOutput
            // 
            txtMetricOutput.Location = new Point(446, 356);
            txtMetricOutput.Margin = new Padding(3, 4, 3, 4);
            txtMetricOutput.Name = "txtMetricOutput";
            txtMetricOutput.Size = new Size(150, 27);
            txtMetricOutput.TabIndex = 18;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(446, 332);
            label2.Name = "label2";
            label2.Size = new Size(51, 20);
            label2.TabIndex = 9;
            label2.Text = "Metric";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(446, 145);
            label1.Name = "label1";
            label1.Size = new Size(64, 20);
            label1.TabIndex = 8;
            label1.Text = "Imperial";
            label1.Click += label1_Click;
            // 
            // txtMetricInput
            // 
            txtMetricInput.Location = new Point(165, 169);
            txtMetricInput.Margin = new Padding(3, 4, 3, 4);
            txtMetricInput.Name = "txtMetricInput";
            txtMetricInput.Size = new Size(150, 27);
            txtMetricInput.TabIndex = 20;
            // 
            // txtImperialOutput
            // 
            txtImperialOutput.Location = new Point(446, 169);
            txtImperialOutput.Margin = new Padding(3, 4, 3, 4);
            txtImperialOutput.Name = "txtImperialOutput";
            txtImperialOutput.Size = new Size(150, 27);
            txtImperialOutput.TabIndex = 19;
            // 
            // btnKonvert
            // 
            btnKonvert.Location = new Point(334, 517);
            btnKonvert.Margin = new Padding(3, 4, 3, 4);
            btnKonvert.Name = "btnKonvert";
            btnKonvert.Size = new Size(86, 31);
            btnKonvert.TabIndex = 7;
            btnKonvert.Text = "Konversi";
            btnKonvert.UseVisualStyleBackColor = true;
            btnKonvert.Click += btnKonvert_Click;
            // 
            // chkMile
            // 
            chkMile.AutoSize = true;
            chkMile.Location = new Point(165, 461);
            chkMile.Margin = new Padding(3, 4, 3, 4);
            chkMile.Name = "chkMile";
            chkMile.Size = new Size(60, 24);
            chkMile.TabIndex = 6;
            chkMile.Text = "Mile";
            chkMile.UseVisualStyleBackColor = true;
            // 
            // chkYard
            // 
            chkYard.AutoSize = true;
            chkYard.Location = new Point(165, 428);
            chkYard.Margin = new Padding(3, 4, 3, 4);
            chkYard.Name = "chkYard";
            chkYard.Size = new Size(60, 24);
            chkYard.TabIndex = 5;
            chkYard.Text = "Yard";
            chkYard.UseVisualStyleBackColor = true;
            // 
            // chkInch
            // 
            chkInch.AutoSize = true;
            chkInch.Location = new Point(165, 395);
            chkInch.Margin = new Padding(3, 4, 3, 4);
            chkInch.Name = "chkInch";
            chkInch.Size = new Size(58, 24);
            chkInch.TabIndex = 3;
            chkInch.Text = "Inch";
            chkInch.UseVisualStyleBackColor = true;
            // 
            // chkM
            // 
            chkM.AutoSize = true;
            chkM.Location = new Point(165, 241);
            chkM.Margin = new Padding(3, 4, 3, 4);
            chkM.Name = "chkM";
            chkM.Size = new Size(44, 24);
            chkM.TabIndex = 4;
            chkM.Text = "m";
            chkM.UseVisualStyleBackColor = true;
            // 
            // chkCm
            // 
            chkCm.AutoSize = true;
            chkCm.Location = new Point(165, 208);
            chkCm.Margin = new Padding(3, 4, 3, 4);
            chkCm.Name = "chkCm";
            chkCm.Size = new Size(53, 24);
            chkCm.TabIndex = 2;
            chkCm.Text = "Cm";
            chkCm.UseVisualStyleBackColor = true;
            // 
            // chkKm
            // 
            chkKm.AutoSize = true;
            chkKm.Location = new Point(165, 275);
            chkKm.Margin = new Padding(3, 4, 3, 4);
            chkKm.Name = "chkKm";
            chkKm.Size = new Size(53, 24);
            chkKm.TabIndex = 1;
            chkKm.Text = "Km";
            chkKm.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(795, 600);
            Controls.Add(txtImperialOutput);
            Controls.Add(txtMetricInput);
            Controls.Add(label1);
            Controls.Add(chkKm);
            Controls.Add(label2);
            Controls.Add(chkCm);
            Controls.Add(chkInch);
            Controls.Add(txtMetricOutput);
            Controls.Add(label6);
            Controls.Add(label7);
            Controls.Add(label5);
            Controls.Add(chkM);
            Controls.Add(label3);
            Controls.Add(chkYard);
            Controls.Add(btnKonvert);
            Controls.Add(txtImperialInput);
            Controls.Add(label4);
            Controls.Add(chkMile);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label3;
        private Label label4;
        private TextBox txtImperialInput;
        private Label label5;
        private Label label7;
        private Label label6;
        private TextBox txtMetricOutput;
        private Label label2;
        private Label label1;
        private TextBox txtMetricInput;
        private TextBox txtImperialOutput;
        private Button btnKonvert;
        private CheckBox chkMile;
        private CheckBox chkYard;
        private CheckBox chkInch;
        private CheckBox chkM;
        private CheckBox chkCm;
        private CheckBox chkKm;
    }
}
