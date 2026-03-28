namespace Exercicio_RegistrodeVenda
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
            lbProduto = new Label();
            lbDescr = new Label();
            lbQuant = new Label();
            TxtProduto = new TextBox();
            txtDescr = new TextBox();
            txtQuant = new TextBox();
            txtValorUnit = new TextBox();
            txtValorTotal = new TextBox();
            txtDesconto = new TextBox();
            txtTotalLiquido = new TextBox();
            lbValorUnit = new Label();
            lbValorTotal = new Label();
            lbDesconto = new Label();
            lbTotalLiquido = new Label();
            btCalcular = new Button();
            btLimpar = new Button();
            SuspendLayout();
            // 
            // lbProduto
            // 
            lbProduto.AutoSize = true;
            lbProduto.Location = new Point(27, 20);
            lbProduto.Name = "lbProduto";
            lbProduto.Size = new Size(62, 20);
            lbProduto.TabIndex = 0;
            lbProduto.Text = "Produto";
            // 
            // lbDescr
            // 
            lbDescr.AutoSize = true;
            lbDescr.Enabled = false;
            lbDescr.Location = new Point(163, 20);
            lbDescr.Name = "lbDescr";
            lbDescr.Size = new Size(74, 20);
            lbDescr.TabIndex = 1;
            lbDescr.Text = "Descrição";
            // 
            // lbQuant
            // 
            lbQuant.AutoSize = true;
            lbQuant.Location = new Point(546, 20);
            lbQuant.Name = "lbQuant";
            lbQuant.Size = new Size(87, 20);
            lbQuant.TabIndex = 2;
            lbQuant.Text = "Quantidade";
            // 
            // TxtProduto
            // 
            TxtProduto.Location = new Point(27, 53);
            TxtProduto.Name = "TxtProduto";
            TxtProduto.Size = new Size(69, 27);
            TxtProduto.TabIndex = 3;
            TxtProduto.TextChanged += TxtProduto_TextChanged;
            // 
            // txtDescr
            // 
            txtDescr.Location = new Point(163, 53);
            txtDescr.Name = "txtDescr";
            txtDescr.Size = new Size(331, 27);
            txtDescr.TabIndex = 4;
            // 
            // txtQuant
            // 
            txtQuant.Location = new Point(546, 53);
            txtQuant.Name = "txtQuant";
            txtQuant.Size = new Size(125, 27);
            txtQuant.TabIndex = 5;
            // 
            // txtValorUnit
            // 
            txtValorUnit.Location = new Point(546, 125);
            txtValorUnit.Name = "txtValorUnit";
            txtValorUnit.Size = new Size(125, 27);
            txtValorUnit.TabIndex = 6;
            // 
            // txtValorTotal
            // 
            txtValorTotal.Location = new Point(546, 205);
            txtValorTotal.Name = "txtValorTotal";
            txtValorTotal.Size = new Size(125, 27);
            txtValorTotal.TabIndex = 7;
            // 
            // txtDesconto
            // 
            txtDesconto.Location = new Point(546, 278);
            txtDesconto.Name = "txtDesconto";
            txtDesconto.Size = new Size(125, 27);
            txtDesconto.TabIndex = 8;
            // 
            // txtTotalLiquido
            // 
            txtTotalLiquido.Location = new Point(546, 348);
            txtTotalLiquido.Name = "txtTotalLiquido";
            txtTotalLiquido.Size = new Size(125, 27);
            txtTotalLiquido.TabIndex = 9;
            // 
            // lbValorUnit
            // 
            lbValorUnit.AutoSize = true;
            lbValorUnit.Enabled = false;
            lbValorUnit.Location = new Point(546, 102);
            lbValorUnit.Name = "lbValorUnit";
            lbValorUnit.Size = new Size(100, 20);
            lbValorUnit.TabIndex = 10;
            lbValorUnit.Text = "Valor Unitario";
            // 
            // lbValorTotal
            // 
            lbValorTotal.AutoSize = true;
            lbValorTotal.Location = new Point(546, 173);
            lbValorTotal.Name = "lbValorTotal";
            lbValorTotal.Size = new Size(80, 20);
            lbValorTotal.TabIndex = 11;
            lbValorTotal.Text = "Valor Total";
            // 
            // lbDesconto
            // 
            lbDesconto.AutoSize = true;
            lbDesconto.Enabled = false;
            lbDesconto.Location = new Point(546, 244);
            lbDesconto.Name = "lbDesconto";
            lbDesconto.Size = new Size(88, 20);
            lbDesconto.TabIndex = 12;
            lbDesconto.Text = "% Desconto";
            // 
            // lbTotalLiquido
            // 
            lbTotalLiquido.AutoSize = true;
            lbTotalLiquido.Location = new Point(546, 325);
            lbTotalLiquido.Name = "lbTotalLiquido";
            lbTotalLiquido.Size = new Size(96, 20);
            lbTotalLiquido.TabIndex = 13;
            lbTotalLiquido.Text = "Total Liquido";
            // 
            // btCalcular
            // 
            btCalcular.Location = new Point(163, 186);
            btCalcular.Name = "btCalcular";
            btCalcular.Size = new Size(91, 46);
            btCalcular.TabIndex = 14;
            btCalcular.Text = "Calcular";
            btCalcular.UseVisualStyleBackColor = true;
            btCalcular.Click += btCalcular_Click;
            // 
            // btLimpar
            // 
            btLimpar.Location = new Point(342, 186);
            btLimpar.Name = "btLimpar";
            btLimpar.Size = new Size(96, 46);
            btLimpar.TabIndex = 15;
            btLimpar.Text = "Limpar";
            btLimpar.UseVisualStyleBackColor = true;
            btLimpar.Click += btLimpar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btLimpar);
            Controls.Add(btCalcular);
            Controls.Add(lbTotalLiquido);
            Controls.Add(lbDesconto);
            Controls.Add(lbValorTotal);
            Controls.Add(lbValorUnit);
            Controls.Add(txtTotalLiquido);
            Controls.Add(txtDesconto);
            Controls.Add(txtValorTotal);
            Controls.Add(txtValorUnit);
            Controls.Add(txtQuant);
            Controls.Add(txtDescr);
            Controls.Add(TxtProduto);
            Controls.Add(lbQuant);
            Controls.Add(lbDescr);
            Controls.Add(lbProduto);
            Name = "Form1";
            Text = "Controle de Vendas";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbProduto;
        private Label lbDescr;
        private Label lbQuant;
        private TextBox TxtProduto;
        private TextBox txtDescr;
        private TextBox txtQuant;
        private TextBox txtValorUnit;
        private TextBox txtValorTotal;
        private TextBox txtDesconto;
        private TextBox txtTotalLiquido;
        private Label lbValorUnit;
        private Label lbValorTotal;
        private Label lbDesconto;
        private Label lbTotalLiquido;
        private Button btCalcular;
        private Button btLimpar;
    }
}
