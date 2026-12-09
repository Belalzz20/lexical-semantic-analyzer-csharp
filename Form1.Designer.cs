namespace project_compiler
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
            this.inputTextBox = new System.Windows.Forms.TextBox();
            this.scanButton = new System.Windows.Forms.Button();
            this.tokensListBox = new System.Windows.Forms.ListBox();
            this.tokenCountLabel = new System.Windows.Forms.Label();
            this.clearButton = new System.Windows.Forms.Button();
            this.exitButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // inputTextBox
            // 
            this.inputTextBox.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.inputTextBox.Location = new System.Drawing.Point(41, 56);
            this.inputTextBox.Multiline = true;
            this.inputTextBox.Name = "inputTextBox";
            this.inputTextBox.Size = new System.Drawing.Size(440, 211);
            this.inputTextBox.TabIndex = 0;
            // 
            // scanButton
            // 
            this.scanButton.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.scanButton.Location = new System.Drawing.Point(183, 289);
            this.scanButton.Name = "scanButton";
            this.scanButton.Size = new System.Drawing.Size(139, 44);
            this.scanButton.TabIndex = 1;
            this.scanButton.Text = "scanButton";
            this.scanButton.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage;
            this.scanButton.UseVisualStyleBackColor = true;
            this.scanButton.Click += new System.EventHandler(this.scanButton_Click_1);
            // 
            // tokensListBox
            // 
            this.tokensListBox.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tokensListBox.FormattingEnabled = true;
            this.tokensListBox.ItemHeight = 16;
            this.tokensListBox.Location = new System.Drawing.Point(41, 414);
            this.tokensListBox.Name = "tokensListBox";
            this.tokensListBox.Size = new System.Drawing.Size(440, 196);
            this.tokensListBox.TabIndex = 2;
            // 
            // tokenCountLabel
            // 
            this.tokenCountLabel.AutoSize = true;
            this.tokenCountLabel.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tokenCountLabel.Location = new System.Drawing.Point(41, 22);
            this.tokenCountLabel.Name = "tokenCountLabel";
            this.tokenCountLabel.Size = new System.Drawing.Size(89, 18);
            this.tokenCountLabel.TabIndex = 3;
            this.tokenCountLabel.Text = "Input Code";
            // 
            // clearButton
            // 
            this.clearButton.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.clearButton.Location = new System.Drawing.Point(183, 353);
            this.clearButton.Name = "clearButton";
            this.clearButton.Size = new System.Drawing.Size(139, 44);
            this.clearButton.TabIndex = 4;
            this.clearButton.Text = "clearButton";
            this.clearButton.UseVisualStyleBackColor = true;
            // 
            // exitButton
            // 
            this.exitButton.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.exitButton.Location = new System.Drawing.Point(363, 648);
            this.exitButton.Name = "exitButton";
            this.exitButton.Size = new System.Drawing.Size(118, 39);
            this.exitButton.TabIndex = 5;
            this.exitButton.Text = "exitButton";
            this.exitButton.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(544, 699);
            this.Controls.Add(this.exitButton);
            this.Controls.Add(this.clearButton);
            this.Controls.Add(this.tokenCountLabel);
            this.Controls.Add(this.tokensListBox);
            this.Controls.Add(this.scanButton);
            this.Controls.Add(this.inputTextBox);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox inputTextBox;
        private System.Windows.Forms.Button scanButton;
        private System.Windows.Forms.ListBox tokensListBox;
        private System.Windows.Forms.Label tokenCountLabel;
        private System.Windows.Forms.Button clearButton;
        private System.Windows.Forms.Button exitButton;
    }
}

