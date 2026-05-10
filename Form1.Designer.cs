namespace Assignment_3._4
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            gridBeverage = new DataGridView();
            comboCoffeeRoast = new ComboBox();
            comboCream = new ComboBox();
            comboSweetner = new ComboBox();
            comboSizes = new ComboBox();
            comboTemp = new ComboBox();
            btnAddCoffee = new Button();
            btnDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)gridBeverage).BeginInit();
            SuspendLayout();
            // 
            // gridBeverage
            // 
            gridBeverage.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridBeverage.Location = new Point(282, 91);
            gridBeverage.Name = "gridBeverage";
            gridBeverage.RowHeadersWidth = 62;
            gridBeverage.Size = new Size(982, 349);
            gridBeverage.TabIndex = 0;
            // 
            // comboCoffeeRoast
            // 
            comboCoffeeRoast.BackColor = SystemColors.ButtonFace;
            comboCoffeeRoast.FormattingEnabled = true;
            comboCoffeeRoast.Location = new Point(145, 518);
            comboCoffeeRoast.Name = "comboCoffeeRoast";
            comboCoffeeRoast.Size = new Size(182, 33);
            comboCoffeeRoast.TabIndex = 1;
            comboCoffeeRoast.Text = "Roast";
            // 
            // comboCream
            // 
            comboCream.BackColor = SystemColors.ButtonFace;
            comboCream.FormattingEnabled = true;
            comboCream.Location = new Point(425, 518);
            comboCream.Name = "comboCream";
            comboCream.Size = new Size(182, 33);
            comboCream.TabIndex = 2;
            comboCream.Text = "Cream";
            // 
            // comboSweetner
            // 
            comboSweetner.BackColor = SystemColors.ButtonFace;
            comboSweetner.FormattingEnabled = true;
            comboSweetner.Location = new Point(693, 518);
            comboSweetner.Name = "comboSweetner";
            comboSweetner.Size = new Size(182, 33);
            comboSweetner.TabIndex = 3;
            comboSweetner.Text = "Sugar";
            // 
            // comboSizes
            // 
            comboSizes.BackColor = SystemColors.ButtonFace;
            comboSizes.FormattingEnabled = true;
            comboSizes.Location = new Point(967, 518);
            comboSizes.Name = "comboSizes";
            comboSizes.Size = new Size(182, 33);
            comboSizes.TabIndex = 4;
            comboSizes.Text = "Size";
            // 
            // comboTemp
            // 
            comboTemp.BackColor = SystemColors.ButtonFace;
            comboTemp.FormattingEnabled = true;
            comboTemp.Location = new Point(1220, 518);
            comboTemp.Name = "comboTemp";
            comboTemp.Size = new Size(182, 33);
            comboTemp.TabIndex = 5;
            comboTemp.Text = "Hot/Iced";
            // 
            // btnAddCoffee
            // 
            btnAddCoffee.BackColor = Color.Lime;
            btnAddCoffee.Font = new Font("Segoe UI", 14F);
            btnAddCoffee.Location = new Point(145, 633);
            btnAddCoffee.Name = "btnAddCoffee";
            btnAddCoffee.Size = new Size(231, 60);
            btnAddCoffee.TabIndex = 6;
            btnAddCoffee.Text = "Add Coffee";
            btnAddCoffee.UseVisualStyleBackColor = false;
            btnAddCoffee.Click += btnAddCoffee_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Red;
            btnDelete.Font = new Font("Segoe UI", 14F);
            btnDelete.Location = new Point(1158, 638);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(235, 55);
            btnDelete.TabIndex = 7;
            btnDelete.Text = "Delete Coffee";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1505, 962);
            Controls.Add(btnDelete);
            Controls.Add(btnAddCoffee);
            Controls.Add(comboTemp);
            Controls.Add(comboSizes);
            Controls.Add(comboSweetner);
            Controls.Add(comboCream);
            Controls.Add(comboCoffeeRoast);
            Controls.Add(gridBeverage);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)gridBeverage).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView gridBeverage;
        private ComboBox comboCoffeeRoast;
        private ComboBox comboCream;
        private ComboBox comboSweetner;
        private ComboBox comboSizes;
        private ComboBox comboTemp;
        private Button btnAddCoffee;
        private Button btnDelete;
    }
}
