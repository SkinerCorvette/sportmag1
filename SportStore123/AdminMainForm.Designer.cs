namespace SportStore123
{
    partial class AdminMainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminMainForm));
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.comboBoxSort = new System.Windows.Forms.ComboBox();
            this.comboBoxFilter = new System.Windows.Forms.ComboBox();
            this.textBoxSearch = new System.Windows.Forms.TextBox();
            this.buttonAdd = new System.Windows.Forms.Button();
            this.buttonEdit = new System.Windows.Forms.Button();
            this.buttonDlt = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.labelFIO = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.DescL = new System.Windows.Forms.Label();
            this.SupL = new System.Windows.Forms.Label();
            this.ManuL = new System.Windows.Forms.Label();
            this.CatL = new System.Windows.Forms.Label();
            this.NameL = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.Price = new System.Windows.Forms.Label();
            this.StockL = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.SaleL = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(119, 82);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(693, 291);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.Click += new System.EventHandler(this.dataGridView1_Click);
            // 
            // comboBoxSort
            // 
            this.comboBoxSort.FormattingEnabled = true;
            this.comboBoxSort.Location = new System.Drawing.Point(564, 53);
            this.comboBoxSort.Name = "comboBoxSort";
            this.comboBoxSort.Size = new System.Drawing.Size(121, 23);
            this.comboBoxSort.TabIndex = 1;
            this.comboBoxSort.SelectedIndexChanged += new System.EventHandler(this.comboBoxSort_SelectedIndexChanged);
            // 
            // comboBoxFilter
            // 
            this.comboBoxFilter.FormattingEnabled = true;
            this.comboBoxFilter.Location = new System.Drawing.Point(691, 53);
            this.comboBoxFilter.Name = "comboBoxFilter";
            this.comboBoxFilter.Size = new System.Drawing.Size(121, 23);
            this.comboBoxFilter.TabIndex = 2;
            this.comboBoxFilter.SelectedIndexChanged += new System.EventHandler(this.comboBoxFilter_SelectedIndexChanged);
            // 
            // textBoxSearch
            // 
            this.textBoxSearch.Location = new System.Drawing.Point(119, 53);
            this.textBoxSearch.Name = "textBoxSearch";
            this.textBoxSearch.Size = new System.Drawing.Size(401, 23);
            this.textBoxSearch.TabIndex = 3;
            this.textBoxSearch.TextChanged += new System.EventHandler(this.textBoxSearch_TextChanged);
            // 
            // buttonAdd
            // 
            this.buttonAdd.BackColor = System.Drawing.Color.Red;
            this.buttonAdd.Location = new System.Drawing.Point(849, 142);
            this.buttonAdd.Name = "buttonAdd";
            this.buttonAdd.Size = new System.Drawing.Size(75, 23);
            this.buttonAdd.TabIndex = 4;
            this.buttonAdd.Text = "Добавить";
            this.buttonAdd.UseVisualStyleBackColor = false;
            this.buttonAdd.Click += new System.EventHandler(this.buttonAdd_Click);
            // 
            // buttonEdit
            // 
            this.buttonEdit.BackColor = System.Drawing.Color.Red;
            this.buttonEdit.Location = new System.Drawing.Point(838, 191);
            this.buttonEdit.Name = "buttonEdit";
            this.buttonEdit.Size = new System.Drawing.Size(95, 23);
            this.buttonEdit.TabIndex = 5;
            this.buttonEdit.Text = "Редактировать";
            this.buttonEdit.UseVisualStyleBackColor = false;
            this.buttonEdit.Click += new System.EventHandler(this.buttonEdit_Click);
            // 
            // buttonDlt
            // 
            this.buttonDlt.BackColor = System.Drawing.Color.Red;
            this.buttonDlt.Location = new System.Drawing.Point(849, 231);
            this.buttonDlt.Name = "buttonDlt";
            this.buttonDlt.Size = new System.Drawing.Size(75, 23);
            this.buttonDlt.TabIndex = 6;
            this.buttonDlt.Text = "Удалить";
            this.buttonDlt.UseVisualStyleBackColor = false;
            this.buttonDlt.Click += new System.EventHandler(this.buttonDlt_Click);
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.Red;
            this.button4.Location = new System.Drawing.Point(849, 370);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(75, 23);
            this.button4.TabIndex = 7;
            this.button4.Text = "Назад";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(684, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(111, 15);
            this.label1.TabIndex = 8;
            this.label1.Text = "ФИО пользователя:";
            // 
            // labelFIO
            // 
            this.labelFIO.AutoSize = true;
            this.labelFIO.Location = new System.Drawing.Point(801, 9);
            this.labelFIO.Name = "labelFIO";
            this.labelFIO.Size = new System.Drawing.Size(38, 15);
            this.labelFIO.TabIndex = 9;
            this.labelFIO.Text = "label2";
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.SupL);
            this.panel1.Controls.Add(this.ManuL);
            this.panel1.Controls.Add(this.CatL);
            this.panel1.Controls.Add(this.NameL);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Location = new System.Drawing.Point(119, 391);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(693, 168);
            this.panel1.TabIndex = 10;
            // 
            // panel3
            // 
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.DescL);
            this.panel3.Location = new System.Drawing.Point(255, 55);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(263, 69);
            this.panel3.TabIndex = 6;
            // 
            // DescL
            // 
            this.DescL.AutoSize = true;
            this.DescL.Location = new System.Drawing.Point(3, 0);
            this.DescL.Name = "DescL";
            this.DescL.Size = new System.Drawing.Size(61, 15);
            this.DescL.TabIndex = 3;
            this.DescL.Text = "Описание";
            // 
            // SupL
            // 
            this.SupL.AutoSize = true;
            this.SupL.Location = new System.Drawing.Point(201, 152);
            this.SupL.Name = "SupL";
            this.SupL.Size = new System.Drawing.Size(68, 15);
            this.SupL.TabIndex = 5;
            this.SupL.Text = "Поставщик";
            // 
            // ManuL
            // 
            this.ManuL.AutoSize = true;
            this.ManuL.Location = new System.Drawing.Point(201, 127);
            this.ManuL.Name = "ManuL";
            this.ManuL.Size = new System.Drawing.Size(92, 15);
            this.ManuL.TabIndex = 4;
            this.ManuL.Text = "Производитель";
            // 
            // CatL
            // 
            this.CatL.AutoSize = true;
            this.CatL.Font = new System.Drawing.Font("Comic Sans MS", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.CatL.Location = new System.Drawing.Point(311, 26);
            this.CatL.Name = "CatL";
            this.CatL.Size = new System.Drawing.Size(105, 26);
            this.CatL.TabIndex = 2;
            this.CatL.Text = "Категория";
            // 
            // NameL
            // 
            this.NameL.AutoSize = true;
            this.NameL.Font = new System.Drawing.Font("Comic Sans MS", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.NameL.Location = new System.Drawing.Point(287, -1);
            this.NameL.Name = "NameL";
            this.NameL.Size = new System.Drawing.Size(148, 26);
            this.NameL.TabIndex = 1;
            this.NameL.Text = "Наименование";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Location = new System.Drawing.Point(-1, -1);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(196, 168);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.Price);
            this.panel2.Controls.Add(this.StockL);
            this.panel2.Controls.Add(this.label9);
            this.panel2.Controls.Add(this.SaleL);
            this.panel2.Location = new System.Drawing.Point(672, 391);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(140, 168);
            this.panel2.TabIndex = 0;
            // 
            // Price
            // 
            this.Price.AutoSize = true;
            this.Price.Location = new System.Drawing.Point(79, 19);
            this.Price.Name = "Price";
            this.Price.Size = new System.Drawing.Size(34, 15);
            this.Price.TabIndex = 9;
            this.Price.Text = "Цена";
            // 
            // StockL
            // 
            this.StockL.AutoSize = true;
            this.StockL.Location = new System.Drawing.Point(79, 72);
            this.StockL.Name = "StockL";
            this.StockL.Size = new System.Drawing.Size(43, 15);
            this.StockL.TabIndex = 8;
            this.StockL.Text = "label10";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(2, 72);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(71, 15);
            this.label9.TabIndex = 7;
            this.label9.Text = "Количество";
            // 
            // SaleL
            // 
            this.SaleL.AutoSize = true;
            this.SaleL.Location = new System.Drawing.Point(15, 19);
            this.SaleL.Name = "SaleL";
            this.SaleL.Size = new System.Drawing.Size(44, 15);
            this.SaleL.TabIndex = 6;
            this.SaleL.Text = "Скидка";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Comic Sans MS", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label4.Location = new System.Drawing.Point(82, -2);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(596, 52);
            this.label4.TabIndex = 15;
            this.label4.Text = "Главная форма администратора";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Red;
            this.button1.Location = new System.Drawing.Point(849, 341);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 16;
            this.button1.Text = "Заказы";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // AdminMainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightGreen;
            this.ClientSize = new System.Drawing.Size(945, 571);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.labelFIO);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.buttonDlt);
            this.Controls.Add(this.buttonEdit);
            this.Controls.Add(this.buttonAdd);
            this.Controls.Add(this.textBoxSearch);
            this.Controls.Add(this.comboBoxFilter);
            this.Controls.Add(this.comboBoxSort);
            this.Controls.Add(this.dataGridView1);
            this.Font = new System.Drawing.Font("Comic Sans MS", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "AdminMainForm";
            this.Text = "AdminMainForm";
            this.Load += new System.EventHandler(this.AdminMainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.ComboBox comboBoxSort;
        private System.Windows.Forms.ComboBox comboBoxFilter;
        private System.Windows.Forms.TextBox textBoxSearch;
        private System.Windows.Forms.Button buttonAdd;
        private System.Windows.Forms.Button buttonEdit;
        private System.Windows.Forms.Button buttonDlt;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label labelFIO;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label SupL;
        private System.Windows.Forms.Label ManuL;
        private System.Windows.Forms.Label DescL;
        private System.Windows.Forms.Label CatL;
        private System.Windows.Forms.Label NameL;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label StockL;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label SaleL;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label Price;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button button1;
    }
}