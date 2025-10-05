namespace AmusementParkProject
{
    partial class mainform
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
            this.RIDES = new System.Windows.Forms.Button();
            this.EMPLOYEE = new System.Windows.Forms.Button();
            this.picnic = new System.Windows.Forms.Button();
            this.EXIT = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // RIDES
            // 
            this.RIDES.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RIDES.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.RIDES.Location = new System.Drawing.Point(361, 540);
            this.RIDES.Name = "RIDES";
            this.RIDES.Size = new System.Drawing.Size(153, 61);
            this.RIDES.TabIndex = 0;
            this.RIDES.Text = "RIDES";
            this.RIDES.UseVisualStyleBackColor = true;
            this.RIDES.Click += new System.EventHandler(this.RIDES_Click);
            // 
            // EMPLOYEE
            // 
            this.EMPLOYEE.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EMPLOYEE.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.EMPLOYEE.Location = new System.Drawing.Point(76, 540);
            this.EMPLOYEE.Name = "EMPLOYEE";
            this.EMPLOYEE.Size = new System.Drawing.Size(149, 61);
            this.EMPLOYEE.TabIndex = 2;
            this.EMPLOYEE.Text = "ADMIN";
            this.EMPLOYEE.UseVisualStyleBackColor = true;
            this.EMPLOYEE.Click += new System.EventHandler(this.EMPLOYEE_Click);
            // 
            // picnic
            // 
            this.picnic.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.picnic.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.picnic.Location = new System.Drawing.Point(639, 540);
            this.picnic.Name = "picnic";
            this.picnic.Size = new System.Drawing.Size(150, 61);
            this.picnic.TabIndex = 3;
            this.picnic.Text = "PICNIC SPOT RESERVATION";
            this.picnic.UseVisualStyleBackColor = true;
            this.picnic.Click += new System.EventHandler(this.picnic_Click);
            // 
            // EXIT
            // 
            this.EXIT.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EXIT.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.EXIT.Location = new System.Drawing.Point(882, 541);
            this.EXIT.Name = "EXIT";
            this.EXIT.Size = new System.Drawing.Size(139, 60);
            this.EXIT.TabIndex = 4;
            this.EXIT.Text = "EXIT";
            this.EXIT.UseVisualStyleBackColor = true;
            this.EXIT.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Navy;
            this.label1.Font = new System.Drawing.Font("Ravie", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.label1.Location = new System.Drawing.Point(632, 252);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(464, 38);
            this.label1.TabIndex = 5;
            this.label1.Text = "THE CARNIVAL FUNFAIR";
            // 
            // mainform
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::AmusementParkProject.Properties.Resources.pic1;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1102, 648);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.EXIT);
            this.Controls.Add(this.picnic);
            this.Controls.Add(this.EMPLOYEE);
            this.Controls.Add(this.RIDES);
            this.Name = "mainform";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "mainform";
            this.Load += new System.EventHandler(this.mainform_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button RIDES;
        private System.Windows.Forms.Button EMPLOYEE;
        private System.Windows.Forms.Button picnic;
        private System.Windows.Forms.Button EXIT;
        private System.Windows.Forms.Label label1;
    }
}