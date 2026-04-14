using Empleado.BL;
using Empleado.Model;
using System;
using System.Text;
using System.Windows.Forms;
using System.Drawing;
using System.Collections.Generic;

namespace Empleado.UI
{
    public partial class FormPrincipal : Form
    {
        private GestorEmpleados gestor = new GestorEmpleados();
        private TabControl tabControl;
        private TabPage tab1, tab2, tab3;
        private ComboBox cmbTipo, cmbEvaluable, cmbCapacitable;
        private TextBox txtNombre, txtDepto, txtSalarioBase, txtHorasVentas, txtComision, txtNota, txtCurso;
        private Button btnRegistrar, btnNomina, btnRegistrarNota, btnInscribir;
        private ListView lvEmpleados;
        private ListBox lstCursos;
        private RichTextBox rtbNomina;
        private Label lblPromedio;

        public FormPrincipal()
        {
            this.Size = new Size(850, 550);
            this.Text = "Sistema de Gestión de Empleados - Lab 03";
            this.StartPosition = FormStartPosition.CenterScreen;
            ConfigurarTodo();
        }

        private void ConfigurarTodo()
        {
            tabControl = new TabControl { Dock = DockStyle.Fill };
            tab1 = new TabPage("Empleados");
            tab2 = new TabPage("Evaluaciones");
            tab3 = new TabPage("Capacitaciones");

            cmbTipo = new ComboBox { Location = new Point(20, 20), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbTipo.Items.AddRange(new object[] { "Tiempo Completo", "Por Horas", "Comisionista" });
            cmbTipo.SelectedIndex = 0;

            txtNombre = new TextBox { Location = new Point(20, 60), Width = 150, PlaceholderText = "Nombre" };
            txtDepto = new TextBox { Location = new Point(20, 90), Width = 150, PlaceholderText = "Departamento" };
            txtSalarioBase = new TextBox { Location = new Point(20, 120), Width = 150, PlaceholderText = "Salario o Tarifa" };
            txtHorasVentas = new TextBox { Location = new Point(20, 150), Width = 150, PlaceholderText = "Horas o Ventas" };
            txtComision = new TextBox { Location = new Point(20, 180), Width = 150, PlaceholderText = "% Comisión" };

            btnRegistrar = new Button { Text = "Registrar Empleado", Location = new Point(20, 220), Width = 150 };
            btnRegistrar.Click += (s, e) => {
                try
                {
                    EmpleadoBase emp = null;
                    if (cmbTipo.SelectedIndex == 0) emp = new EmpleadoTiempoCompleto(txtNombre.Text, txtDepto.Text, double.Parse(txtSalarioBase.Text));
                    else if (cmbTipo.SelectedIndex == 1) emp = new EmpleadoPorHoras(txtNombre.Text, txtDepto.Text, double.Parse(txtSalarioBase.Text), int.Parse(txtHorasVentas.Text));
                    else emp = new Comisionista(txtNombre.Text, txtDepto.Text, double.Parse(txtSalarioBase.Text), double.Parse(txtHorasVentas.Text), double.Parse(txtComision.Text));

                    gestor.RegistrarEmpleado(emp);
                    ActualizarTodo();
                    txtNombre.Clear(); txtDepto.Clear(); txtSalarioBase.Clear(); txtHorasVentas.Clear(); txtComision.Clear();
                }
                catch { MessageBox.Show("Error: Use solo números en Salario, Horas o Comisión.", "Error de Datos"); }
            };

            lvEmpleados = new ListView { Location = new Point(200, 20), Size = new Size(600, 200), View = View.Details };
            lvEmpleados.Columns.Add("ID", 40); lvEmpleados.Columns.Add("Nombre", 150); lvEmpleados.Columns.Add("Tipo", 120); lvEmpleados.Columns.Add("Salario Total", 100);

            rtbNomina = new RichTextBox { Location = new Point(200, 240), Size = new Size(450, 150) };
            btnNomina = new Button { Text = "Generar Nómina", Location = new Point(660, 240), Width = 140 };
            btnNomina.Click += (s, e) => {
                StringBuilder sb = new StringBuilder();
                foreach (var emp in gestor.ObtenerTodos()) sb.AppendLine(emp.GenerarReporte());
                rtbNomina.Text = sb.ToString();
            };

            tab1.Controls.AddRange(new Control[] { cmbTipo, txtNombre, txtDepto, txtSalarioBase, txtHorasVentas, txtComision, btnRegistrar, lvEmpleados, rtbNomina, btnNomina });

            cmbEvaluable = new ComboBox { Location = new Point(20, 20), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            txtNota = new TextBox { Location = new Point(20, 60), Width = 100, PlaceholderText = "Nota 0-10" };
            btnRegistrarNota = new Button { Text = "Guardar Nota", Location = new Point(20, 100), Width = 120 };
            lblPromedio = new Label { Text = "Promedio: -", Location = new Point(20, 140), AutoSize = true };
            btnRegistrarNota.Click += (s, e) => {
                try
                {
                    if (cmbEvaluable.SelectedItem is IEvaluable ev)
                    {
                        double n = double.Parse(txtNota.Text);
                        if (n >= 0 && n <= 10)
                        {
                            ev.RegistrarNota(n);
                            lblPromedio.Text = $"Promedio: {ev.ObtenerPromedio():F2}";
                        }
                        else MessageBox.Show("Nota debe ser entre 0 y 10");
                    }
                }
                catch { MessageBox.Show("Ingrese un número válido para la nota."); }
            };
            tab2.Controls.AddRange(new Control[] { cmbEvaluable, txtNota, btnRegistrarNota, lblPromedio });

            cmbCapacitable = new ComboBox { Location = new Point(20, 20), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            txtCurso = new TextBox { Location = new Point(20, 60), Width = 200, PlaceholderText = "Curso" };
            btnInscribir = new Button { Text = "Inscribir", Location = new Point(20, 100), Width = 120 };
            lstCursos = new ListBox { Location = new Point(250, 20), Size = new Size(250, 200) };
            btnInscribir.Click += (s, e) => {
                if (cmbCapacitable.SelectedItem is ICapacitable cap)
                {
                    cap.InscribirCurso(txtCurso.Text);
                    lstCursos.DataSource = null; lstCursos.DataSource = cap.ObtenerCursos();
                }
            };
            tab3.Controls.AddRange(new Control[] { cmbCapacitable, txtCurso, btnInscribir, lstCursos });

            tabControl.TabPages.AddRange(new TabPage[] { tab1, tab2, tab3 });
            this.Controls.Add(tabControl);
            tabControl.SelectedIndexChanged += (s, e) => ActualizarTodo();
        }

        private void ActualizarTodo()
        {
            lvEmpleados.Items.Clear();
            foreach (var e in gestor.ObtenerTodos())
            {
                var it = new ListViewItem(e.Id.ToString());
                it.SubItems.Add(e.Nombre);
                it.SubItems.Add(e.GetType().Name);
                it.SubItems.Add(e.CalcularSalario().ToString("C2"));
                lvEmpleados.Items.Add(it);
            }
            cmbEvaluable.Items.Clear();
            foreach (var ev in gestor.ObtenerSoloEvaluables()) cmbEvaluable.Items.Add(ev);
            if (cmbEvaluable.Items.Count > 0 && cmbEvaluable.SelectedIndex == -1) cmbEvaluable.SelectedIndex = 0;

            cmbCapacitable.Items.Clear();
            foreach (var cp in gestor.ObtenerSoloCapacitables()) cmbCapacitable.Items.Add(cp);
            if (cmbCapacitable.Items.Count > 0 && cmbCapacitable.SelectedIndex == -1) cmbCapacitable.SelectedIndex = 0;
        }
    }
}