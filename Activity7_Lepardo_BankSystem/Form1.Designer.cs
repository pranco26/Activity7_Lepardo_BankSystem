namespace Activity7_Lepardo_BankSystem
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
            txtamount = new TextBox();
            anotheracc = new Label();
            transfer = new RadioButton();
            submit = new Button();
            checkbal = new RadioButton();
            deposit = new RadioButton();
            withdraw = new RadioButton();
            bal = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // txtamount
            // 
            txtamount.Location = new Point(300, 80);
            txtamount.Name = "txtamount";
            txtamount.Size = new Size(237, 23);
            txtamount.TabIndex = 0;
            txtamount.TextChanged += amount_TextChanged;
            // 
            // anotheracc
            // 
            anotheracc.AutoSize = true;
            anotheracc.Location = new Point(300, 147);
            anotheracc.Name = "anotheracc";
            anotheracc.Size = new Size(98, 15);
            anotheracc.TabIndex = 1;
            anotheracc.Text = "Another Account";
            // 
            // transfer
            // 
            transfer.AutoSize = true;
            transfer.Location = new Point(300, 251);
            transfer.Name = "transfer";
            transfer.Size = new Size(74, 19);
            transfer.TabIndex = 2;
            transfer.TabStop = true;
            transfer.Text = "Tramsfer ";
            transfer.UseVisualStyleBackColor = true;
            // 
            // submit
            // 
            submit.Location = new Point(288, 289);
            submit.Name = "submit";
            submit.Size = new Size(147, 50);
            submit.TabIndex = 3;
            submit.Text = "Submit";
            submit.UseVisualStyleBackColor = true;
            submit.Click += submit_Click;
            // 
            // checkbal
            // 
            checkbal.AutoSize = true;
            checkbal.Location = new Point(300, 201);
            checkbal.Name = "checkbal";
            checkbal.Size = new Size(102, 19);
            checkbal.TabIndex = 2;
            checkbal.TabStop = true;
            checkbal.Text = "Check Balance";
            checkbal.UseVisualStyleBackColor = true;
            // 
            // deposit
            // 
            deposit.AutoSize = true;
            deposit.Location = new Point(300, 226);
            deposit.Name = "deposit";
            deposit.Size = new Size(65, 19);
            deposit.TabIndex = 2;
            deposit.TabStop = true;
            deposit.Text = "Deposit";
            deposit.UseVisualStyleBackColor = true;
            // 
            // withdraw
            // 
            withdraw.AutoSize = true;
            withdraw.Location = new Point(300, 176);
            withdraw.Name = "withdraw";
            withdraw.Size = new Size(76, 19);
            withdraw.TabIndex = 2;
            withdraw.TabStop = true;
            withdraw.Text = "Withdraw";
            withdraw.UseVisualStyleBackColor = true;
            // 
            // bal
            // 
            bal.AutoSize = true;
            bal.Location = new Point(300, 120);
            bal.Name = "bal";
            bal.Size = new Size(48, 15);
            bal.TabIndex = 1;
            bal.Text = "Balance";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(245, 83);
            label3.Name = "label3";
            label3.Size = new Size(51, 15);
            label3.TabIndex = 1;
            label3.Text = "Amount";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(submit);
            Controls.Add(deposit);
            Controls.Add(withdraw);
            Controls.Add(checkbal);
            Controls.Add(transfer);
            Controls.Add(label3);
            Controls.Add(bal);
            Controls.Add(anotheracc);
            Controls.Add(txtamount);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtamount;
        private Label anotheracc;
        private RadioButton transfer;
        private Button submit;
        private RadioButton checkbal;
        private RadioButton deposit;
        private RadioButton withdraw;
        private Label bal;
        private Label label3;
    }
}
