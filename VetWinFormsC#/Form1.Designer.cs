namespace VetWinFormsC_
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
            dgvData = new DataGridView();
            btnLoadData = new Button();
            btnInsert = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            txtIdRelacionado = new TextBox();
            txtInput = new TextBox();
            cmbTables = new ComboBox();
            cmbDatabase = new ComboBox();
            txtID = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvData).BeginInit();
            SuspendLayout();
            // 
            // dgvData
            // 
            dgvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvData.Location = new Point(45, 284);
            dgvData.Name = "dgvData";
            dgvData.RowHeadersWidth = 62;
            dgvData.Size = new Size(1136, 407);
            dgvData.TabIndex = 0;
            dgvData.CellClick += dgvData_CellClick;
            // 
            // btnLoadData
            // 
            btnLoadData.Location = new Point(743, 62);
            btnLoadData.Name = "btnLoadData";
            btnLoadData.Size = new Size(112, 34);
            btnLoadData.TabIndex = 2;
            btnLoadData.Text = "Load Data";
            btnLoadData.UseVisualStyleBackColor = true;
            btnLoadData.Click += btnLoadData_Click;
            // 
            // btnInsert
            // 
            btnInsert.Location = new Point(490, 113);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(112, 34);
            btnInsert.TabIndex = 3;
            btnInsert.Text = "Insert";
            btnInsert.UseVisualStyleBackColor = true;
            btnInsert.Click += btnInsert_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(363, 113);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(112, 34);
            btnUpdate.TabIndex = 4;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(608, 113);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(112, 34);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // txtIdRelacionado
            // 
            txtIdRelacionado.Location = new Point(201, 150);
            txtIdRelacionado.Name = "txtIdRelacionado";
            txtIdRelacionado.Size = new Size(150, 31);
            txtIdRelacionado.TabIndex = 6;
            // 
            // txtInput
            // 
            txtInput.Location = new Point(201, 113);
            txtInput.Name = "txtInput";
            txtInput.Size = new Size(150, 31);
            txtInput.TabIndex = 7;
            // 
            // cmbTables
            // 
            cmbTables.FormattingEnabled = true;
            cmbTables.Location = new Point(542, 61);
            cmbTables.Name = "cmbTables";
            cmbTables.Size = new Size(182, 33);
            cmbTables.TabIndex = 8;
            // 
            // cmbDatabase
            // 
            cmbDatabase.FormattingEnabled = true;
            cmbDatabase.Items.AddRange(new object[] { "SQL Server", "MariaDB" });
            cmbDatabase.Location = new Point(201, 62);
            cmbDatabase.Name = "cmbDatabase";
            cmbDatabase.Size = new Size(182, 33);
            cmbDatabase.TabIndex = 10;
            // 
            // txtID
            // 
            txtID.Location = new Point(201, 187);
            txtID.Name = "txtID";
            txtID.Size = new Size(150, 31);
            txtID.TabIndex = 11;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(91, 118);
            label1.Name = "label1";
            label1.Size = new Size(54, 25);
            label1.TabIndex = 12;
            label1.Text = "Input";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(91, 156);
            label2.Name = "label2";
            label2.Size = new Size(108, 25);
            label2.TabIndex = 13;
            label2.Text = "Relacionado";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(91, 193);
            label3.Name = "label3";
            label3.Size = new Size(30, 25);
            label3.TabIndex = 14;
            label3.Text = "ID";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1381, 703);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtID);
            Controls.Add(cmbDatabase);
            Controls.Add(cmbTables);
            Controls.Add(txtInput);
            Controls.Add(txtIdRelacionado);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnInsert);
            Controls.Add(btnLoadData);
            Controls.Add(dgvData);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvData).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvData;
        private Button btnLoadData;
        private Button btnInsert;
        private Button btnUpdate;
        private Button btnDelete;
        private TextBox txtIdRelacionado;
        private TextBox txtInput;
        private ComboBox cmbTables;
        private ComboBox cmbDatabase;
        private TextBox txtID;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}
