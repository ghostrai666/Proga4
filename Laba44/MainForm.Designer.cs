namespace Laba44
{
    partial class MainForm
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
            dgvStudents = new DataGridView();
            btnAdd = new Button();
            btnDelete = new Button();
            txtName = new TextBox();
            txtSpeciality = new TextBox();
            txtGroup = new TextBox();
            txtDeleteId = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            SuspendLayout();
            // 
            // dgvStudents
            // 
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Location = new Point(67, 71);
            dgvStudents.Name = "dgvStudents";
            dgvStudents.RowHeadersWidth = 62;
            dgvStudents.Size = new Size(746, 477);
            dgvStudents.TabIndex = 0;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(874, 71);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(192, 232);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "добавить студента";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(874, 389);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(192, 159);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "удалить студента";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // txtName
            // 
            txtName.Location = new Point(1139, 99);
            txtName.Name = "txtName";
            txtName.Size = new Size(258, 31);
            txtName.TabIndex = 3;
            // 
            // txtSpeciality
            // 
            txtSpeciality.Location = new Point(1139, 182);
            txtSpeciality.Name = "txtSpeciality";
            txtSpeciality.Size = new Size(258, 31);
            txtSpeciality.TabIndex = 4;
            // 
            // txtGroup
            // 
            txtGroup.Location = new Point(1139, 272);
            txtGroup.Name = "txtGroup";
            txtGroup.Size = new Size(258, 31);
            txtGroup.TabIndex = 5;
            // 
            // txtDeleteId
            // 
            txtDeleteId.Location = new Point(1139, 417);
            txtDeleteId.Name = "txtDeleteId";
            txtDeleteId.Size = new Size(258, 31);
            txtDeleteId.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(1139, 71);
            label1.Name = "label1";
            label1.Size = new Size(44, 25);
            label1.TabIndex = 7;
            label1.Text = "имя";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(1139, 154);
            label2.Name = "label2";
            label2.Size = new Size(118, 25);
            label2.TabIndex = 8;
            label2.Text = "направление";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(1139, 244);
            label3.Name = "label3";
            label3.Size = new Size(68, 25);
            label3.TabIndex = 9;
            label3.Text = "группа";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(1139, 389);
            label4.Name = "label4";
            label4.Size = new Size(203, 25);
            label4.TabIndex = 10;
            label4.Text = "id удаляемого студента";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1625, 682);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtDeleteId);
            Controls.Add(txtGroup);
            Controls.Add(txtSpeciality);
            Controls.Add(txtName);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(dgvStudents);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvStudents;
        private Button btnAdd;
        private Button btnDelete;
        private TextBox txtName;
        private TextBox txtSpeciality;
        private TextBox txtGroup;
        private TextBox txtDeleteId;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}