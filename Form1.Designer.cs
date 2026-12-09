namespace Lab7_Flyweight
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
            components = new System.ComponentModel.Container();
            cmbSpecies = new ComboBox();
            numCount = new NumericUpDown();
            btnAddBirds = new Button();
            btnClearSky = new Button();
            lblMemoryStats = new Label();
            picSky = new PictureBox();
            timer1 = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)numCount).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picSky).BeginInit();
            SuspendLayout();
            // 
            // cmbSpecies
            // 
            cmbSpecies.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSpecies.FormattingEnabled = true;
            cmbSpecies.Location = new Point(12, 12);
            cmbSpecies.Name = "cmbSpecies";
            cmbSpecies.Size = new Size(121, 23);
            cmbSpecies.TabIndex = 0;
            // 
            // numCount
            // 
            numCount.Location = new Point(151, 13);
            numCount.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            numCount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numCount.Name = "numCount";
            numCount.Size = new Size(120, 23);
            numCount.TabIndex = 1;
            numCount.Value = new decimal(new int[] { 50, 0, 0, 0 });
            // 
            // btnAddBirds
            // 
            btnAddBirds.Location = new Point(12, 42);
            btnAddBirds.Name = "btnAddBirds";
            btnAddBirds.Size = new Size(121, 23);
            btnAddBirds.TabIndex = 2;
            btnAddBirds.Text = "Додати зграю на небо";
            btnAddBirds.UseVisualStyleBackColor = true;
            // 
            // btnClearSky
            // 
            btnClearSky.Location = new Point(151, 42);
            btnClearSky.Name = "btnClearSky";
            btnClearSky.Size = new Size(120, 23);
            btnClearSky.TabIndex = 3;
            btnClearSky.Text = "Очистити небо";
            btnClearSky.UseVisualStyleBackColor = true;
            // 
            // lblMemoryStats
            // 
            lblMemoryStats.AutoSize = true;
            lblMemoryStats.Location = new Point(12, 68);
            lblMemoryStats.Name = "lblMemoryStats";
            lblMemoryStats.Size = new Size(259, 15);
            lblMemoryStats.TabIndex = 4;
            lblMemoryStats.Text = "Птахів на небі: 0 | Унікальних типів у пам'яті: 0";
            // 
            // picSky
            // 
            picSky.BackColor = Color.SkyBlue;
            picSky.Location = new Point(12, 86);
            picSky.Name = "picSky";
            picSky.Size = new Size(780, 383);
            picSky.TabIndex = 5;
            picSky.TabStop = false;
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 30;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(804, 481);
            Controls.Add(picSky);
            Controls.Add(lblMemoryStats);
            Controls.Add(btnClearSky);
            Controls.Add(btnAddBirds);
            Controls.Add(numCount);
            Controls.Add(cmbSpecies);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)numCount).EndInit();
            ((System.ComponentModel.ISupportInitialize)picSky).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbSpecies;
        private NumericUpDown numCount;
        private Button btnAddBirds;
        private Button btnClearSky;
        private Label lblMemoryStats;
        private PictureBox picSky;
        private System.Windows.Forms.Timer timer1;
    }
}
