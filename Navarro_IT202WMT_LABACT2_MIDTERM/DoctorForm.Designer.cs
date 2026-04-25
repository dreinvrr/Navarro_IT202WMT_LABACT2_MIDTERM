namespace Navarro_IT202WMT_LABACT2_MIDTERM
{
    partial class DoctorForm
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
            this.txtSpecialization = new System.Windows.Forms.TextBox();
            this.txtBox2 = new System.Windows.Forms.Label();
            this.txtDoctorName = new System.Windows.Forms.TextBox();
            this.txtBox1 = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtSpecialization
            // 
            this.txtSpecialization.Location = new System.Drawing.Point(214, 89);
            this.txtSpecialization.Name = "txtSpecialization";
            this.txtSpecialization.Size = new System.Drawing.Size(100, 20);
            this.txtSpecialization.TabIndex = 7;
            // 
            // txtBox2
            // 
            this.txtBox2.AutoSize = true;
            this.txtBox2.Location = new System.Drawing.Point(211, 64);
            this.txtBox2.Name = "txtBox2";
            this.txtBox2.Size = new System.Drawing.Size(75, 13);
            this.txtBox2.TabIndex = 6;
            this.txtBox2.Text = "Specialization:";
            // 
            // txtDoctorName
            // 
            this.txtDoctorName.Location = new System.Drawing.Point(52, 89);
            this.txtDoctorName.Name = "txtDoctorName";
            this.txtDoctorName.Size = new System.Drawing.Size(100, 20);
            this.txtDoctorName.TabIndex = 5;
            // 
            // txtBox1
            // 
            this.txtBox1.AutoSize = true;
            this.txtBox1.Location = new System.Drawing.Point(49, 64);
            this.txtBox1.Name = "txtBox1";
            this.txtBox1.Size = new System.Drawing.Size(73, 13);
            this.txtBox1.TabIndex = 4;
            this.txtBox1.Text = "Doctor Name:";
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.PaleGreen;
            this.btnSave.Location = new System.Drawing.Point(146, 146);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 23);
            this.btnSave.TabIndex = 9;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            // 
            // DoctorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(386, 273);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.txtSpecialization);
            this.Controls.Add(this.txtBox2);
            this.Controls.Add(this.txtDoctorName);
            this.Controls.Add(this.txtBox1);
            this.Name = "DoctorForm";
            this.Text = "Doctor Form";
            this.Load += new System.EventHandler(this.DoctorForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtSpecialization;
        private System.Windows.Forms.Label txtBox2;
        private System.Windows.Forms.TextBox txtDoctorName;
        private System.Windows.Forms.Label txtBox1;
        private System.Windows.Forms.Button btnSave;
    }
}