namespace WindowsFormsApp1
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
            this.Title = new System.Windows.Forms.Label();
            this.CookieLabel = new System.Windows.Forms.Label();
            this.CookieNumber = new System.Windows.Forms.TextBox();
            this.CalculateButton = new System.Windows.Forms.Button();
            this.SugarLabel = new System.Windows.Forms.Label();
            this.SugarAmount = new System.Windows.Forms.Label();
            this.ButterLabel = new System.Windows.Forms.Label();
            this.ButterAmount = new System.Windows.Forms.Label();
            this.FlourLabel = new System.Windows.Forms.Label();
            this.FlourAmount = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // Title
            // 
            this.Title.AutoSize = true;
            this.Title.Location = new System.Drawing.Point(263, 9);
            this.Title.Name = "Title";
            this.Title.Size = new System.Drawing.Size(187, 20);
            this.Title.TabIndex = 0;
            this.Title.Text = "Cookie Recipe Calculator";
            this.Title.Click += new System.EventHandler(this.Label1_Click);
            // 
            // CookieLabel
            // 
            this.CookieLabel.AutoSize = true;
            this.CookieLabel.Enabled = false;
            this.CookieLabel.Location = new System.Drawing.Point(172, 57);
            this.CookieLabel.Name = "CookieLabel";
            this.CookieLabel.Size = new System.Drawing.Size(148, 20);
            this.CookieLabel.TabIndex = 1;
            this.CookieLabel.Text = "Number of Cookies:";
            this.CookieLabel.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.CookieLabel.Click += new System.EventHandler(this.Label2_Click);
            // 
            // CookieNumber
            // 
            this.CookieNumber.Location = new System.Drawing.Point(391, 57);
            this.CookieNumber.Name = "CookieNumber";
            this.CookieNumber.Size = new System.Drawing.Size(100, 26);
            this.CookieNumber.TabIndex = 2;
            this.CookieNumber.TextChanged += new System.EventHandler(this.CookieNumber_TextChanged);
            // 
            // CalculateButton
            // 
            this.CalculateButton.Location = new System.Drawing.Point(267, 106);
            this.CalculateButton.Name = "CalculateButton";
            this.CalculateButton.Size = new System.Drawing.Size(176, 34);
            this.CalculateButton.TabIndex = 3;
            this.CalculateButton.Text = "Calculate Ingredients";
            this.CalculateButton.UseVisualStyleBackColor = true;
            this.CalculateButton.Click += new System.EventHandler(this.CalculateButton_Click);
            // 
            // SugarLabel
            // 
            this.SugarLabel.AutoSize = true;
            this.SugarLabel.Location = new System.Drawing.Point(172, 148);
            this.SugarLabel.Name = "SugarLabel";
            this.SugarLabel.Size = new System.Drawing.Size(56, 20);
            this.SugarLabel.TabIndex = 5;
            this.SugarLabel.Text = "Sugar:";
            this.SugarLabel.Click += new System.EventHandler(this.Label3_Click);
            // 
            // SugarAmount
            // 
            this.SugarAmount.AutoSize = true;
            this.SugarAmount.Location = new System.Drawing.Point(251, 148);
            this.SugarAmount.Name = "SugarAmount";
            this.SugarAmount.Size = new System.Drawing.Size(0, 20);
            this.SugarAmount.TabIndex = 6;
            // 
            // ButterLabel
            // 
            this.ButterLabel.AutoSize = true;
            this.ButterLabel.Location = new System.Drawing.Point(172, 207);
            this.ButterLabel.Name = "ButterLabel";
            this.ButterLabel.Size = new System.Drawing.Size(57, 20);
            this.ButterLabel.TabIndex = 7;
            this.ButterLabel.Text = "Butter:";
            // 
            // ButterAmount
            // 
            this.ButterAmount.AutoSize = true;
            this.ButterAmount.Location = new System.Drawing.Point(251, 207);
            this.ButterAmount.Name = "ButterAmount";
            this.ButterAmount.Size = new System.Drawing.Size(0, 20);
            this.ButterAmount.TabIndex = 8;
            this.ButterAmount.Click += new System.EventHandler(this.ButterAmount_Click);
            // 
            // FlourLabel
            // 
            this.FlourLabel.AutoSize = true;
            this.FlourLabel.Location = new System.Drawing.Point(172, 271);
            this.FlourLabel.Name = "FlourLabel";
            this.FlourLabel.Size = new System.Drawing.Size(49, 20);
            this.FlourLabel.TabIndex = 9;
            this.FlourLabel.Text = "Flour:";
            // 
            // FlourAmount
            // 
            this.FlourAmount.AutoSize = true;
            this.FlourAmount.Location = new System.Drawing.Point(251, 271);
            this.FlourAmount.Name = "FlourAmount";
            this.FlourAmount.Size = new System.Drawing.Size(0, 20);
            this.FlourAmount.TabIndex = 10;
            this.FlourAmount.Click += new System.EventHandler(this.Label8_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.FlourAmount);
            this.Controls.Add(this.FlourLabel);
            this.Controls.Add(this.ButterAmount);
            this.Controls.Add(this.ButterLabel);
            this.Controls.Add(this.SugarAmount);
            this.Controls.Add(this.SugarLabel);
            this.Controls.Add(this.CalculateButton);
            this.Controls.Add(this.CookieNumber);
            this.Controls.Add(this.CookieLabel);
            this.Controls.Add(this.Title);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Title;
        private System.Windows.Forms.Label CookieLabel;
        private System.Windows.Forms.TextBox CookieNumber;
        private System.Windows.Forms.Button CalculateButton;
        private System.Windows.Forms.Label SugarLabel;
        private System.Windows.Forms.Label SugarAmount;
        private System.Windows.Forms.Label ButterLabel;
        private System.Windows.Forms.Label ButterAmount;
        private System.Windows.Forms.Label FlourLabel;
        private System.Windows.Forms.Label FlourAmount;
    }
}

