using System.IO;
using Newtonsoft.Json;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuickLauncher
{
    public partial class Form1 : Form
    {
            private List<Appltem> apps = new List<Appltem>();

            private string rutaSeleccionada = "";

        private string archivoJson = "apps,Json";

        private void GuardarApps()
        {
            string json = JsonConvert.SerializeObject(apps);

            File.WriteAllText(archivoJson,json);
        }

        public Form1()
        {
            InitializeComponent();
            CargaApps();
        }
        private void CargaApps()
        {
            if(File.Exists(archivoJson))
            {
                string Json = File.ReadAllText(archivoJson);

                apps = JsonConvert.DeserializeObject<List<Appltem>>(Json);

                lstApps.Items.Clear();
                foreach(Appltem app in apps)
                {
                    lstApps.Items.Add(app);
                }
            }

        }
        private void txtNombre_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            OpenFileDialog archivo = new OpenFileDialog();

            archivo.Filter = "Archivos EXE (*.exe)|*.exe";
            if (archivo.ShowDialog() == DialogResult.OK)
            {
                rutaSeleccionada = archivo.FileName;
            }


        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("pone un nombre");
                return;
            }
            if(string.IsNullOrEmpty(rutaSeleccionada))
            {
                MessageBox.Show("elegi un EXE");
                return;
            }
            Appltem nuevaApp = new Appltem();

            nuevaApp.Nombre = txtNombre.Text;
            nuevaApp.Ruta = rutaSeleccionada;

            apps.Add(nuevaApp);

            lstApps.Items.Add(nuevaApp);

            GuardarApps();

            txtNombre.Clear();

            rutaSeleccionada = "";
        }

        private void btnAbrir_Click(object sender, EventArgs e)
        {
            if (lstApps.SelectedItem == null)
            {
                MessageBox.Show("Seleccioná un programa");
                return;
            }

            Appltem appSeleccionada = (Appltem)lstApps.SelectedItem;

            Process.Start(appSeleccionada.Ruta);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lstApps_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (lstApps.SelectedItems == null)
            {
                MessageBox.Show("Selecciona un programa");
                return;
            }
            Appltem appSeleccionada = (Appltem)lstApps.SelectedItem;
            apps.Remove(appSeleccionada);

            lstApps.Items.Remove(appSeleccionada);

            GuardarApps();
        }
    }
}
