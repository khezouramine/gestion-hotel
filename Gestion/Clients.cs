using gestion_hotel.classe;
using GestionClients.Classes;
using System;
using System.Data;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace gestion_hotel.Gestion
{
    public partial class Clients : Form
    {
        private string id;

        public Clients()
        {
            InitializeComponent();
        }

        private void Clients_Load(object sender, EventArgs e)
        {
            AfficherClients();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Client cl = new Client();
            cl.Nom = textBox1.Text;
            cl.Prenom = textBox2.Text;
            cl.CIN = textBox3.Text;
            cl.Telephone = textBox4.Text;
            cl.Email = textBox5.Text;
            cl.Adresse = textBox6.Text;
            cl.Ville = textBox7.Text;
            cl.Pays = textBox8.Text;
            cl.DateNaissance = dateTimePicker1.Value;
            ClientDAO op = new ClientDAO();
            op.Ajouter(cl);

            AfficherClients();
        }

        private void AfficherClients()
        {
            try
            {
                ClientDAO dao = new ClientDAO();
                DataTable dt = dao.Afficher();

                dataGridView1.DataSource = dt;

                // Configuration du DataGridView
                dataGridView1.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                dataGridView1.SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect;

                dataGridView1.MultiSelect = false;

                dataGridView1.ReadOnly = true;

                dataGridView1.AllowUserToAddRows = false;

                dataGridView1.RowHeadersVisible = false;

                dataGridView1.AutoSizeRowsMode =
                    DataGridViewAutoSizeRowsMode.AllCells;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        private void Button2_Click(object sender, EventArgs e)
        {
            try
            {
                Client cl = new Client();

                cl.Nom = textBox1.Text;
                cl.Prenom = textBox2.Text;
                cl.CIN = textBox3.Text;
                cl.Telephone = textBox4.Text;
                cl.Email = textBox5.Text;
                cl.Adresse = textBox6.Text;
                cl.Ville = textBox7.Text;
                cl.Pays = textBox8.Text;
                cl.DateNaissance = dateTimePicker1.Value;

                ClientDAO op = new ClientDAO();

                int resultat = op.Modifier(cl);

                if (resultat > 0)
                {
                    MessageBox.Show("Client modifié avec succès !");
                    AfficherClients();
                }
                else
                {
                    MessageBox.Show("Aucune modification effectuée.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                id = dataGridView1.Rows[e.RowIndex]
                    .Cells["client_id"].Value.ToString();


            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            AfficherClients();
        }

        
        
    }
}
