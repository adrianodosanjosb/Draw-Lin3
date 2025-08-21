namespace Draw_Lin3
{
    partial class Drawline
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.editor = new System.Windows.Forms.GroupBox();
            this.botaoCor = new System.Windows.Forms.Button();
            this.cor = new System.Windows.Forms.Label();
            this.espessura = new System.Windows.Forms.Label();
            this.botaoEspessura = new System.Windows.Forms.ComboBox();
            this.botaoBorracha = new System.Windows.Forms.Button();
            this.botaoSalvar = new System.Windows.Forms.Button();
            this.botaoLimpar = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.editor.SuspendLayout();
            this.SuspendLayout();
            // 
            // editor
            // 
            this.editor.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.editor.Controls.Add(this.botaoLimpar);
            this.editor.Controls.Add(this.botaoSalvar);
            this.editor.Controls.Add(this.botaoBorracha);
            this.editor.Controls.Add(this.botaoEspessura);
            this.editor.Controls.Add(this.espessura);
            this.editor.Controls.Add(this.cor);
            this.editor.Controls.Add(this.botaoCor);
            this.editor.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.editor.Location = new System.Drawing.Point(6, 8);
            this.editor.Name = "editor";
            this.editor.Size = new System.Drawing.Size(790, 54);
            this.editor.TabIndex = 0;
            this.editor.TabStop = false;
            this.editor.Text = "Editor";
            // 
            // botaoCor
            // 
            this.botaoCor.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.botaoCor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.botaoCor.Location = new System.Drawing.Point(49, 20);
            this.botaoCor.Name = "botaoCor";
            this.botaoCor.Size = new System.Drawing.Size(22, 23);
            this.botaoCor.TabIndex = 0;
            this.botaoCor.UseVisualStyleBackColor = false;
            this.botaoCor.Click += new System.EventHandler(this.botaoCor_Click);
            // 
            // cor
            // 
            this.cor.AutoSize = true;
            this.cor.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cor.Location = new System.Drawing.Point(12, 24);
            this.cor.Name = "cor";
            this.cor.Size = new System.Drawing.Size(37, 15);
            this.cor.TabIndex = 1;
            this.cor.Text = "COR:";
            // 
            // espessura
            // 
            this.espessura.AutoSize = true;
            this.espessura.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.espessura.Location = new System.Drawing.Point(115, 24);
            this.espessura.Name = "espessura";
            this.espessura.Size = new System.Drawing.Size(83, 15);
            this.espessura.TabIndex = 2;
            this.espessura.Text = "ESPESSURA:";
            this.espessura.Click += new System.EventHandler(this.label2_Click);
            // 
            // botaoEspessura
            // 
            this.botaoEspessura.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.botaoEspessura.FormattingEnabled = true;
            this.botaoEspessura.Location = new System.Drawing.Point(204, 21);
            this.botaoEspessura.Name = "botaoEspessura";
            this.botaoEspessura.Size = new System.Drawing.Size(40, 23);
            this.botaoEspessura.TabIndex = 3;
            // 
            // botaoBorracha
            // 
            this.botaoBorracha.BackColor = System.Drawing.SystemColors.Control;
            this.botaoBorracha.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.botaoBorracha.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.botaoBorracha.ForeColor = System.Drawing.SystemColors.ControlText;
            this.botaoBorracha.Location = new System.Drawing.Point(286, 20);
            this.botaoBorracha.Name = "botaoBorracha";
            this.botaoBorracha.Size = new System.Drawing.Size(63, 23);
            this.botaoBorracha.TabIndex = 7;
            this.botaoBorracha.Text = "Borracha";
            this.botaoBorracha.UseVisualStyleBackColor = false;
            // 
            // botaoSalvar
            // 
            this.botaoSalvar.BackColor = System.Drawing.SystemColors.Control;
            this.botaoSalvar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.botaoSalvar.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.botaoSalvar.ForeColor = System.Drawing.SystemColors.ControlText;
            this.botaoSalvar.Location = new System.Drawing.Point(703, 20);
            this.botaoSalvar.Name = "botaoSalvar";
            this.botaoSalvar.Size = new System.Drawing.Size(70, 23);
            this.botaoSalvar.TabIndex = 8;
            this.botaoSalvar.Text = "Salvar";
            this.botaoSalvar.UseVisualStyleBackColor = false;
            // 
            // botaoLimpar
            // 
            this.botaoLimpar.BackColor = System.Drawing.SystemColors.Control;
            this.botaoLimpar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.botaoLimpar.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.botaoLimpar.ForeColor = System.Drawing.SystemColors.ControlText;
            this.botaoLimpar.Location = new System.Drawing.Point(355, 20);
            this.botaoLimpar.Name = "botaoLimpar";
            this.botaoLimpar.Size = new System.Drawing.Size(63, 23);
            this.botaoLimpar.TabIndex = 9;
            this.botaoLimpar.Text = "Limpar";
            this.botaoLimpar.UseVisualStyleBackColor = false;
            this.botaoLimpar.Click += new System.EventHandler(this.botaoLimpar_Click);
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.panel1.Location = new System.Drawing.Point(7, 66);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(788, 383);
            this.panel1.TabIndex = 1;
            this.panel1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseDown);
            this.panel1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseMove);
            this.panel1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseUp);
            // 
            // Drawline
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(804, 452);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.editor);
            this.Name = "Drawline";
            this.ShowIcon = false;
            this.Text = "Draw Line";
            this.editor.ResumeLayout(false);
            this.editor.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox editor;
        private System.Windows.Forms.Label espessura;
        private System.Windows.Forms.Label cor;
        private System.Windows.Forms.Button botaoCor;
        private System.Windows.Forms.ComboBox botaoEspessura;
        private System.Windows.Forms.Button botaoLimpar;
        private System.Windows.Forms.Button botaoSalvar;
        private System.Windows.Forms.Button botaoBorracha;
        private System.Windows.Forms.Panel panel1;
    }
}

