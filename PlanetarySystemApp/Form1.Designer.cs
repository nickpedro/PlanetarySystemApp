namespace PlanetarySystemApp
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.lblSelecionePlaneta = new System.Windows.Forms.Label();
            this.cmbBox = new System.Windows.Forms.ComboBox();
            this.lblNomedoPlaneta = new System.Windows.Forms.Label();
            this.txtNome = new System.Windows.Forms.TextBox();
            this.lblTemLua = new System.Windows.Forms.Label();
            this.lblQntLuas = new System.Windows.Forms.Label();
            this.lblElementos = new System.Windows.Forms.Label();
            this.numLuas = new System.Windows.Forms.NumericUpDown();
            this.chkTemLuas = new System.Windows.Forms.CheckBox();
            this.txtElementos = new System.Windows.Forms.TextBox();
            this.lblDescricao = new System.Windows.Forms.Label();
            this.txtDescricao = new System.Windows.Forms.TextBox();
            this.picPlaneta = new System.Windows.Forms.PictureBox();
            this.dgvPlanetas = new System.Windows.Forms.DataGridView();
            this.btnSalvar = new System.Windows.Forms.Button();
            this.btnAtualizar = new System.Windows.Forms.Button();
            this.btnExcluir = new System.Windows.Forms.Button();
            this.btnListar = new System.Windows.Forms.Button();
            this.btnAtualizarImagem = new System.Windows.Forms.Button();
            this.lblApod = new System.Windows.Forms.Label();
            this.txtApodDescricao = new System.Windows.Forms.TextBox();
            this.btnCarregarApod = new System.Windows.Forms.Button();
            this.picApod = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.numLuas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPlaneta)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPlanetas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picApod)).BeginInit();
            this.SuspendLayout();
            // 
            // lblSelecionePlaneta
            // 
            this.lblSelecionePlaneta.AutoSize = true;
            this.lblSelecionePlaneta.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelecionePlaneta.Location = new System.Drawing.Point(13, 20);
            this.lblSelecionePlaneta.Name = "lblSelecionePlaneta";
            this.lblSelecionePlaneta.Size = new System.Drawing.Size(131, 19);
            this.lblSelecionePlaneta.TabIndex = 0;
            this.lblSelecionePlaneta.Text = "Selecione o Planeta:";
            // 
            // cmbBox
            // 
            this.cmbBox.FormattingEnabled = true;
            this.cmbBox.Location = new System.Drawing.Point(150, 20);
            this.cmbBox.Name = "cmbBox";
            this.cmbBox.Size = new System.Drawing.Size(197, 21);
            this.cmbBox.TabIndex = 1;
            this.cmbBox.SelectedIndexChanged += new System.EventHandler(this.cmbPlanetas_SelectedIndexChanged);
            // 
            // lblNomedoPlaneta
            // 
            this.lblNomedoPlaneta.AutoSize = true;
            this.lblNomedoPlaneta.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNomedoPlaneta.Location = new System.Drawing.Point(12, 86);
            this.lblNomedoPlaneta.Name = "lblNomedoPlaneta";
            this.lblNomedoPlaneta.Size = new System.Drawing.Size(119, 19);
            this.lblNomedoPlaneta.TabIndex = 2;
            this.lblNomedoPlaneta.Text = "Nome do Planeta:";
            // 
            // txtNome
            // 
            this.txtNome.Location = new System.Drawing.Point(137, 85);
            this.txtNome.Name = "txtNome";
            this.txtNome.Size = new System.Drawing.Size(210, 20);
            this.txtNome.TabIndex = 3;
            // 
            // lblTemLua
            // 
            this.lblTemLua.AutoSize = true;
            this.lblTemLua.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTemLua.Location = new System.Drawing.Point(12, 142);
            this.lblTemLua.Name = "lblTemLua";
            this.lblTemLua.Size = new System.Drawing.Size(70, 19);
            this.lblTemLua.TabIndex = 4;
            this.lblTemLua.Text = "Tem Luas:";
            // 
            // lblQntLuas
            // 
            this.lblQntLuas.AutoSize = true;
            this.lblQntLuas.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQntLuas.Location = new System.Drawing.Point(13, 192);
            this.lblQntLuas.Name = "lblQntLuas";
            this.lblQntLuas.Size = new System.Drawing.Size(135, 19);
            this.lblQntLuas.TabIndex = 6;
            this.lblQntLuas.Text = "Quantidade de Luas:";
            // 
            // lblElementos
            // 
            this.lblElementos.AutoSize = true;
            this.lblElementos.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblElementos.Location = new System.Drawing.Point(13, 245);
            this.lblElementos.Name = "lblElementos";
            this.lblElementos.Size = new System.Drawing.Size(75, 19);
            this.lblElementos.TabIndex = 8;
            this.lblElementos.Text = "Elementos:";
            // 
            // numLuas
            // 
            this.numLuas.Location = new System.Drawing.Point(154, 194);
            this.numLuas.Maximum = new decimal(new int[] {
            300,
            0,
            0,
            0});
            this.numLuas.Name = "numLuas";
            this.numLuas.Size = new System.Drawing.Size(120, 20);
            this.numLuas.TabIndex = 9;
            // 
            // chkTemLuas
            // 
            this.chkTemLuas.AutoSize = true;
            this.chkTemLuas.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkTemLuas.Location = new System.Drawing.Point(88, 142);
            this.chkTemLuas.Name = "chkTemLuas";
            this.chkTemLuas.Size = new System.Drawing.Size(105, 23);
            this.chkTemLuas.TabIndex = 10;
            this.chkTemLuas.Text = "Possui Luas?";
            this.chkTemLuas.UseVisualStyleBackColor = true;
            // 
            // txtElementos
            // 
            this.txtElementos.Location = new System.Drawing.Point(87, 246);
            this.txtElementos.Multiline = true;
            this.txtElementos.Name = "txtElementos";
            this.txtElementos.Size = new System.Drawing.Size(260, 89);
            this.txtElementos.TabIndex = 11;
            this.txtElementos.TextChanged += new System.EventHandler(this.txtElementos_TextChanged);
            // 
            // lblDescricao
            // 
            this.lblDescricao.AutoSize = true;
            this.lblDescricao.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescricao.Location = new System.Drawing.Point(13, 340);
            this.lblDescricao.Name = "lblDescricao";
            this.lblDescricao.Size = new System.Drawing.Size(72, 19);
            this.lblDescricao.TabIndex = 12;
            this.lblDescricao.Text = "Descrição:";
            // 
            // txtDescricao
            // 
            this.txtDescricao.Location = new System.Drawing.Point(87, 341);
            this.txtDescricao.Multiline = true;
            this.txtDescricao.Name = "txtDescricao";
            this.txtDescricao.Size = new System.Drawing.Size(260, 49);
            this.txtDescricao.TabIndex = 13;
            // 
            // picPlaneta
            // 
            this.picPlaneta.Location = new System.Drawing.Point(353, 13);
            this.picPlaneta.Name = "picPlaneta";
            this.picPlaneta.Size = new System.Drawing.Size(357, 251);
            this.picPlaneta.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPlaneta.TabIndex = 14;
            this.picPlaneta.TabStop = false;
            // 
            // dgvPlanetas
            // 
            this.dgvPlanetas.BackgroundColor = System.Drawing.Color.LightSteelBlue;
            this.dgvPlanetas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPlanetas.Location = new System.Drawing.Point(16, 599);
            this.dgvPlanetas.Name = "dgvPlanetas";
            this.dgvPlanetas.Size = new System.Drawing.Size(694, 301);
            this.dgvPlanetas.TabIndex = 15;
            this.dgvPlanetas.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPlanetas_CellContentClick);
            // 
            // btnSalvar
            // 
            this.btnSalvar.BackColor = System.Drawing.Color.Chartreuse;
            this.btnSalvar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalvar.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalvar.ForeColor = System.Drawing.Color.Black;
            this.btnSalvar.Location = new System.Drawing.Point(16, 928);
            this.btnSalvar.Name = "btnSalvar";
            this.btnSalvar.Size = new System.Drawing.Size(129, 50);
            this.btnSalvar.TabIndex = 16;
            this.btnSalvar.Text = "Salvar";
            this.btnSalvar.UseVisualStyleBackColor = false;
            this.btnSalvar.Click += new System.EventHandler(this.btnSalvar_Click);
            // 
            // btnAtualizar
            // 
            this.btnAtualizar.BackColor = System.Drawing.Color.LightSkyBlue;
            this.btnAtualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAtualizar.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAtualizar.Location = new System.Drawing.Point(157, 928);
            this.btnAtualizar.Name = "btnAtualizar";
            this.btnAtualizar.Size = new System.Drawing.Size(129, 50);
            this.btnAtualizar.TabIndex = 17;
            this.btnAtualizar.Text = "Atualizar";
            this.btnAtualizar.UseVisualStyleBackColor = false;
            this.btnAtualizar.Click += new System.EventHandler(this.btnAtualizar_Click);
            // 
            // btnExcluir
            // 
            this.btnExcluir.BackColor = System.Drawing.Color.RosyBrown;
            this.btnExcluir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExcluir.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExcluir.Location = new System.Drawing.Point(298, 928);
            this.btnExcluir.Name = "btnExcluir";
            this.btnExcluir.Size = new System.Drawing.Size(129, 50);
            this.btnExcluir.TabIndex = 18;
            this.btnExcluir.Text = "Excluir";
            this.btnExcluir.UseVisualStyleBackColor = false;
            this.btnExcluir.Click += new System.EventHandler(this.btnExcluir_Click);
            // 
            // btnListar
            // 
            this.btnListar.BackColor = System.Drawing.Color.Gainsboro;
            this.btnListar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnListar.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnListar.Location = new System.Drawing.Point(439, 928);
            this.btnListar.Name = "btnListar";
            this.btnListar.Size = new System.Drawing.Size(129, 50);
            this.btnListar.TabIndex = 19;
            this.btnListar.Text = "Listar";
            this.btnListar.UseVisualStyleBackColor = false;
            this.btnListar.Click += new System.EventHandler(this.btnListar_Click);
            // 
            // btnAtualizarImagem
            // 
            this.btnAtualizarImagem.BackColor = System.Drawing.Color.MediumPurple;
            this.btnAtualizarImagem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAtualizarImagem.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAtualizarImagem.Location = new System.Drawing.Point(580, 928);
            this.btnAtualizarImagem.Name = "btnAtualizarImagem";
            this.btnAtualizarImagem.Size = new System.Drawing.Size(129, 50);
            this.btnAtualizarImagem.TabIndex = 20;
            this.btnAtualizarImagem.Text = "Atualizar Imagem";
            this.btnAtualizarImagem.UseVisualStyleBackColor = false;
            this.btnAtualizarImagem.Click += new System.EventHandler(this.btnAtualizarImagem_Click);
            // 
            // lblApod
            // 
            this.lblApod.AutoSize = true;
            this.lblApod.Location = new System.Drawing.Point(14, 421);
            this.lblApod.Name = "lblApod";
            this.lblApod.Size = new System.Drawing.Size(67, 13);
            this.lblApod.TabIndex = 21;
            this.lblApod.Text = "NASA Apod:";
            // 
            // txtApodDescricao
            // 
            this.txtApodDescricao.Location = new System.Drawing.Point(87, 408);
            this.txtApodDescricao.Multiline = true;
            this.txtApodDescricao.Name = "txtApodDescricao";
            this.txtApodDescricao.ReadOnly = true;
            this.txtApodDescricao.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtApodDescricao.Size = new System.Drawing.Size(260, 185);
            this.txtApodDescricao.TabIndex = 22;
            // 
            // btnCarregarApod
            // 
            this.btnCarregarApod.BackColor = System.Drawing.Color.DarkKhaki;
            this.btnCarregarApod.Location = new System.Drawing.Point(471, 541);
            this.btnCarregarApod.Name = "btnCarregarApod";
            this.btnCarregarApod.Size = new System.Drawing.Size(130, 52);
            this.btnCarregarApod.TabIndex = 23;
            this.btnCarregarApod.Text = "Carregar APOD";
            this.btnCarregarApod.UseVisualStyleBackColor = false;
            this.btnCarregarApod.Click += new System.EventHandler(this.btnCarregarApod_Click);
            // 
            // picApod
            // 
            this.picApod.Location = new System.Drawing.Point(353, 284);
            this.picApod.Name = "picApod";
            this.picApod.Size = new System.Drawing.Size(357, 251);
            this.picApod.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picApod.TabIndex = 24;
            this.picApod.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.ClientSize = new System.Drawing.Size(733, 995);
            this.Controls.Add(this.picApod);
            this.Controls.Add(this.btnCarregarApod);
            this.Controls.Add(this.txtApodDescricao);
            this.Controls.Add(this.lblApod);
            this.Controls.Add(this.btnAtualizarImagem);
            this.Controls.Add(this.btnListar);
            this.Controls.Add(this.btnExcluir);
            this.Controls.Add(this.btnAtualizar);
            this.Controls.Add(this.btnSalvar);
            this.Controls.Add(this.dgvPlanetas);
            this.Controls.Add(this.picPlaneta);
            this.Controls.Add(this.txtDescricao);
            this.Controls.Add(this.lblDescricao);
            this.Controls.Add(this.txtElementos);
            this.Controls.Add(this.chkTemLuas);
            this.Controls.Add(this.numLuas);
            this.Controls.Add(this.lblElementos);
            this.Controls.Add(this.lblQntLuas);
            this.Controls.Add(this.lblTemLua);
            this.Controls.Add(this.txtNome);
            this.Controls.Add(this.lblNomedoPlaneta);
            this.Controls.Add(this.cmbBox);
            this.Controls.Add(this.lblSelecionePlaneta);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PlanetarySystemApp";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numLuas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPlaneta)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPlanetas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picApod)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblSelecionePlaneta;
        private System.Windows.Forms.ComboBox cmbBox;
        private System.Windows.Forms.Label lblNomedoPlaneta;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.Label lblTemLua;
        private System.Windows.Forms.Label lblQntLuas;
        private System.Windows.Forms.Label lblElementos;
        private System.Windows.Forms.NumericUpDown numLuas;
        private System.Windows.Forms.CheckBox chkTemLuas;
        private System.Windows.Forms.TextBox txtElementos;
        private System.Windows.Forms.Label lblDescricao;
        private System.Windows.Forms.TextBox txtDescricao;
        private System.Windows.Forms.PictureBox picPlaneta;
        private System.Windows.Forms.DataGridView dgvPlanetas;
        private System.Windows.Forms.Button btnSalvar;
        private System.Windows.Forms.Button btnAtualizar;
        private System.Windows.Forms.Button btnExcluir;
        private System.Windows.Forms.Button btnListar;
        private System.Windows.Forms.Button btnAtualizarImagem;
        private System.Windows.Forms.Label lblApod;
        private System.Windows.Forms.TextBox txtApodDescricao;
        private System.Windows.Forms.Button btnCarregarApod;
        private System.Windows.Forms.PictureBox picApod;
    }
}

