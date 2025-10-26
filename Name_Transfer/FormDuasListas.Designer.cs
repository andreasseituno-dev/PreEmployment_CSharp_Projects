namespace Ivan_Parte
{
    partial class FormDuasListas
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
            this.lstLista1 = new System.Windows.Forms.ListBox();
            this.lstLista2 = new System.Windows.Forms.ListBox();
            this.btnAdicionar = new System.Windows.Forms.Button();
            this.btnAdicionarTodos = new System.Windows.Forms.Button();
            this.btnRemoverTodos = new System.Windows.Forms.Button();
            this.btnRemover = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lstLista1
            // 
            this.lstLista1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lstLista1.FormattingEnabled = true;
            this.lstLista1.ItemHeight = 15;
            this.lstLista1.Location = new System.Drawing.Point(40, 37);
            this.lstLista1.Name = "lstLista1";
            this.lstLista1.SelectionMode = System.Windows.Forms.SelectionMode.MultiSimple;
            this.lstLista1.Size = new System.Drawing.Size(246, 334);
            this.lstLista1.TabIndex = 0;
            // 
            // lstLista2
            // 
            this.lstLista2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lstLista2.FormattingEnabled = true;
            this.lstLista2.ItemHeight = 15;
            this.lstLista2.Location = new System.Drawing.Point(515, 37);
            this.lstLista2.Name = "lstLista2";
            this.lstLista2.SelectionMode = System.Windows.Forms.SelectionMode.MultiSimple;
            this.lstLista2.Size = new System.Drawing.Size(246, 334);
            this.lstLista2.TabIndex = 1;
            // 
            // btnAdicionar
            // 
            this.btnAdicionar.BackColor = System.Drawing.Color.SkyBlue;
            this.btnAdicionar.Font = new System.Drawing.Font("Verdana", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnAdicionar.Location = new System.Drawing.Point(343, 77);
            this.btnAdicionar.Name = "btnAdicionar";
            this.btnAdicionar.Size = new System.Drawing.Size(120, 46);
            this.btnAdicionar.TabIndex = 2;
            this.btnAdicionar.Text = ">";
            this.btnAdicionar.UseVisualStyleBackColor = false;
            this.btnAdicionar.Click += new System.EventHandler(this.btnAdicionar_Click);
            // 
            // btnAdicionarTodos
            // 
            this.btnAdicionarTodos.BackColor = System.Drawing.Color.SkyBlue;
            this.btnAdicionarTodos.Font = new System.Drawing.Font("Verdana", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnAdicionarTodos.Location = new System.Drawing.Point(343, 181);
            this.btnAdicionarTodos.Name = "btnAdicionarTodos";
            this.btnAdicionarTodos.Size = new System.Drawing.Size(120, 46);
            this.btnAdicionarTodos.TabIndex = 3;
            this.btnAdicionarTodos.Text = ">>";
            this.btnAdicionarTodos.UseVisualStyleBackColor = false;
            this.btnAdicionarTodos.Click += new System.EventHandler(this.btnAdicionarTodos_Click);
            // 
            // btnRemoverTodos
            // 
            this.btnRemoverTodos.BackColor = System.Drawing.Color.SkyBlue;
            this.btnRemoverTodos.Font = new System.Drawing.Font("Verdana", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnRemoverTodos.Location = new System.Drawing.Point(343, 233);
            this.btnRemoverTodos.Name = "btnRemoverTodos";
            this.btnRemoverTodos.Size = new System.Drawing.Size(120, 46);
            this.btnRemoverTodos.TabIndex = 4;
            this.btnRemoverTodos.Text = "<<";
            this.btnRemoverTodos.UseVisualStyleBackColor = false;
            this.btnRemoverTodos.Click += new System.EventHandler(this.btnRemoverTodos_Click);
            // 
            // btnRemover
            // 
            this.btnRemover.BackColor = System.Drawing.Color.SkyBlue;
            this.btnRemover.Font = new System.Drawing.Font("Verdana", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnRemover.Location = new System.Drawing.Point(343, 129);
            this.btnRemover.Name = "btnRemover";
            this.btnRemover.Size = new System.Drawing.Size(120, 46);
            this.btnRemover.TabIndex = 5;
            this.btnRemover.Text = "<";
            this.btnRemover.UseVisualStyleBackColor = false;
            this.btnRemover.Click += new System.EventHandler(this.btnRemover_Click);
            // 
            // FormDuasListas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnRemover);
            this.Controls.Add(this.btnRemoverTodos);
            this.Controls.Add(this.btnAdicionarTodos);
            this.Controls.Add(this.btnAdicionar);
            this.Controls.Add(this.lstLista2);
            this.Controls.Add(this.lstLista1);
            this.Name = "FormDuasListas";
            this.Text = "FormDuasListas";
            this.Load += new System.EventHandler(this.FormDuasListas_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private ListBox lstLista1;
        private ListBox lstLista2;
        private Button btnAdicionar;
        private Button btnAdicionarTodos;
        private Button btnRemoverTodos;
        private Button btnRemover;
    }
}