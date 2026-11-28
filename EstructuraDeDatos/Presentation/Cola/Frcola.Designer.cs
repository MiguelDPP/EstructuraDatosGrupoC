namespace EstructuraDeDatos.Presentation.Cola
{
    partial class Frcola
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
            PanelSuperior = new Panel();
            pictureBox2 = new PictureBox();
            label1 = new Label();
            PanelInferior = new Panel();
            groupBox3 = new GroupBox();
            lblUltimoTurno = new Label();
            lblTurnosEspera = new Label();
            lblUltimoTurnoAsignado = new Label();
            lblTotalTurnos = new Label();
            groupBox2 = new GroupBox();
            pictureBox1 = new PictureBox();
            lblNombreUsuario = new Label();
            lblTurno = new Label();
            lblTurnoActual = new Label();
            btnSiguienteTurno = new Button();
            gpbPersonas = new GroupBox();
            dgvPersonasEnCola = new DataGridView();
            Turno = new DataGridViewTextBoxColumn();
            Documento = new DataGridViewTextBoxColumn();
            Nombre = new DataGridViewTextBoxColumn();
            groupBox1 = new GroupBox();
            btnAgregarTurno = new Button();
            txtDocumento = new TextBox();
            label2 = new Label();
            PanelSuperior.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            PanelInferior.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            gpbPersonas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPersonasEnCola).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // PanelSuperior
            // 
            PanelSuperior.BackColor = SystemColors.MenuHighlight;
            PanelSuperior.Controls.Add(pictureBox2);
            PanelSuperior.Controls.Add(label1);
            PanelSuperior.Dock = DockStyle.Top;
            PanelSuperior.Location = new Point(0, 0);
            PanelSuperior.Name = "PanelSuperior";
            PanelSuperior.Size = new Size(917, 88);
            PanelSuperior.TabIndex = 0;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.groups_64dp_FFFFFF_FILL0_wght400_GRAD0_opsz48;
            pictureBox2.Location = new Point(170, 12);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(61, 52);
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // label1
            // 
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.Control;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(917, 88);
            label1.TabIndex = 0;
            label1.Text = "Sistema de Atención de Turnos";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // PanelInferior
            // 
            PanelInferior.Controls.Add(groupBox3);
            PanelInferior.Controls.Add(groupBox2);
            PanelInferior.Controls.Add(gpbPersonas);
            PanelInferior.Controls.Add(groupBox1);
            PanelInferior.Dock = DockStyle.Fill;
            PanelInferior.Location = new Point(0, 88);
            PanelInferior.Name = "PanelInferior";
            PanelInferior.Size = new Size(917, 407);
            PanelInferior.TabIndex = 1;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(lblUltimoTurno);
            groupBox3.Controls.Add(lblTurnosEspera);
            groupBox3.Controls.Add(lblUltimoTurnoAsignado);
            groupBox3.Controls.Add(lblTotalTurnos);
            groupBox3.Location = new Point(451, 235);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(454, 147);
            groupBox3.TabIndex = 3;
            groupBox3.TabStop = false;
            groupBox3.Text = "Información:";
            // 
            // lblUltimoTurno
            // 
            lblUltimoTurno.AutoSize = true;
            lblUltimoTurno.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblUltimoTurno.ForeColor = Color.FromArgb(6, 38, 187);
            lblUltimoTurno.Location = new Point(392, 89);
            lblUltimoTurno.Name = "lblUltimoTurno";
            lblUltimoTurno.Size = new Size(56, 32);
            lblUltimoTurno.TabIndex = 10;
            lblUltimoTurno.Text = "000";
            // 
            // lblTurnosEspera
            // 
            lblTurnosEspera.AutoSize = true;
            lblTurnosEspera.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTurnosEspera.ForeColor = Color.FromArgb(6, 38, 187);
            lblTurnosEspera.Location = new Point(392, 38);
            lblTurnosEspera.Name = "lblTurnosEspera";
            lblTurnosEspera.Size = new Size(56, 32);
            lblTurnosEspera.TabIndex = 8;
            lblTurnosEspera.Text = "000";
            // 
            // lblUltimoTurnoAsignado
            // 
            lblUltimoTurnoAsignado.AutoSize = true;
            lblUltimoTurnoAsignado.Font = new Font("Segoe UI", 12F);
            lblUltimoTurnoAsignado.Location = new Point(17, 91);
            lblUltimoTurnoAsignado.Name = "lblUltimoTurnoAsignado";
            lblUltimoTurnoAsignado.Size = new Size(150, 28);
            lblUltimoTurnoAsignado.TabIndex = 9;
            lblUltimoTurnoAsignado.Text = "Siguiente Turno";
            // 
            // lblTotalTurnos
            // 
            lblTotalTurnos.AutoSize = true;
            lblTotalTurnos.Font = new Font("Segoe UI", 12F);
            lblTotalTurnos.Location = new Point(17, 40);
            lblTotalTurnos.Name = "lblTotalTurnos";
            lblTotalTurnos.Size = new Size(234, 28);
            lblTotalTurnos.TabIndex = 8;
            lblTotalTurnos.Text = "Total de turnos en espera:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(pictureBox1);
            groupBox2.Controls.Add(lblNombreUsuario);
            groupBox2.Controls.Add(lblTurno);
            groupBox2.Controls.Add(lblTurnoActual);
            groupBox2.Controls.Add(btnSiguienteTurno);
            groupBox2.Location = new Point(451, 23);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(454, 204);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "Atención:";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.record_voice_over_86dp_2854C5_FILL0_wght400_GRAD0_opsz48;
            pictureBox1.Location = new Point(59, 25);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(115, 114);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            // 
            // lblNombreUsuario
            // 
            lblNombreUsuario.AutoSize = true;
            lblNombreUsuario.Font = new Font("Segoe UI", 12F);
            lblNombreUsuario.Location = new Point(294, 109);
            lblNombreUsuario.Name = "lblNombreUsuario";
            lblNombreUsuario.Size = new Size(79, 28);
            lblNombreUsuario.TabIndex = 7;
            lblNombreUsuario.Text = "Usuario";
            // 
            // lblTurno
            // 
            lblTurno.AutoSize = true;
            lblTurno.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            lblTurno.ForeColor = Color.FromArgb(6, 38, 187);
            lblTurno.Location = new Point(299, 64);
            lblTurno.Name = "lblTurno";
            lblTurno.Size = new Size(74, 45);
            lblTurno.TabIndex = 6;
            lblTurno.Text = "000";
            // 
            // lblTurnoActual
            // 
            lblTurnoActual.AutoSize = true;
            lblTurnoActual.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTurnoActual.Location = new Point(248, 23);
            lblTurnoActual.Name = "lblTurnoActual";
            lblTurnoActual.Size = new Size(168, 32);
            lblTurnoActual.TabIndex = 5;
            lblTurnoActual.Text = "Turno Actual:";
            // 
            // btnSiguienteTurno
            // 
            btnSiguienteTurno.Location = new Point(24, 152);
            btnSiguienteTurno.Name = "btnSiguienteTurno";
            btnSiguienteTurno.Size = new Size(406, 37);
            btnSiguienteTurno.TabIndex = 3;
            btnSiguienteTurno.Text = "Siguiente turno";
            btnSiguienteTurno.UseVisualStyleBackColor = true;
            btnSiguienteTurno.Click += btnSiguienteTurno_Click;
            // 
            // gpbPersonas
            // 
            gpbPersonas.Controls.Add(dgvPersonasEnCola);
            gpbPersonas.Location = new Point(12, 175);
            gpbPersonas.Name = "gpbPersonas";
            gpbPersonas.Size = new Size(385, 220);
            gpbPersonas.TabIndex = 1;
            gpbPersonas.TabStop = false;
            gpbPersonas.Text = "Personas en cola:";
            // 
            // dgvPersonasEnCola
            // 
            dgvPersonasEnCola.AllowUserToAddRows = false;
            dgvPersonasEnCola.AllowUserToDeleteRows = false;
            dgvPersonasEnCola.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPersonasEnCola.Columns.AddRange(new DataGridViewColumn[] { Turno, Documento, Nombre });
            dgvPersonasEnCola.Location = new Point(6, 26);
            dgvPersonasEnCola.Name = "dgvPersonasEnCola";
            dgvPersonasEnCola.ReadOnly = true;
            dgvPersonasEnCola.RowHeadersWidth = 51;
            dgvPersonasEnCola.Size = new Size(373, 188);
            dgvPersonasEnCola.TabIndex = 0;
            // 
            // Turno
            // 
            Turno.HeaderText = "Turno";
            Turno.MinimumWidth = 6;
            Turno.Name = "Turno";
            Turno.ReadOnly = true;
            Turno.Width = 125;
            // 
            // Documento
            // 
            Documento.HeaderText = "Documento";
            Documento.MinimumWidth = 6;
            Documento.Name = "Documento";
            Documento.ReadOnly = true;
            Documento.Width = 125;
            // 
            // Nombre
            // 
            Nombre.HeaderText = "Nombre";
            Nombre.MinimumWidth = 6;
            Nombre.Name = "Nombre";
            Nombre.ReadOnly = true;
            Nombre.Width = 125;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnAgregarTurno);
            groupBox1.Controls.Add(txtDocumento);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(12, 23);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(385, 123);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Registrar nuevo usuario:";
            // 
            // btnAgregarTurno
            // 
            btnAgregarTurno.Location = new Point(245, 64);
            btnAgregarTurno.Name = "btnAgregarTurno";
            btnAgregarTurno.Size = new Size(123, 37);
            btnAgregarTurno.TabIndex = 2;
            btnAgregarTurno.Text = "Agregar turno";
            btnAgregarTurno.UseVisualStyleBackColor = true;
            btnAgregarTurno.Click += btnAgregarTurno_Click;
            // 
            // txtDocumento
            // 
            txtDocumento.Location = new Point(17, 69);
            txtDocumento.Name = "txtDocumento";
            txtDocumento.Size = new Size(222, 27);
            txtDocumento.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 46);
            label2.Name = "label2";
            label2.Size = new Size(167, 20);
            label2.TabIndex = 0;
            label2.Text = "Documento del usuario:";
            // 
            // Frcola
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(917, 495);
            Controls.Add(PanelInferior);
            Controls.Add(PanelSuperior);
            Name = "Frcola";
            Text = "Frcola";
            PanelSuperior.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            PanelInferior.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            gpbPersonas.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPersonasEnCola).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel PanelSuperior;
        private Label label1;
        private Panel PanelInferior;
        private GroupBox groupBox1;
        private Label label2;
        private GroupBox groupBox2;
        private GroupBox gpbPersonas;
        private DataGridView dgvPersonasEnCola;
        private Button btnSiguienteTurno;
        private Button btnAgregarTurno;
        private TextBox txtDocumento;
        private Label lblNombreUsuario;
        private Label lblTurno;
        private Label lblTurnoActual;
        private GroupBox groupBox3;
        private Label lblUltimoTurno;
        private Label lblTurnosEspera;
        private Label lblUltimoTurnoAsignado;
        private Label lblTotalTurnos;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private DataGridViewTextBoxColumn Turno;
        private DataGridViewTextBoxColumn Documento;
        private DataGridViewTextBoxColumn Nombre;
    }
}