namespace WinformsPetLove
{
    partial class Form1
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
            this.lViewDados = new System.Windows.Forms.ListView();
            this.btnObterDados = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lViewDados
            // 
            this.lViewDados.HideSelection = false;
            this.lViewDados.Location = new System.Drawing.Point(155, 64);
            this.lViewDados.Name = "lViewDados";
            this.lViewDados.Size = new System.Drawing.Size(508, 247);
            this.lViewDados.TabIndex = 0;
            this.lViewDados.UseCompatibleStateImageBehavior = false;
            // 
            // btnObterDados
            // 
            this.btnObterDados.Location = new System.Drawing.Point(335, 346);
            this.btnObterDados.Name = "btnObterDados";
            this.btnObterDados.Size = new System.Drawing.Size(130, 23);
            this.btnObterDados.TabIndex = 1;
            this.btnObterDados.Text = "Extrair Dados";
            this.btnObterDados.UseVisualStyleBackColor = true;
            this.btnObterDados.Click += new System.EventHandler(this.btnObterDados_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnObterDados);
            this.Controls.Add(this.lViewDados);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListView lViewDados;
        private System.Windows.Forms.Button btnObterDados;
    }
}

