using RestSharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace POCEstudianteClienteVS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGetCodigo_Click(object sender, EventArgs e)
        {
            var options = new RestClientOptions("http://localhost:31230/estudiantes/");
            var client = new RestClient(options);
            var request = new RestRequest("/");
            
            var response = client.Get(request);
            txtCodigo.Text = response.Content.ToString();
        }

        private void btnSetCodigo_Click(object sender, EventArgs e)
        {
            var options = new RestClientOptions("http://localhost:31230/estudiantes/");
            var client = new RestClient(options);
            int nuevoCodigo = int.Parse(txtCodigo.Text);
            var request = new RestRequest($"/{nuevoCodigo}", Method.Post);
            var response = client.Execute(request);
            if (response.IsSuccessful)
            {
                MessageBox.Show("OK: " + response.Content);
            }
            else
            {
                MessageBox.Show("Error: " + response.StatusCode);
            }
        }
    }
}
