namespace TRZBD
{
    partial class MaterialCalculatorForm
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
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelContent = new System.Windows.Forms.Panel();
            this.lblResult = new System.Windows.Forms.Label();
            this.nudParameter2 = new System.Windows.Forms.NumericUpDown();
            this.lblParameter2 = new System.Windows.Forms.Label();
            this.nudParameter1 = new System.Windows.Forms.NumericUpDown();
            this.lblParameter1 = new System.Windows.Forms.Label();
            this.nudProductQuantity = new System.Windows.Forms.NumericUpDown();
            this.lblProductQuantity = new System.Windows.Forms.Label();
            this.cboMaterialType = new System.Windows.Forms.ComboBox();
            this.lblMaterialType = new System.Windows.Forms.Label();
            this.cboProductType = new System.Windows.Forms.ComboBox();
            this.lblProductType = new System.Windows.Forms.Label();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.panelHeader.SuspendLayout();
            this.panelContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudParameter2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudParameter1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudProductQuantity)).BeginInit();
            this.panelButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(103, 186, 128);
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(500, 60);
            this.panelHeader.TabIndex = 0;
            this.panelHeader.Padding = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.panelHeader.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(300, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Калькулятор материалов";
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.Color.FromArgb(244, 232, 211);
            this.panelContent.Controls.Add(this.lblResult);
            this.panelContent.Controls.Add(this.nudParameter2);
            this.panelContent.Controls.Add(this.lblParameter2);
            this.panelContent.Controls.Add(this.nudParameter1);
            this.panelContent.Controls.Add(this.lblParameter1);
            this.panelContent.Controls.Add(this.nudProductQuantity);
            this.panelContent.Controls.Add(this.lblProductQuantity);
            this.panelContent.Controls.Add(this.cboMaterialType);
            this.panelContent.Controls.Add(this.lblMaterialType);
            this.panelContent.Controls.Add(this.cboProductType);
            this.panelContent.Controls.Add(this.lblProductType);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(0, 60);
            this.panelContent.Name = "panelContent";
            this.panelContent.Padding = new System.Windows.Forms.Padding(20, 20, 20, 20);
            this.panelContent.Size = new System.Drawing.Size(500, 320);
            this.panelContent.TabIndex = 1;
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblResult.ForeColor = System.Drawing.Color.FromArgb(103, 186, 128);
            this.lblResult.Location = new System.Drawing.Point(20, 260);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(0, 21);
            this.lblResult.TabIndex = 10;
            this.lblResult.Visible = false;
            // 
            // nudParameter2
            // 
            this.nudParameter2.DecimalPlaces = 2;
            this.nudParameter2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.nudParameter2.Location = new System.Drawing.Point(200, 220);
            this.nudParameter2.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudParameter2.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.nudParameter2.Name = "nudParameter2";
            this.nudParameter2.Size = new System.Drawing.Size(100, 25);
            this.nudParameter2.TabIndex = 9;
            this.nudParameter2.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblParameter2
            // 
            this.lblParameter2.AutoSize = true;
            this.lblParameter2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblParameter2.Location = new System.Drawing.Point(20, 223);
            this.lblParameter2.Name = "lblParameter2";
            this.lblParameter2.Size = new System.Drawing.Size(165, 19);
            this.lblParameter2.TabIndex = 8;
            this.lblParameter2.Text = "Параметр продукции 2:";
            // 
            // nudParameter1
            // 
            this.nudParameter1.DecimalPlaces = 2;
            this.nudParameter1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.nudParameter1.Location = new System.Drawing.Point(200, 180);
            this.nudParameter1.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudParameter1.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.nudParameter1.Name = "nudParameter1";
            this.nudParameter1.Size = new System.Drawing.Size(100, 25);
            this.nudParameter1.TabIndex = 7;
            this.nudParameter1.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblParameter1
            // 
            this.lblParameter1.AutoSize = true;
            this.lblParameter1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblParameter1.Location = new System.Drawing.Point(20, 183);
            this.lblParameter1.Name = "lblParameter1";
            this.lblParameter1.Size = new System.Drawing.Size(165, 19);
            this.lblParameter1.TabIndex = 6;
            this.lblParameter1.Text = "Параметр продукции 1:";
            // 
            // nudProductQuantity
            // 
            this.nudProductQuantity.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.nudProductQuantity.Location = new System.Drawing.Point(200, 140);
            this.nudProductQuantity.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudProductQuantity.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudProductQuantity.Name = "nudProductQuantity";
            this.nudProductQuantity.Size = new System.Drawing.Size(100, 25);
            this.nudProductQuantity.TabIndex = 5;
            this.nudProductQuantity.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblProductQuantity
            // 
            this.lblProductQuantity.AutoSize = true;
            this.lblProductQuantity.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblProductQuantity.Location = new System.Drawing.Point(20, 143);
            this.lblProductQuantity.Name = "lblProductQuantity";
            this.lblProductQuantity.Size = new System.Drawing.Size(150, 19);
            this.lblProductQuantity.TabIndex = 4;
            this.lblProductQuantity.Text = "Количество продукции:";
            // 
            // cboMaterialType
            // 
            this.cboMaterialType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMaterialType.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cboMaterialType.FormattingEnabled = true;
            this.cboMaterialType.Location = new System.Drawing.Point(200, 100);
            this.cboMaterialType.Name = "cboMaterialType";
            this.cboMaterialType.Size = new System.Drawing.Size(260, 25);
            this.cboMaterialType.TabIndex = 3;
            // 
            // lblMaterialType
            // 
            this.lblMaterialType.AutoSize = true;
            this.lblMaterialType.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblMaterialType.Location = new System.Drawing.Point(20, 103);
            this.lblMaterialType.Name = "lblMaterialType";
            this.lblMaterialType.Size = new System.Drawing.Size(95, 19);
            this.lblMaterialType.TabIndex = 2;
            this.lblMaterialType.Text = "Тип материала:";
            // 
            // cboProductType
            // 
            this.cboProductType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboProductType.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cboProductType.FormattingEnabled = true;
            this.cboProductType.Location = new System.Drawing.Point(200, 60);
            this.cboProductType.Name = "cboProductType";
            this.cboProductType.Size = new System.Drawing.Size(260, 25);
            this.cboProductType.TabIndex = 1;
            // 
            // lblProductType
            // 
            this.lblProductType.AutoSize = true;
            this.lblProductType.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblProductType.Location = new System.Drawing.Point(20, 63);
            this.lblProductType.Name = "lblProductType";
            this.lblProductType.Size = new System.Drawing.Size(110, 19);
            this.lblProductType.TabIndex = 0;
            this.lblProductType.Text = "Тип продукции:";
            // 
            // panelButtons
            // 
            this.panelButtons.BackColor = System.Drawing.Color.FromArgb(244, 232, 211);
            this.panelButtons.Controls.Add(this.btnClose);
            this.panelButtons.Controls.Add(this.btnCalculate);
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelButtons.Location = new System.Drawing.Point(0, 380);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(500, 70);
            this.panelButtons.TabIndex = 2;
            this.panelButtons.Padding = new System.Windows.Forms.Padding(20, 15, 20, 15);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(103, 186, 128);
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(390, 18);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(90, 36);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "Закрыть";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnCalculate
            // 
            this.btnCalculate.BackColor = System.Drawing.Color.FromArgb(103, 186, 128);
            this.btnCalculate.FlatAppearance.BorderSize = 0;
            this.btnCalculate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalculate.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCalculate.ForeColor = System.Drawing.Color.White;
            this.btnCalculate.Location = new System.Drawing.Point(280, 18);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(90, 36);
            this.btnCalculate.TabIndex = 0;
            this.btnCalculate.Text = "Рассчитать";
            this.btnCalculate.UseVisualStyleBackColor = false;
            this.btnCalculate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // MaterialCalculatorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(500, 450);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelButtons);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MaterialCalculatorForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Калькулятор материалов";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelContent.ResumeLayout(false);
            this.panelContent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudParameter2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudParameter1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudProductQuantity)).EndInit();
            this.panelButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.ComboBox cboProductType;
        private System.Windows.Forms.Label lblProductType;
        private System.Windows.Forms.ComboBox cboMaterialType;
        private System.Windows.Forms.Label lblMaterialType;
        private System.Windows.Forms.NumericUpDown nudProductQuantity;
        private System.Windows.Forms.Label lblProductQuantity;
        private System.Windows.Forms.NumericUpDown nudParameter1;
        private System.Windows.Forms.Label lblParameter1;
        private System.Windows.Forms.NumericUpDown nudParameter2;
        private System.Windows.Forms.Label lblParameter2;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnCalculate;
    }
}
