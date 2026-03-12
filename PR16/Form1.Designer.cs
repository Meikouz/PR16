namespace PR16
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblState;
        private System.Windows.Forms.Label lblAction;
        private System.Windows.Forms.ComboBox comboDrinks;
        private System.Windows.Forms.Button btnInsertCoin;
        private System.Windows.Forms.Button btnSelectDrink;
        private System.Windows.Forms.Button btnPrepare;
        private System.Windows.Forms.Button btnTakeDrink;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblState = new System.Windows.Forms.Label();
            this.lblAction = new System.Windows.Forms.Label();
            this.comboDrinks = new System.Windows.Forms.ComboBox();
            this.btnInsertCoin = new System.Windows.Forms.Button();
            this.btnSelectDrink = new System.Windows.Forms.Button();
            this.btnPrepare = new System.Windows.Forms.Button();
            this.btnTakeDrink = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblState
            // 
            this.lblState.AutoSize = true;
            this.lblState.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblState.Location = new System.Drawing.Point(34, 32);
            this.lblState.Name = "lblState";
            this.lblState.Size = new System.Drawing.Size(57, 25);
            this.lblState.TabIndex = 6;
            this.lblState.Text = "Стан:";
            // 
            // lblAction
            // 
            this.lblAction.AutoSize = true;
            this.lblAction.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblAction.Location = new System.Drawing.Point(34, 75);
            this.lblAction.Name = "lblAction";
            this.lblAction.Size = new System.Drawing.Size(44, 25);
            this.lblAction.TabIndex = 5;
            this.lblAction.Text = "Дія:";
            // 
            // comboDrinks
            // 
            this.comboDrinks.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboDrinks.FormattingEnabled = true;
            this.comboDrinks.Items.AddRange(new object[] {
            "Еспресо",
            "Американо",
            "Капучино",
            "Лате"});
            this.comboDrinks.Location = new System.Drawing.Point(39, 128);
            this.comboDrinks.Name = "comboDrinks";
            this.comboDrinks.Size = new System.Drawing.Size(205, 24);
            this.comboDrinks.TabIndex = 4;
            // 
            // btnInsertCoin
            // 
            this.btnInsertCoin.Location = new System.Drawing.Point(39, 181);
            this.btnInsertCoin.Name = "btnInsertCoin";
            this.btnInsertCoin.Size = new System.Drawing.Size(206, 37);
            this.btnInsertCoin.TabIndex = 3;
            this.btnInsertCoin.Text = "Внести монету";
            this.btnInsertCoin.UseVisualStyleBackColor = true;
            this.btnInsertCoin.Click += new System.EventHandler(this.btnInsertCoin_Click);
            // 
            // btnSelectDrink
            // 
            this.btnSelectDrink.Location = new System.Drawing.Point(39, 235);
            this.btnSelectDrink.Name = "btnSelectDrink";
            this.btnSelectDrink.Size = new System.Drawing.Size(206, 37);
            this.btnSelectDrink.TabIndex = 2;
            this.btnSelectDrink.Text = "Обрати напій";
            this.btnSelectDrink.UseVisualStyleBackColor = true;
            this.btnSelectDrink.Click += new System.EventHandler(this.btnSelectDrink_Click);
            // 
            // btnPrepare
            // 
            this.btnPrepare.Location = new System.Drawing.Point(39, 288);
            this.btnPrepare.Name = "btnPrepare";
            this.btnPrepare.Size = new System.Drawing.Size(206, 37);
            this.btnPrepare.TabIndex = 1;
            this.btnPrepare.Text = "Завершити приготування";
            this.btnPrepare.UseVisualStyleBackColor = true;
            this.btnPrepare.Click += new System.EventHandler(this.btnPrepare_Click);
            // 
            // btnTakeDrink
            // 
            this.btnTakeDrink.Location = new System.Drawing.Point(39, 341);
            this.btnTakeDrink.Name = "btnTakeDrink";
            this.btnTakeDrink.Size = new System.Drawing.Size(206, 37);
            this.btnTakeDrink.TabIndex = 0;
            this.btnTakeDrink.Text = "Забрати напій";
            this.btnTakeDrink.UseVisualStyleBackColor = true;
            this.btnTakeDrink.Click += new System.EventHandler(this.btnTakeDrink_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(738, 427);
            this.Controls.Add(this.btnTakeDrink);
            this.Controls.Add(this.btnPrepare);
            this.Controls.Add(this.btnSelectDrink);
            this.Controls.Add(this.btnInsertCoin);
            this.Controls.Add(this.comboDrinks);
            this.Controls.Add(this.lblAction);
            this.Controls.Add(this.lblState);
            this.Name = "Form1";
            this.Text = "Кавовий автомат - State";
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}