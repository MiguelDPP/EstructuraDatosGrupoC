using EstructuraDeDatos.Domain;
using EstructuraDeDatos.DynamicStructure;
using EstructuraDeDatos.Infraestructure;
using EstructuraDeDatos.Tools;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EstructuraDeDatos.Presentation.Cola
{
    public partial class Frcola : Form
    {
        private Cola<Turno<Estudiante>> _turnos;
        private Turno<Estudiante> _current;
        private RepositorioEstudiantes _repositorioEstudiante;
        public Frcola()
        {
            InitializeComponent();
            _turnos = new Cola<Turno<Estudiante>>();
            _repositorioEstudiante = RepositorioEstudiantes.GetInstance("estudiantes.txt");
        }

        private void RefreshDataGridView()
        {
            dgvPersonasEnCola.Rows.Clear();
            foreach (Turno<Estudiante> turno in _turnos)
            {
                dgvPersonasEnCola.Rows.Add(turno.IdTurno, turno.Owner.Id, turno.Owner.Nombre);
            }
        }

        private void UpdateAntencion()
        {
            if (_current != null)
            {
                lblTurno.Text = _current.IdTurno.ToString();
                lblNombreUsuario.Text = _current.Owner.Nombre;
            }

            

            if (_turnos.IsEmpty)
            {
                lblUltimoTurno.Text = "N/A";
                lblTurnosEspera.Text = "N/A";
            }
            else
            {
                Turno<Estudiante> turno = _turnos.Peek();
                lblUltimoTurno.Text = turno.IdTurno.ToString();
                lblTurnosEspera.Text = _turnos.Count.ToString();
            }
        }

        private void btnAgregarTurno_Click(object sender, EventArgs e)
        {
            if (Tool.IsNumeric(txtDocumento.Text))
            {
                Estudiante estudiante = _repositorioEstudiante.GetById(long.Parse(txtDocumento.Text));
                if (estudiante != null)
                {
                    Turno<Estudiante> turnoEstudiante = new Turno<Estudiante>(estudiante);
                    if (_turnos.Exist((Turno<Estudiante> t) => t.Owner.Id == estudiante.Id))
                    {
                        MessageBox.Show("Estudiante ya existe");
                    }
                    else
                    {
                        _turnos.EnQueue(turnoEstudiante);
                        RefreshDataGridView();
                        UpdateAntencion();
                    }

                }
                else
                {
                    MessageBox.Show("Estudiante no encontrado");
                }
            }
        }

        private void btnSiguienteTurno_Click(object sender, EventArgs e)
        {
            if (!_turnos.IsEmpty)
            {
                _current = _turnos.DeQueue();
                RefreshDataGridView();
                UpdateAntencion();
            } else
            {
                MessageBox.Show("No hay turnos en espera");
            }
        }
    }
}
