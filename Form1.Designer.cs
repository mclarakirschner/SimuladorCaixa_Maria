namespace WinFormsApp_Prova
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
            txbValor = new TextBox();
            txbNome = new TextBox();
            txbData = new TextBox();
            Crédito = new GroupBox();
            label4 = new Label();
            btnExportar = new Button();
            lblSaldo = new Label();
            label5 = new Label();
            btnDebito = new Button();
            btnCredito = new Button();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            Crédito.SuspendLayout();
            SuspendLayout();
            // 
            // txbValor
            // 
            txbValor.Location = new Point(6, 56);
            txbValor.Multiline = true;
            txbValor.Name = "txbValor";
            txbValor.Size = new Size(142, 23);
            txbValor.TabIndex = 0;
            // 
            // txbNome
            // 
            txbNome.Location = new Point(6, 136);
            txbNome.Name = "txbNome";
            txbNome.Size = new Size(142, 23);
            txbNome.TabIndex = 1;
            // 
            // txbData
            // 
            txbData.Location = new Point(6, 220);
            txbData.Name = "txbData";
            txbData.Size = new Size(142, 23);
            txbData.TabIndex = 2;
            // 
            // Crédito
            // 
            Crédito.Controls.Add(label4);
            Crédito.Controls.Add(btnExportar);
            Crédito.Controls.Add(lblSaldo);
            Crédito.Controls.Add(label5);
            Crédito.Controls.Add(btnDebito);
            Crédito.Controls.Add(btnCredito);
            Crédito.Controls.Add(label3);
            Crédito.Controls.Add(label2);
            Crédito.Controls.Add(label1);
            Crédito.Controls.Add(txbData);
            Crédito.Controls.Add(txbValor);
            Crédito.Controls.Add(txbNome);
            Crédito.Location = new Point(85, 55);
            Crédito.Name = "Crédito";
            Crédito.Size = new Size(521, 318);
            Crédito.TabIndex = 3;
            Crédito.TabStop = false;
            Crédito.Text = "Crédito e Débito";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(288, 38);
            label4.Name = "label4";
            label4.Size = new Size(71, 15);
            label4.TabIndex = 12;
            label4.Text = "Saldo atual :";
            // 
            // btnExportar
            // 
            btnExportar.Location = new Point(288, 198);
            btnExportar.Name = "btnExportar";
            btnExportar.Size = new Size(114, 23);
            btnExportar.TabIndex = 11;
            btnExportar.Text = "Exportar Extrato";
            btnExportar.UseVisualStyleBackColor = true;
            btnExportar.Click += btnExportar_Click;
            // 
            // lblSaldo
            // 
            lblSaldo.AutoSize = true;
            lblSaldo.Location = new Point(359, 38);
            lblSaldo.Name = "lblSaldo";
            lblSaldo.Size = new Size(0, 15);
            lblSaldo.TabIndex = 10;
            lblSaldo.Click += lblSaldo_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(318, 82);
            label5.Name = "label5";
            label5.Size = new Size(64, 15);
            label5.TabIndex = 9;
            label5.Text = "Salvar em :";
            // 
            // btnDebito
            // 
            btnDebito.Location = new Point(370, 110);
            btnDebito.Name = "btnDebito";
            btnDebito.Size = new Size(75, 23);
            btnDebito.TabIndex = 8;
            btnDebito.Text = "Débito";
            btnDebito.UseVisualStyleBackColor = true;
            btnDebito.Click += btnDebito_Click;
            // 
            // btnCredito
            // 
            btnCredito.Location = new Point(258, 110);
            btnCredito.Name = "btnCredito";
            btnCredito.Size = new Size(75, 23);
            btnCredito.TabIndex = 7;
            btnCredito.Text = "Crédito";
            btnCredito.UseVisualStyleBackColor = true;
            btnCredito.Click += btnCredito_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 202);
            label3.Name = "label3";
            label3.Size = new Size(31, 15);
            label3.TabIndex = 5;
            label3.Text = "Data";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 118);
            label2.Name = "label2";
            label2.Size = new Size(40, 15);
            label2.TabIndex = 4;
            label2.Text = "Nome";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 38);
            label1.Name = "label1";
            label1.Size = new Size(33, 15);
            label1.TabIndex = 3;
            label1.Text = "Valor";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Crédito);
            Name = "Form1";
            Text = "Form1";
            Crédito.ResumeLayout(false);
            Crédito.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox txbValor;
        private TextBox txbNome;
        private TextBox txbData;
        private GroupBox Crédito;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label lblSaldo;
        private Label label5;
        private Button btnDebito;
        private Button btnCredito;
        private Button btnExportar;
        private Label label4;
    }
}
