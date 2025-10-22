using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppCadastradoPessoa.Formularios
{
    public partial class FormCadastro : Form
    {
        List<(string nome, double salario, string cpf)> listaPessoa  = new List<(string, double, string)>();
        public FormCadastro()
        {
            InitializeComponent();
        }

        private void btCancelar_Click(object sender, EventArgs e)
        {
            txtCpf.Clear();
            txtNome.Clear();
            txtCpfLocalizar.Clear();
            txtNomeFiltrar.Clear();
            txtSalario.Clear();

        }

        private void btSalvar_Click(object sender, EventArgs e)
        {
            string nome = txtNome.Text;
            double salario = Convert.ToDouble(txtSalario.Text);
            string cpf = txtCpf.Text;
            listaPessoa.Add((nome,salario, cpf ));
            MessageBox.Show("Pessoa cadastrada com sucesso!", "ADS", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtCpf.Clear();
            txtNome.Clear();
            txtSalario.Clear();
            txtCpfLocalizar.Clear();
            txtNomeFiltrar.Clear();

            dgvTabela.DataSource = listaPessoa.Select(p => new { p.nome, p.salario, p.cpf ,}).ToList();
        }
    }
}
