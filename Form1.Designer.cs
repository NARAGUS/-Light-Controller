namespace Flexible_Light_Controller
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.Refresh_Ports_Button = new System.Windows.Forms.Button();
            this.CBPortName = new System.Windows.Forms.ComboBox();
            this.Current_TextBox = new System.Windows.Forms.TextBox();
            this.Voltage_TextBox = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.Connect_Button = new System.Windows.Forms.Button();
            this.Retrieve_Button = new System.Windows.Forms.Button();
            this.SAVE = new System.Windows.Forms.Button();
            this.DutyCycle_Numeric = new System.Windows.Forms.NumericUpDown();
            this.DutyCycle_Trackbar = new System.Windows.Forms.TrackBar();
            this.ACTLOGS_TextBox = new System.Windows.Forms.RichTextBox();
            this.serialPort1 = new System.IO.Ports.SerialPort(this.components);
            this.rad_flexiC1 = new System.Windows.Forms.RadioButton();
            this.rad_flexiC2 = new System.Windows.Forms.RadioButton();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.DutyCycle_Numeric)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DutyCycle_Trackbar)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // Refresh_Ports_Button
            // 
            this.Refresh_Ports_Button.BackColor = System.Drawing.Color.DodgerBlue;
            this.Refresh_Ports_Button.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.Refresh_Ports_Button.Location = new System.Drawing.Point(334, 18);
            this.Refresh_Ports_Button.Name = "Refresh_Ports_Button";
            this.Refresh_Ports_Button.Size = new System.Drawing.Size(84, 37);
            this.Refresh_Ports_Button.TabIndex = 5;
            this.Refresh_Ports_Button.Text = "Refresh";
            this.Refresh_Ports_Button.UseVisualStyleBackColor = false;
            this.Refresh_Ports_Button.Click += new System.EventHandler(this.Refresh_Ports_Button_Click);
            // 
            // CBPortName
            // 
            this.CBPortName.FormattingEnabled = true;
            this.CBPortName.Location = new System.Drawing.Point(7, 27);
            this.CBPortName.Name = "CBPortName";
            this.CBPortName.Size = new System.Drawing.Size(58, 21);
            this.CBPortName.TabIndex = 4;
            this.CBPortName.SelectionChangeCommitted += new System.EventHandler(this.ComPortSettings_Filled);
            // 
            // Current_TextBox
            // 
            this.Current_TextBox.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.Current_TextBox.ForeColor = System.Drawing.SystemColors.MenuText;
            this.Current_TextBox.Location = new System.Drawing.Point(129, 27);
            this.Current_TextBox.Name = "Current_TextBox";
            this.Current_TextBox.ReadOnly = true;
            this.Current_TextBox.Size = new System.Drawing.Size(74, 20);
            this.Current_TextBox.TabIndex = 4;
            this.Current_TextBox.Text = "10";
            this.Current_TextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // Voltage_TextBox
            // 
            this.Voltage_TextBox.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.Voltage_TextBox.ForeColor = System.Drawing.SystemColors.MenuText;
            this.Voltage_TextBox.Location = new System.Drawing.Point(20, 27);
            this.Voltage_TextBox.Name = "Voltage_TextBox";
            this.Voltage_TextBox.ReadOnly = true;
            this.Voltage_TextBox.Size = new System.Drawing.Size(74, 20);
            this.Voltage_TextBox.TabIndex = 3;
            this.Voltage_TextBox.Text = "10";
            this.Voltage_TextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Bahnschrift SemiCondensed", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(141, 6);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(53, 18);
            this.label3.TabIndex = 2;
            this.label3.Text = "Current";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Bahnschrift SemiCondensed", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(44, 6);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(50, 18);
            this.label2.TabIndex = 1;
            this.label2.Text = "Voltage";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // Connect_Button
            // 
            this.Connect_Button.BackColor = System.Drawing.Color.Gray;
            this.Connect_Button.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.Connect_Button.Location = new System.Drawing.Point(71, 25);
            this.Connect_Button.Name = "Connect_Button";
            this.Connect_Button.Size = new System.Drawing.Size(58, 23);
            this.Connect_Button.TabIndex = 8;
            this.Connect_Button.Text = "Connect";
            this.Connect_Button.UseVisualStyleBackColor = false;
            this.Connect_Button.Click += new System.EventHandler(this.Connect_Button_Click);
            // 
            // Retrieve_Button
            // 
            this.Retrieve_Button.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.Retrieve_Button.ForeColor = System.Drawing.SystemColors.Window;
            this.Retrieve_Button.Location = new System.Drawing.Point(334, 72);
            this.Retrieve_Button.Name = "Retrieve_Button";
            this.Retrieve_Button.Size = new System.Drawing.Size(84, 37);
            this.Retrieve_Button.TabIndex = 8;
            this.Retrieve_Button.Text = "Retrieve";
            this.Retrieve_Button.UseVisualStyleBackColor = false;
            this.Retrieve_Button.Click += new System.EventHandler(this.Retrieve_Button_Click);
            // 
            // SAVE
            // 
            this.SAVE.BackColor = System.Drawing.Color.SpringGreen;
            this.SAVE.ForeColor = System.Drawing.SystemColors.Window;
            this.SAVE.Location = new System.Drawing.Point(334, 129);
            this.SAVE.Name = "SAVE";
            this.SAVE.Size = new System.Drawing.Size(84, 35);
            this.SAVE.TabIndex = 6;
            this.SAVE.Text = "Save";
            this.SAVE.UseVisualStyleBackColor = false;
            this.SAVE.Click += new System.EventHandler(this.SAVE_Click);
            // 
            // DutyCycle_Numeric
            // 
            this.DutyCycle_Numeric.Location = new System.Drawing.Point(9, 23);
            this.DutyCycle_Numeric.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.DutyCycle_Numeric.Name = "DutyCycle_Numeric";
            this.DutyCycle_Numeric.Size = new System.Drawing.Size(49, 20);
            this.DutyCycle_Numeric.TabIndex = 1;
            this.DutyCycle_Numeric.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.DutyCycle_Numeric.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.DutyCycle_Numeric.ValueChanged += new System.EventHandler(this.DutyCycle_Numeric_ValueChanged);
            // 
            // DutyCycle_Trackbar
            // 
            this.DutyCycle_Trackbar.AutoSize = false;
            this.DutyCycle_Trackbar.BackColor = System.Drawing.Color.White;
            this.DutyCycle_Trackbar.Location = new System.Drawing.Point(64, 13);
            this.DutyCycle_Trackbar.Maximum = 100;
            this.DutyCycle_Trackbar.Minimum = 1;
            this.DutyCycle_Trackbar.Name = "DutyCycle_Trackbar";
            this.DutyCycle_Trackbar.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.DutyCycle_Trackbar.Size = new System.Drawing.Size(230, 30);
            this.DutyCycle_Trackbar.TabIndex = 0;
            this.DutyCycle_Trackbar.Value = 1;
            this.DutyCycle_Trackbar.Scroll += new System.EventHandler(this.DutyCycle_Trackbar_Scroll);
            // 
            // ACTLOGS_TextBox
            // 
            this.ACTLOGS_TextBox.BackColor = System.Drawing.SystemColors.Control;
            this.ACTLOGS_TextBox.Font = new System.Drawing.Font("Bahnschrift SemiBold SemiConden", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ACTLOGS_TextBox.Location = new System.Drawing.Point(20, 72);
            this.ACTLOGS_TextBox.Name = "ACTLOGS_TextBox";
            this.ACTLOGS_TextBox.Size = new System.Drawing.Size(297, 92);
            this.ACTLOGS_TextBox.TabIndex = 1;
            this.ACTLOGS_TextBox.Text = "";
            // 
            // serialPort1
            // 
            this.serialPort1.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler(this.serialPort1_DataReceived);
            // 
            // rad_flexiC1
            // 
            this.rad_flexiC1.AutoSize = true;
            this.rad_flexiC1.BackColor = System.Drawing.Color.Transparent;
            this.rad_flexiC1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rad_flexiC1.ForeColor = System.Drawing.Color.Black;
            this.rad_flexiC1.Location = new System.Drawing.Point(16, 11);
            this.rad_flexiC1.Name = "rad_flexiC1";
            this.rad_flexiC1.Size = new System.Drawing.Size(100, 20);
            this.rad_flexiC1.TabIndex = 9;
            this.rad_flexiC1.TabStop = true;
            this.rad_flexiC1.Text = "Controller1";
            this.rad_flexiC1.UseVisualStyleBackColor = false;
            this.rad_flexiC1.CheckedChanged += new System.EventHandler(this.Radio_Controller1);
            // 
            // rad_flexiC2
            // 
            this.rad_flexiC2.AutoSize = true;
            this.rad_flexiC2.BackColor = System.Drawing.Color.Transparent;
            this.rad_flexiC2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rad_flexiC2.ForeColor = System.Drawing.Color.Black;
            this.rad_flexiC2.Location = new System.Drawing.Point(119, 11);
            this.rad_flexiC2.Name = "rad_flexiC2";
            this.rad_flexiC2.Size = new System.Drawing.Size(100, 20);
            this.rad_flexiC2.TabIndex = 10;
            this.rad_flexiC2.TabStop = true;
            this.rad_flexiC2.Text = "Controller2";
            this.rad_flexiC2.UseVisualStyleBackColor = false;
            this.rad_flexiC2.CheckedChanged += new System.EventHandler(this.Check_Controller2);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Bahnschrift SemiCondensed", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label6.Location = new System.Drawing.Point(4, 4);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(34, 18);
            this.label6.TabIndex = 9;
            this.label6.Text = "COM";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Bahnschrift SemiCondensed", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(235, 6);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(82, 18);
            this.label4.TabIndex = 11;
            this.label4.Text = "Temparature";
            // 
            // textBox1
            // 
            this.textBox1.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.textBox1.ForeColor = System.Drawing.SystemColors.MenuText;
            this.textBox1.Location = new System.Drawing.Point(238, 28);
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.Size = new System.Drawing.Size(74, 20);
            this.textBox1.TabIndex = 12;
            this.textBox1.Text = "10";
            this.textBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Bahnschrift SemiCondensed", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(8, 4);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(50, 16);
            this.label5.TabIndex = 10;
            this.label5.Text = "Intensity";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.panel1.Controls.Add(this.DutyCycle_Trackbar);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.DutyCycle_Numeric);
            this.panel1.Location = new System.Drawing.Point(8, 37);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(306, 53);
            this.panel1.TabIndex = 13;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.panel2.Controls.Add(this.ACTLOGS_TextBox);
            this.panel2.Controls.Add(this.Voltage_TextBox);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.textBox1);
            this.panel2.Controls.Add(this.SAVE);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.Retrieve_Button);
            this.panel2.Controls.Add(this.Current_TextBox);
            this.panel2.Controls.Add(this.Refresh_Ports_Button);
            this.panel2.Location = new System.Drawing.Point(8, 96);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(447, 176);
            this.panel2.TabIndex = 14;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.panel3.Controls.Add(this.CBPortName);
            this.panel3.Controls.Add(this.label6);
            this.panel3.Controls.Add(this.Connect_Button);
            this.panel3.Location = new System.Drawing.Point(320, 37);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(135, 53);
            this.panel3.TabIndex = 15;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.ClientSize = new System.Drawing.Size(465, 284);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.rad_flexiC2);
            this.Controls.Add(this.rad_flexiC1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Flexible Light Controller";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DutyCycle_Numeric)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DutyCycle_Trackbar)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button Refresh_Ports_Button;
        private System.Windows.Forms.ComboBox CBPortName;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox Current_TextBox;
        private System.Windows.Forms.TextBox Voltage_TextBox;
        private System.Windows.Forms.TrackBar DutyCycle_Trackbar;
        private System.Windows.Forms.Button Retrieve_Button;
        private System.Windows.Forms.Button SAVE;
        private System.Windows.Forms.NumericUpDown DutyCycle_Numeric;
        private System.Windows.Forms.Button Connect_Button;
        private System.IO.Ports.SerialPort serialPort1;
        private System.Windows.Forms.RichTextBox ACTLOGS_TextBox;
        private System.Windows.Forms.RadioButton rad_flexiC1;
        private System.Windows.Forms.RadioButton rad_flexiC2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
    }
}

