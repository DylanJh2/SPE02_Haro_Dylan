namespace TabControl
{
    partial class FrmlabelControl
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
            pgResumen = new System.Windows.Forms.TabControl();
            PgDatos = new TabPage();
            lblCorreo = new Label();
            lblNombre = new Label();
            btnSuiguiente1 = new Button();
            chkBeca = new CheckBox();
            txtCorreo = new TextBox();
            txtNombre = new TextBox();
            tpCurso = new TabPage();
            cmbMateria = new ComboBox();
            lblMateria = new Label();
            btnSiguiente2 = new Button();
            btnAnterior = new Button();
            tabPage3 = new TabPage();
            btnConfirmar = new Button();
            btnAnterior3 = new Button();
            lblResumen = new Label();
            pgResumen.SuspendLayout();
            PgDatos.SuspendLayout();
            tpCurso.SuspendLayout();
            tabPage3.SuspendLayout();
            SuspendLayout();
            // 
            // pgResumen
            // 
            pgResumen.Controls.Add(PgDatos);
            pgResumen.Controls.Add(tpCurso);
            pgResumen.Controls.Add(tabPage3);
            pgResumen.Location = new Point(26, 29);
            pgResumen.Margin = new Padding(3, 4, 3, 4);
            pgResumen.Name = "pgResumen";
            pgResumen.SelectedIndex = 0;
            pgResumen.Size = new Size(862, 535);
            pgResumen.TabIndex = 0;
            pgResumen.SelectedIndexChanged += pgResumen_SelectedIndexChanged;
            pgResumen.Selecting += pgResumen_Selecting;
            // 
            // PgDatos
            // 
            PgDatos.Controls.Add(lblCorreo);
            PgDatos.Controls.Add(lblNombre);
            PgDatos.Controls.Add(btnSuiguiente1);
            PgDatos.Controls.Add(chkBeca);
            PgDatos.Controls.Add(txtCorreo);
            PgDatos.Controls.Add(txtNombre);
            PgDatos.Location = new Point(4, 29);
            PgDatos.Margin = new Padding(3, 4, 3, 4);
            PgDatos.Name = "PgDatos";
            PgDatos.Padding = new Padding(3, 4, 3, 4);
            PgDatos.Size = new Size(854, 502);
            PgDatos.TabIndex = 0;
            PgDatos.Text = "Datos";
            PgDatos.UseVisualStyleBackColor = true;
            // 
            // lblCorreo
            // 
            lblCorreo.AutoSize = true;
            lblCorreo.Location = new Point(49, 109);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Size = new Size(54, 20);
            lblCorreo.TabIndex = 5;
            lblCorreo.Text = "Correo";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(49, 25);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(137, 20);
            lblNombre.TabIndex = 4;
            lblNombre.Text = "Nombre Completo:";
            // 
            // btnSuiguiente1
            // 
            btnSuiguiente1.Location = new Point(49, 276);
            btnSuiguiente1.Margin = new Padding(3, 4, 3, 4);
            btnSuiguiente1.Name = "btnSuiguiente1";
            btnSuiguiente1.Size = new Size(86, 31);
            btnSuiguiente1.TabIndex = 3;
            btnSuiguiente1.Text = "Siguiente";
            btnSuiguiente1.UseVisualStyleBackColor = true;
            btnSuiguiente1.Click += btnSuiguiente1_Click;
            // 
            // chkBeca
            // 
            chkBeca.AutoSize = true;
            chkBeca.Location = new Point(49, 213);
            chkBeca.Margin = new Padding(3, 4, 3, 4);
            chkBeca.Name = "chkBeca";
            chkBeca.Size = new Size(199, 24);
            chkBeca.TabIndex = 2;
            chkBeca.Text = "Solicitar Beca Academica";
            chkBeca.UseVisualStyleBackColor = true;
            chkBeca.CheckedChanged += chkBeca_CheckedChanged;
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(49, 133);
            txtCorreo.Margin = new Padding(3, 4, 3, 4);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(114, 27);
            txtCorreo.TabIndex = 1;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(49, 49);
            txtNombre.Margin = new Padding(3, 4, 3, 4);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(114, 27);
            txtNombre.TabIndex = 0;
            // 
            // tpCurso
            // 
            tpCurso.Controls.Add(cmbMateria);
            tpCurso.Controls.Add(lblMateria);
            tpCurso.Controls.Add(btnSiguiente2);
            tpCurso.Controls.Add(btnAnterior);
            tpCurso.Location = new Point(4, 29);
            tpCurso.Margin = new Padding(3, 4, 3, 4);
            tpCurso.Name = "tpCurso";
            tpCurso.Padding = new Padding(3, 4, 3, 4);
            tpCurso.Size = new Size(854, 502);
            tpCurso.TabIndex = 1;
            tpCurso.Text = "tabPage2";
            tpCurso.UseVisualStyleBackColor = true;
            // 
            // cmbMateria
            // 
            cmbMateria.FormattingEnabled = true;
            cmbMateria.Location = new Point(64, 89);
            cmbMateria.Margin = new Padding(3, 4, 3, 4);
            cmbMateria.Name = "cmbMateria";
            cmbMateria.Size = new Size(138, 28);
            cmbMateria.TabIndex = 4;
            // 
            // lblMateria
            // 
            lblMateria.AutoSize = true;
            lblMateria.Location = new Point(104, 28);
            lblMateria.Name = "lblMateria";
            lblMateria.Size = new Size(63, 20);
            lblMateria.TabIndex = 3;
            lblMateria.Text = "Materia:";
            // 
            // btnSiguiente2
            // 
            btnSiguiente2.Location = new Point(174, 173);
            btnSiguiente2.Margin = new Padding(3, 4, 3, 4);
            btnSiguiente2.Name = "btnSiguiente2";
            btnSiguiente2.Size = new Size(86, 31);
            btnSiguiente2.TabIndex = 2;
            btnSiguiente2.Text = "Siguiente";
            btnSiguiente2.UseVisualStyleBackColor = true;
            btnSiguiente2.Click += btnSiguiente2_Click;
            // 
            // btnAnterior
            // 
            btnAnterior.Location = new Point(39, 173);
            btnAnterior.Margin = new Padding(3, 4, 3, 4);
            btnAnterior.Name = "btnAnterior";
            btnAnterior.Size = new Size(86, 31);
            btnAnterior.TabIndex = 1;
            btnAnterior.Text = "Anterior";
            btnAnterior.UseVisualStyleBackColor = true;
            btnAnterior.Click += btnAnterior_Click;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(btnConfirmar);
            tabPage3.Controls.Add(btnAnterior3);
            tabPage3.Controls.Add(lblResumen);
            tabPage3.Location = new Point(4, 29);
            tabPage3.Margin = new Padding(3, 4, 3, 4);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3, 4, 3, 4);
            tabPage3.Size = new Size(854, 502);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Resumen";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // btnConfirmar
            // 
            btnConfirmar.Location = new Point(194, 377);
            btnConfirmar.Margin = new Padding(3, 4, 3, 4);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(86, 31);
            btnConfirmar.TabIndex = 2;
            btnConfirmar.Text = "Confirmar";
            btnConfirmar.UseVisualStyleBackColor = true;
            // 
            // btnAnterior3
            // 
            btnAnterior3.Location = new Point(6, 377);
            btnAnterior3.Margin = new Padding(3, 4, 3, 4);
            btnAnterior3.Name = "btnAnterior3";
            btnAnterior3.Size = new Size(86, 31);
            btnAnterior3.TabIndex = 1;
            btnAnterior3.Text = "Anterior";
            btnAnterior3.UseVisualStyleBackColor = true;
            btnAnterior3.Click += btnAnterior3_Click;
            // 
            // lblResumen
            // 
            lblResumen.AutoSize = true;
            lblResumen.Location = new Point(37, 55);
            lblResumen.Name = "lblResumen";
            lblResumen.Size = new Size(131, 20);
            lblResumen.TabIndex = 0;
            lblResumen.Text = "Resumen de datos";
            // 
            // FrmlabelControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 600);
            Controls.Add(pgResumen);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FrmlabelControl";
            Text = "Aplicacion de regisro";
            Load += FrmlabelControl_Load;
            pgResumen.ResumeLayout(false);
            PgDatos.ResumeLayout(false);
            PgDatos.PerformLayout();
            tpCurso.ResumeLayout(false);
            tpCurso.PerformLayout();
            tabPage3.ResumeLayout(false);
            tabPage3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl pgResumen;
        private TabPage PgDatos;
        private TabPage tpCurso;
        private TabPage tabPage3;
        private Label label2;
        private Label lblNombre;
        private Label lblCorreo;
        private Button btnSuiguiente1;
        private CheckBox chkBeca;
        private TextBox txtCorreo;
        private TextBox txtNombre;
        private Label lblMateria;
        private Button btnSiguiente2;
        private Button btnAnterior;
        private Button btnConfirmar;
        private Button btnAnterior3;
        private Label lblResumen;
        private ComboBox cmbMateria;
    }
}
