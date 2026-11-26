namespace CinemaApp.Cadastros
{
    partial class CadastroIngresso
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
            txtId = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtDocumento = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtDataCompra = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtValorTotal = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            cboFormaPagamento = new ReaLTaiizor.Controls.MaterialComboBox();
            lblDadosSessao = new ReaLTaiizor.Controls.MaterialLabel();
            cboFilme = new ReaLTaiizor.Controls.MaterialComboBox();
            cboSessao = new ReaLTaiizor.Controls.MaterialComboBox();
            txtClassificacao = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtDataFilme = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtQuantidade = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            btnRemover = new ReaLTaiizor.Controls.MaterialButton();
            btnAdicionar = new ReaLTaiizor.Controls.MaterialButton();
            dataGridViewIngressos = new DataGridView();
            tabPageCadastro.SuspendLayout();
            tabControlCadastro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewIngressos).BeginInit();
            SuspendLayout();
            // 
            // tabPageCadastro
            // 
            tabPageCadastro.Controls.Add(dataGridViewIngressos);
            tabPageCadastro.Controls.Add(btnAdicionar);
            tabPageCadastro.Controls.Add(btnRemover);
            tabPageCadastro.Controls.Add(txtQuantidade);
            tabPageCadastro.Controls.Add(txtDataFilme);
            tabPageCadastro.Controls.Add(txtClassificacao);
            tabPageCadastro.Controls.Add(cboSessao);
            tabPageCadastro.Controls.Add(cboFilme);
            tabPageCadastro.Controls.Add(lblDadosSessao);
            tabPageCadastro.Controls.Add(cboFormaPagamento);
            tabPageCadastro.Controls.Add(txtValorTotal);
            tabPageCadastro.Controls.Add(txtDataCompra);
            tabPageCadastro.Controls.Add(txtDocumento);
            tabPageCadastro.Controls.Add(txtId);
            tabPageCadastro.Location = new Point(4, 29);
            tabPageCadastro.Size = new Size(802, 662);
            tabPageCadastro.Click += tabPageCadastro_Click;
            tabPageCadastro.Controls.SetChildIndex(btnCancelar, 0);
            tabPageCadastro.Controls.SetChildIndex(btnSalvar, 0);
            tabPageCadastro.Controls.SetChildIndex(txtId, 0);
            tabPageCadastro.Controls.SetChildIndex(txtDocumento, 0);
            tabPageCadastro.Controls.SetChildIndex(txtDataCompra, 0);
            tabPageCadastro.Controls.SetChildIndex(txtValorTotal, 0);
            tabPageCadastro.Controls.SetChildIndex(cboFormaPagamento, 0);
            tabPageCadastro.Controls.SetChildIndex(lblDadosSessao, 0);
            tabPageCadastro.Controls.SetChildIndex(cboFilme, 0);
            tabPageCadastro.Controls.SetChildIndex(cboSessao, 0);
            tabPageCadastro.Controls.SetChildIndex(txtClassificacao, 0);
            tabPageCadastro.Controls.SetChildIndex(txtDataFilme, 0);
            tabPageCadastro.Controls.SetChildIndex(txtQuantidade, 0);
            tabPageCadastro.Controls.SetChildIndex(btnRemover, 0);
            tabPageCadastro.Controls.SetChildIndex(btnAdicionar, 0);
            tabPageCadastro.Controls.SetChildIndex(dataGridViewIngressos, 0);
            // 
            // tabControlCadastro
            // 
            tabControlCadastro.Size = new Size(810, 695);
            // 
            // btnSalvar
            // 
            btnSalvar.Location = new Point(704, 605);
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(583, 605);
            // 
            // txtId
            // 
            txtId.AnimateReadOnly = false;
            txtId.AutoCompleteMode = AutoCompleteMode.None;
            txtId.AutoCompleteSource = AutoCompleteSource.None;
            txtId.BackgroundImageLayout = ImageLayout.None;
            txtId.CharacterCasing = CharacterCasing.Normal;
            txtId.Depth = 0;
            txtId.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtId.HideSelection = true;
            txtId.Hint = "Id";
            txtId.LeadingIcon = null;
            txtId.Location = new Point(15, 22);
            txtId.Margin = new Padding(3, 4, 3, 4);
            txtId.MaxLength = 32767;
            txtId.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtId.Name = "txtId";
            txtId.PasswordChar = '\0';
            txtId.PrefixSuffixText = null;
            txtId.ReadOnly = false;
            txtId.RightToLeft = RightToLeft.No;
            txtId.SelectedText = "";
            txtId.SelectionLength = 0;
            txtId.SelectionStart = 0;
            txtId.ShortcutsEnabled = true;
            txtId.Size = new Size(89, 60);
            txtId.TabIndex = 3;
            txtId.TabStop = false;
            txtId.TextAlign = HorizontalAlignment.Left;
            txtId.TrailingIcon = null;
            txtId.UseSystemPasswordChar = false;
            // 
            // txtDocumento
            // 
            txtDocumento.AnimateReadOnly = false;
            txtDocumento.AutoCompleteMode = AutoCompleteMode.None;
            txtDocumento.AutoCompleteSource = AutoCompleteSource.None;
            txtDocumento.BackgroundImageLayout = ImageLayout.None;
            txtDocumento.CharacterCasing = CharacterCasing.Normal;
            txtDocumento.Depth = 0;
            txtDocumento.Font = new Font("Microsoft Sans Serif", 20F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtDocumento.HideSelection = true;
            txtDocumento.Hint = "CPF ou RG";
            txtDocumento.LeadingIcon = null;
            txtDocumento.Location = new Point(145, 22);
            txtDocumento.MaxLength = 32767;
            txtDocumento.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtDocumento.Name = "txtDocumento";
            txtDocumento.PasswordChar = '\0';
            txtDocumento.PrefixSuffixText = null;
            txtDocumento.ReadOnly = false;
            txtDocumento.RightToLeft = RightToLeft.No;
            txtDocumento.SelectedText = "";
            txtDocumento.SelectionLength = 0;
            txtDocumento.SelectionStart = 0;
            txtDocumento.ShortcutsEnabled = true;
            txtDocumento.Size = new Size(312, 60);
            txtDocumento.TabIndex = 4;
            txtDocumento.TabStop = false;
            txtDocumento.TextAlign = HorizontalAlignment.Left;
            txtDocumento.TrailingIcon = null;
            txtDocumento.UseSystemPasswordChar = false;
            // 
            // txtDataCompra
            // 
            txtDataCompra.AnimateReadOnly = false;
            txtDataCompra.AutoCompleteMode = AutoCompleteMode.None;
            txtDataCompra.AutoCompleteSource = AutoCompleteSource.None;
            txtDataCompra.BackgroundImageLayout = ImageLayout.None;
            txtDataCompra.CharacterCasing = CharacterCasing.Normal;
            txtDataCompra.Depth = 0;
            txtDataCompra.Font = new Font("Microsoft Sans Serif", 20F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtDataCompra.HideSelection = true;
            txtDataCompra.Hint = "Data/Hora Compra";
            txtDataCompra.LeadingIcon = null;
            txtDataCompra.Location = new Point(483, 22);
            txtDataCompra.MaxLength = 32767;
            txtDataCompra.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtDataCompra.Name = "txtDataCompra";
            txtDataCompra.PasswordChar = '\0';
            txtDataCompra.PrefixSuffixText = null;
            txtDataCompra.ReadOnly = false;
            txtDataCompra.RightToLeft = RightToLeft.No;
            txtDataCompra.SelectedText = "";
            txtDataCompra.SelectionLength = 0;
            txtDataCompra.SelectionStart = 0;
            txtDataCompra.ShortcutsEnabled = true;
            txtDataCompra.Size = new Size(312, 60);
            txtDataCompra.TabIndex = 5;
            txtDataCompra.TabStop = false;
            txtDataCompra.TextAlign = HorizontalAlignment.Left;
            txtDataCompra.TrailingIcon = null;
            txtDataCompra.UseSystemPasswordChar = false;
            // 
            // txtValorTotal
            // 
            txtValorTotal.AnimateReadOnly = false;
            txtValorTotal.AutoCompleteMode = AutoCompleteMode.None;
            txtValorTotal.AutoCompleteSource = AutoCompleteSource.None;
            txtValorTotal.BackgroundImageLayout = ImageLayout.None;
            txtValorTotal.CharacterCasing = CharacterCasing.Normal;
            txtValorTotal.Depth = 0;
            txtValorTotal.Font = new Font("Microsoft Sans Serif", 20F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtValorTotal.HideSelection = true;
            txtValorTotal.Hint = "Valor Total";
            txtValorTotal.LeadingIcon = null;
            txtValorTotal.Location = new Point(483, 98);
            txtValorTotal.MaxLength = 32767;
            txtValorTotal.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtValorTotal.Name = "txtValorTotal";
            txtValorTotal.PasswordChar = '\0';
            txtValorTotal.PrefixSuffixText = null;
            txtValorTotal.ReadOnly = false;
            txtValorTotal.RightToLeft = RightToLeft.No;
            txtValorTotal.SelectedText = "";
            txtValorTotal.SelectionLength = 0;
            txtValorTotal.SelectionStart = 0;
            txtValorTotal.ShortcutsEnabled = true;
            txtValorTotal.Size = new Size(312, 60);
            txtValorTotal.TabIndex = 6;
            txtValorTotal.TabStop = false;
            txtValorTotal.TextAlign = HorizontalAlignment.Left;
            txtValorTotal.TrailingIcon = null;
            txtValorTotal.UseSystemPasswordChar = false;
            // 
            // cboFormaPagamento
            // 
            cboFormaPagamento.AutoResize = false;
            cboFormaPagamento.BackColor = Color.FromArgb(255, 255, 255);
            cboFormaPagamento.Depth = 0;
            cboFormaPagamento.DrawMode = DrawMode.OwnerDrawVariable;
            cboFormaPagamento.DropDownHeight = 218;
            cboFormaPagamento.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFormaPagamento.DropDownWidth = 121;
            cboFormaPagamento.Font = new Font("Microsoft Sans Serif", 17.5F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboFormaPagamento.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboFormaPagamento.FormattingEnabled = true;
            cboFormaPagamento.Hint = "Forma de Pagamento";
            cboFormaPagamento.IntegralHeight = false;
            cboFormaPagamento.ItemHeight = 54;
            cboFormaPagamento.Items.AddRange(new object[] { "Dinheiro", "Débito", "Crédito" });
            cboFormaPagamento.Location = new Point(15, 98);
            cboFormaPagamento.MaxDropDownItems = 4;
            cboFormaPagamento.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboFormaPagamento.Name = "cboFormaPagamento";
            cboFormaPagamento.Size = new Size(442, 60);
            cboFormaPagamento.StartIndex = 0;
            cboFormaPagamento.TabIndex = 7;
            // 
            // lblDadosSessao
            // 
            lblDadosSessao.AutoSize = true;
            lblDadosSessao.Depth = 0;
            lblDadosSessao.Font = new Font("Roboto", 17.5F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblDadosSessao.Location = new Point(15, 178);
            lblDadosSessao.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblDadosSessao.Name = "lblDadosSessao";
            lblDadosSessao.Size = new Size(204, 24);
            lblDadosSessao.TabIndex = 8;
            lblDadosSessao.Text = "..:: Dados da Sessão ::..";
            // 
            // cboFilme
            // 
            cboFilme.AutoResize = false;
            cboFilme.BackColor = Color.FromArgb(255, 255, 255);
            cboFilme.Depth = 0;
            cboFilme.DrawMode = DrawMode.OwnerDrawVariable;
            cboFilme.DropDownHeight = 218;
            cboFilme.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilme.DropDownWidth = 121;
            cboFilme.Font = new Font("Microsoft Sans Serif", 17.5F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboFilme.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboFilme.FormattingEnabled = true;
            cboFilme.Hint = "Filme";
            cboFilme.IntegralHeight = false;
            cboFilme.ItemHeight = 54;
            cboFilme.Location = new Point(15, 217);
            cboFilme.MaxDropDownItems = 4;
            cboFilme.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboFilme.Name = "cboFilme";
            cboFilme.Size = new Size(442, 60);
            cboFilme.StartIndex = 0;
            cboFilme.TabIndex = 9;
            // 
            // cboSessao
            // 
            cboSessao.AutoResize = false;
            cboSessao.BackColor = Color.FromArgb(255, 255, 255);
            cboSessao.Depth = 0;
            cboSessao.DrawMode = DrawMode.OwnerDrawVariable;
            cboSessao.DropDownHeight = 218;
            cboSessao.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSessao.DropDownWidth = 121;
            cboSessao.Font = new Font("Microsoft Sans Serif", 17.5F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboSessao.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboSessao.FormattingEnabled = true;
            cboSessao.Hint = "Sessão";
            cboSessao.IntegralHeight = false;
            cboSessao.ItemHeight = 54;
            cboSessao.Location = new Point(15, 283);
            cboSessao.MaxDropDownItems = 4;
            cboSessao.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboSessao.Name = "cboSessao";
            cboSessao.Size = new Size(442, 60);
            cboSessao.StartIndex = 0;
            cboSessao.TabIndex = 10;
            // 
            // txtClassificacao
            // 
            txtClassificacao.AnimateReadOnly = false;
            txtClassificacao.AutoCompleteMode = AutoCompleteMode.None;
            txtClassificacao.AutoCompleteSource = AutoCompleteSource.None;
            txtClassificacao.BackgroundImageLayout = ImageLayout.None;
            txtClassificacao.CharacterCasing = CharacterCasing.Normal;
            txtClassificacao.Depth = 0;
            txtClassificacao.Font = new Font("Microsoft Sans Serif", 20F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtClassificacao.HideSelection = true;
            txtClassificacao.Hint = "Classificação";
            txtClassificacao.LeadingIcon = null;
            txtClassificacao.Location = new Point(483, 217);
            txtClassificacao.MaxLength = 32767;
            txtClassificacao.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtClassificacao.Name = "txtClassificacao";
            txtClassificacao.PasswordChar = '\0';
            txtClassificacao.PrefixSuffixText = null;
            txtClassificacao.ReadOnly = false;
            txtClassificacao.RightToLeft = RightToLeft.No;
            txtClassificacao.SelectedText = "";
            txtClassificacao.SelectionLength = 0;
            txtClassificacao.SelectionStart = 0;
            txtClassificacao.ShortcutsEnabled = true;
            txtClassificacao.Size = new Size(312, 60);
            txtClassificacao.TabIndex = 11;
            txtClassificacao.TabStop = false;
            txtClassificacao.TextAlign = HorizontalAlignment.Left;
            txtClassificacao.TrailingIcon = null;
            txtClassificacao.UseSystemPasswordChar = false;
            // 
            // txtDataFilme
            // 
            txtDataFilme.AnimateReadOnly = false;
            txtDataFilme.AutoCompleteMode = AutoCompleteMode.None;
            txtDataFilme.AutoCompleteSource = AutoCompleteSource.None;
            txtDataFilme.BackgroundImageLayout = ImageLayout.None;
            txtDataFilme.CharacterCasing = CharacterCasing.Normal;
            txtDataFilme.Depth = 0;
            txtDataFilme.Font = new Font("Microsoft Sans Serif", 20F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtDataFilme.HideSelection = true;
            txtDataFilme.Hint = "Data/Hora Sessão";
            txtDataFilme.LeadingIcon = null;
            txtDataFilme.Location = new Point(483, 283);
            txtDataFilme.MaxLength = 32767;
            txtDataFilme.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtDataFilme.Name = "txtDataFilme";
            txtDataFilme.PasswordChar = '\0';
            txtDataFilme.PrefixSuffixText = null;
            txtDataFilme.ReadOnly = false;
            txtDataFilme.RightToLeft = RightToLeft.No;
            txtDataFilme.SelectedText = "";
            txtDataFilme.SelectionLength = 0;
            txtDataFilme.SelectionStart = 0;
            txtDataFilme.ShortcutsEnabled = true;
            txtDataFilme.Size = new Size(312, 60);
            txtDataFilme.TabIndex = 12;
            txtDataFilme.TabStop = false;
            txtDataFilme.TextAlign = HorizontalAlignment.Left;
            txtDataFilme.TrailingIcon = null;
            txtDataFilme.UseSystemPasswordChar = false;
            // 
            // txtQuantidade
            // 
            txtQuantidade.AnimateReadOnly = false;
            txtQuantidade.AutoCompleteMode = AutoCompleteMode.None;
            txtQuantidade.AutoCompleteSource = AutoCompleteSource.None;
            txtQuantidade.BackgroundImageLayout = ImageLayout.None;
            txtQuantidade.CharacterCasing = CharacterCasing.Normal;
            txtQuantidade.Depth = 0;
            txtQuantidade.Font = new Font("Microsoft Sans Serif", 20F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtQuantidade.HideSelection = true;
            txtQuantidade.Hint = "Quantidade de ingressos";
            txtQuantidade.LeadingIcon = null;
            txtQuantidade.Location = new Point(15, 349);
            txtQuantidade.MaxLength = 32767;
            txtQuantidade.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtQuantidade.Name = "txtQuantidade";
            txtQuantidade.PasswordChar = '\0';
            txtQuantidade.PrefixSuffixText = null;
            txtQuantidade.ReadOnly = false;
            txtQuantidade.RightToLeft = RightToLeft.No;
            txtQuantidade.SelectedText = "";
            txtQuantidade.SelectionLength = 0;
            txtQuantidade.SelectionStart = 0;
            txtQuantidade.ShortcutsEnabled = true;
            txtQuantidade.Size = new Size(312, 60);
            txtQuantidade.TabIndex = 13;
            txtQuantidade.TabStop = false;
            txtQuantidade.TextAlign = HorizontalAlignment.Left;
            txtQuantidade.TrailingIcon = null;
            txtQuantidade.UseSystemPasswordChar = false;
            // 
            // btnRemover
            // 
            btnRemover.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnRemover.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnRemover.Depth = 0;
            btnRemover.HighEmphasis = true;
            btnRemover.Icon = null;
            btnRemover.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnRemover.Location = new Point(352, 364);
            btnRemover.Margin = new Padding(4, 6, 4, 6);
            btnRemover.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnRemover.Name = "btnRemover";
            btnRemover.NoAccentTextColor = Color.Empty;
            btnRemover.Size = new Size(200, 45);
            btnRemover.TabIndex = 14;
            btnRemover.Text = "Remover Ingresso";
            btnRemover.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnRemover.UseAccentColor = false;
            btnRemover.UseVisualStyleBackColor = true;
            // 
            // btnAdicionar
            // 
            btnAdicionar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnAdicionar.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnAdicionar.Depth = 0;
            btnAdicionar.HighEmphasis = true;
            btnAdicionar.Icon = null;
            btnAdicionar.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnAdicionar.Location = new Point(583, 364);
            btnAdicionar.Margin = new Padding(4, 6, 4, 6);
            btnAdicionar.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnAdicionar.Name = "btnAdicionar";
            btnAdicionar.NoAccentTextColor = Color.Empty;
            btnAdicionar.Size = new Size(211, 45);
            btnAdicionar.TabIndex = 15;
            btnAdicionar.Text = "Adicionar Ingresso";
            btnAdicionar.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnAdicionar.UseAccentColor = false;
            btnAdicionar.UseVisualStyleBackColor = true;
            // 
            // dataGridViewIngressos
            // 
            dataGridViewIngressos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewIngressos.Location = new Point(15, 424);
            dataGridViewIngressos.Name = "dataGridViewIngressos";
            dataGridViewIngressos.RowHeadersWidth = 51;
            dataGridViewIngressos.Size = new Size(779, 170);
            dataGridViewIngressos.TabIndex = 16;
            // 
            // CadastroIngresso
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(816, 777);
            Location = new Point(0, 0);
            Name = "CadastroIngresso";
            Text = "CadastroIngresso";
            tabPageCadastro.ResumeLayout(false);
            tabPageCadastro.PerformLayout();
            tabControlCadastro.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewIngressos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtId;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtDocumento;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtDataCompra;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtValorTotal;
        private ReaLTaiizor.Controls.MaterialLabel lblDadosSessao;
        private ReaLTaiizor.Controls.MaterialComboBox cboFormaPagamento;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtQuantidade;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtDataFilme;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtClassificacao;
        private ReaLTaiizor.Controls.MaterialComboBox cboSessao;
        private ReaLTaiizor.Controls.MaterialComboBox cboFilme;
        private ReaLTaiizor.Controls.MaterialButton btnAdicionar;
        private ReaLTaiizor.Controls.MaterialButton btnRemover;
        private DataGridView dataGridViewIngressos;
    }
}