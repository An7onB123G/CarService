namespace CarService
{
    partial class CarsControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btn_clear = new System.Windows.Forms.Button();
            this.btn_delete = new System.Windows.Forms.Button();
            this.btn_edit = new System.Windows.Forms.Button();
            this.btn_add = new System.Windows.Forms.Button();
            this.lbl_carType = new System.Windows.Forms.Label();
            this.cmb_type = new System.Windows.Forms.ComboBox();
            this.txt_plate = new System.Windows.Forms.TextBox();
            this.lbl_plate = new System.Windows.Forms.Label();
            this.txt_year = new System.Windows.Forms.TextBox();
            this.lbl_year = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.txt_model = new System.Windows.Forms.TextBox();
            this.lbl_model = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_clear
            // 
            this.btn_clear.Location = new System.Drawing.Point(135, 348);
            this.btn_clear.Name = "btn_clear";
            this.btn_clear.Size = new System.Drawing.Size(88, 38);
            this.btn_clear.TabIndex = 31;
            this.btn_clear.Text = "Изчисти";
            this.btn_clear.UseVisualStyleBackColor = true;
            this.btn_clear.Click += new System.EventHandler(this.btn_clear_Click);
            // 
            // btn_delete
            // 
            this.btn_delete.Location = new System.Drawing.Point(36, 348);
            this.btn_delete.Name = "btn_delete";
            this.btn_delete.Size = new System.Drawing.Size(88, 38);
            this.btn_delete.TabIndex = 30;
            this.btn_delete.Text = "Премахни";
            this.btn_delete.UseVisualStyleBackColor = true;
            this.btn_delete.Click += new System.EventHandler(this.btn_delete_Click);
            // 
            // btn_edit
            // 
            this.btn_edit.Location = new System.Drawing.Point(135, 303);
            this.btn_edit.Name = "btn_edit";
            this.btn_edit.Size = new System.Drawing.Size(88, 39);
            this.btn_edit.TabIndex = 29;
            this.btn_edit.Text = "Редактирай";
            this.btn_edit.UseVisualStyleBackColor = true;
            this.btn_edit.Click += new System.EventHandler(this.btn_edit_Click);
            // 
            // btn_add
            // 
            this.btn_add.Location = new System.Drawing.Point(36, 303);
            this.btn_add.Name = "btn_add";
            this.btn_add.Size = new System.Drawing.Size(88, 39);
            this.btn_add.TabIndex = 28;
            this.btn_add.Text = "Добави";
            this.btn_add.UseVisualStyleBackColor = true;
            this.btn_add.Click += new System.EventHandler(this.btn_add_Click);
            // 
            // lbl_carType
            // 
            this.lbl_carType.AutoSize = true;
            this.lbl_carType.Location = new System.Drawing.Point(36, 238);
            this.lbl_carType.Name = "lbl_carType";
            this.lbl_carType.Size = new System.Drawing.Size(79, 13);
            this.lbl_carType.TabIndex = 27;
            this.lbl_carType.Text = "Вид на колата";
            // 
            // cmb_type
            // 
            this.cmb_type.FormattingEnabled = true;
            this.cmb_type.Location = new System.Drawing.Point(36, 257);
            this.cmb_type.Name = "cmb_type";
            this.cmb_type.Size = new System.Drawing.Size(159, 21);
            this.cmb_type.TabIndex = 26;
            // 
            // txt_plate
            // 
            this.txt_plate.Location = new System.Drawing.Point(36, 199);
            this.txt_plate.Name = "txt_plate";
            this.txt_plate.Size = new System.Drawing.Size(159, 20);
            this.txt_plate.TabIndex = 25;
            // 
            // lbl_plate
            // 
            this.lbl_plate.AutoSize = true;
            this.lbl_plate.Location = new System.Drawing.Point(33, 183);
            this.lbl_plate.Name = "lbl_plate";
            this.lbl_plate.Size = new System.Drawing.Size(65, 13);
            this.lbl_plate.TabIndex = 24;
            this.lbl_plate.Text = "Рег. Номер";
            // 
            // txt_year
            // 
            this.txt_year.Location = new System.Drawing.Point(36, 135);
            this.txt_year.Name = "txt_year";
            this.txt_year.Size = new System.Drawing.Size(159, 20);
            this.txt_year.TabIndex = 23;
            // 
            // lbl_year
            // 
            this.lbl_year.AutoSize = true;
            this.lbl_year.Location = new System.Drawing.Point(33, 119);
            this.lbl_year.Name = "lbl_year";
            this.lbl_year.Size = new System.Drawing.Size(43, 13);
            this.lbl_year.TabIndex = 22;
            this.lbl_year.Text = "Година";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(265, 47);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(492, 352);
            this.dataGridView1.TabIndex = 19;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_SelectionChanged);
            this.dataGridView1.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView1_CellMouseClick);
            // 
            // txt_model
            // 
            this.txt_model.Location = new System.Drawing.Point(36, 81);
            this.txt_model.Name = "txt_model";
            this.txt_model.Size = new System.Drawing.Size(159, 20);
            this.txt_model.TabIndex = 21;
            // 
            // lbl_model
            // 
            this.lbl_model.AutoSize = true;
            this.lbl_model.Location = new System.Drawing.Point(33, 64);
            this.lbl_model.Name = "lbl_model";
            this.lbl_model.Size = new System.Drawing.Size(40, 13);
            this.lbl_model.TabIndex = 20;
            this.lbl_model.Text = "Модел";
            // 
            // CarsControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btn_clear);
            this.Controls.Add(this.btn_delete);
            this.Controls.Add(this.btn_edit);
            this.Controls.Add(this.btn_add);
            this.Controls.Add(this.lbl_carType);
            this.Controls.Add(this.cmb_type);
            this.Controls.Add(this.txt_plate);
            this.Controls.Add(this.lbl_plate);
            this.Controls.Add(this.txt_year);
            this.Controls.Add(this.lbl_year);
            this.Controls.Add(this.lbl_model);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.txt_model);
            this.Name = "CarsControl";
            this.Size = new System.Drawing.Size(935, 567);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_clear;
        private System.Windows.Forms.Button btn_delete;
        private System.Windows.Forms.Button btn_edit;
        private System.Windows.Forms.Button btn_add;
        private System.Windows.Forms.Label lbl_carType;
        private System.Windows.Forms.ComboBox cmb_type;
        private System.Windows.Forms.TextBox txt_plate;
        private System.Windows.Forms.Label lbl_plate;
        private System.Windows.Forms.TextBox txt_year;
        private System.Windows.Forms.Label lbl_year;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox txt_model;
        private System.Windows.Forms.Label lbl_model;
    }
}
