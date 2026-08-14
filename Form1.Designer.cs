namespace HyperAutoClicker
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.titleEntry = new System.Windows.Forms.TextBox();
            this.labelFindProcess = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.startButton = new System.Windows.Forms.Button();
            this.stopButton = new System.Windows.Forms.Button();
            this.statusLabel = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.actionTypeComboBox = new System.Windows.Forms.ComboBox();
            this.addActionButton = new System.Windows.Forms.Button();
            this.actionsPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.repeatCheckBox = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // titleEntry
            // 
            this.titleEntry.Location = new System.Drawing.Point(108, 36);
            this.titleEntry.Name = "titleEntry";
            this.titleEntry.Size = new System.Drawing.Size(239, 20);
            this.titleEntry.TabIndex = 0;
            // 
            // labelFindProcess
            // 
            this.labelFindProcess.AutoSize = true;
            this.labelFindProcess.Location = new System.Drawing.Point(6, 39);
            this.labelFindProcess.Name = "labelFindProcess";
            this.labelFindProcess.Size = new System.Drawing.Size(96, 13);
            this.labelFindProcess.TabIndex = 1;
            this.labelFindProcess.Text = "Find by part of title ";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(353, 32);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(94, 26);
            this.button1.TabIndex = 2;
            this.button1.Text = "Find";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.FindButton_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(7, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(145, 24);
            this.label1.TabIndex = 3;
            this.label1.Text = "Process related:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(7, 76);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(176, 24);
            this.label2.TabIndex = 4;
            this.label2.Text = "Autoclicker settings:";
            // 
            // startButton
            // 
            this.startButton.Font = new System.Drawing.Font("Malgun Gothic", 18.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.startButton.Location = new System.Drawing.Point(541, 311);
            this.startButton.Name = "startButton";
            this.startButton.Size = new System.Drawing.Size(116, 52);
            this.startButton.TabIndex = 10;
            this.startButton.Text = "Start";
            this.startButton.UseVisualStyleBackColor = true;
            this.startButton.Click += new System.EventHandler(this.StartButton_Click);
            // 
            // stopButton
            // 
            this.stopButton.Enabled = false;
            this.stopButton.Font = new System.Drawing.Font("Malgun Gothic", 18.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.stopButton.Location = new System.Drawing.Point(541, 369);
            this.stopButton.Name = "stopButton";
            this.stopButton.Size = new System.Drawing.Size(116, 52);
            this.stopButton.TabIndex = 11;
            this.stopButton.Text = "Stop";
            this.stopButton.UseVisualStyleBackColor = true;
            this.stopButton.Click += new System.EventHandler(this.StopButton_Click);
            // 
            // statusLabel
            // 
            this.statusLabel.AutoSize = true;
            this.statusLabel.Location = new System.Drawing.Point(395, 85);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(10, 13);
            this.statusLabel.TabIndex = 12;
            this.statusLabel.Text = "-";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label6.Location = new System.Drawing.Point(243, 78);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(131, 22);
            this.label6.TabIndex = 13;
            this.label6.Text = "Current Status:";
            // 
            // actionTypeComboBox
            // 
            this.actionTypeComboBox.FormattingEnabled = true;
            this.actionTypeComboBox.Items.AddRange(new object[] {
            "Click",
            "Swipe",
            "Hold",
            "Wait"});
            this.actionTypeComboBox.Location = new System.Drawing.Point(9, 121);
            this.actionTypeComboBox.Name = "actionTypeComboBox";
            this.actionTypeComboBox.Size = new System.Drawing.Size(338, 21);
            this.actionTypeComboBox.TabIndex = 14;
            this.actionTypeComboBox.Text = "Click";
            // 
            // addActionButton
            // 
            this.addActionButton.Location = new System.Drawing.Point(353, 119);
            this.addActionButton.Name = "addActionButton";
            this.addActionButton.Size = new System.Drawing.Size(94, 23);
            this.addActionButton.TabIndex = 15;
            this.addActionButton.Text = "Add";
            this.addActionButton.UseVisualStyleBackColor = true;
            this.addActionButton.Click += new System.EventHandler(this.AddActionButton_Click);
            // 
            // actionsPanel
            // 
            this.actionsPanel.AutoScroll = true;
            this.actionsPanel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.actionsPanel.Location = new System.Drawing.Point(9, 164);
            this.actionsPanel.Name = "actionsPanel";
            this.actionsPanel.Size = new System.Drawing.Size(526, 256);
            this.actionsPanel.TabIndex = 16;
            // 
            // repeatCheckBox
            // 
            this.repeatCheckBox.AutoSize = true;
            this.repeatCheckBox.Location = new System.Drawing.Point(541, 288);
            this.repeatCheckBox.Name = "repeatCheckBox";
            this.repeatCheckBox.Size = new System.Drawing.Size(61, 17);
            this.repeatCheckBox.TabIndex = 17;
            this.repeatCheckBox.Text = "Repeat";
            this.repeatCheckBox.UseVisualStyleBackColor = true;
            this.repeatCheckBox.CheckedChanged += new System.EventHandler(this.repeatCheckBox_CheckedChanged);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(663, 432);
            this.Controls.Add(this.repeatCheckBox);
            this.Controls.Add(this.actionsPanel);
            this.Controls.Add(this.addActionButton);
            this.Controls.Add(this.actionTypeComboBox);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.statusLabel);
            this.Controls.Add(this.stopButton);
            this.Controls.Add(this.startButton);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.labelFindProcess);
            this.Controls.Add(this.titleEntry);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "HyperAutoClicker 2.0";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox titleEntry;
        private System.Windows.Forms.Label labelFindProcess;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button startButton;
        private System.Windows.Forms.Button stopButton;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox actionTypeComboBox;
        private System.Windows.Forms.Button addActionButton;
        private System.Windows.Forms.FlowLayoutPanel actionsPanel;
        private System.Windows.Forms.CheckBox repeatCheckBox;
    }
}

