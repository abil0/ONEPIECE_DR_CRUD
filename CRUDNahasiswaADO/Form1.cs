using System;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Linq.Expressions;

namespace CRUDMahasiswaADO
{
    public partial class Form1: Form
    {
        private readonly SqlConnection conn;
        private readonly string connectionString = "Data Source=DESKTOP-9K5QG8P;Initial Catalog=DB_NAHASISWA;Integrated Security=True";
        public FormMahasiswa()
        {
            InitializeComponent();
            conn = new SqlConnection(connectionString);

        }

        private void ConnectDatabase(object sender, EventArgs e)
        {
            try
            {
                if (conn.State == System.Data.ConnectionState.Closed)
                {
                    conn.Open();
                }
                MessageBox.Show("koneksi berhasil");
            }
            catch (Exception ex)
            {
                MessageBox.Show("koneksi gagal: " + ex.Message);
            }
        }

        private void btnconnect_click(object sender, EventArgs e)
        {
            ConnectDatabase();
        }

        private void btnload_click(object sender, EventArgs e)
        {
            try
            {
                if (conn.State == system.data.connectionstate.closed)
                {
                    conn.open();
                }
                datagridview1.rows.clear();
                datagridview1.clear();

                datagridview1.columns.add("NIM", "NIM");
                datagridview1.columns.add("Nama", "Nama");
                dataGridView1.Columns.Add("JenisKelamin", "Jenis Kelamin");
                datagridview1.Columns.Add("tanggalLahir", "Tanggal Lahir");
                dataGridView1.columns.add("Alamat", "Alamat");
                datagridview1.columns.add("kodeProdi", "Kode Prodi");

                string query = "SELECT * FROM Mahasiswa";

                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    datagridview1.rows.add(
                        reader["NIM"].ToString(),   
                        reader["Nama"].ToString(),
                        reader["JenisKelamin"].ToString(),
                        Convert.ToDateTime(reader["TanggalLahir"]).ToShortdatestring(),
                        reader["Alamat"].ToString(),
                        reader["KodeProdi"].ToString()
                        );
                }
                reader.Close();
            }
            catch (Exception ex) 
            {
                MessageBox.Show("Gagal memuat data: " + ex.Message);


            }

        private void datagridview1_cellclick(object sender, EventArgs e)
        {
            if(e.RowIndex <= 0)
            { DataGridViewRow row = datagridview1.Rows[e.RowIndex];
                txtnim.Text = row.Cells["NIM"].Value.ToString();
                txtnama.Text = row.Cells["Nama"].Value.ToString();
                txtjeniskelamin.Text = row.Cells["JenisKelamin"].Value.ToString();
                txttanggallahir.Text = row.Cells["TanggalLahir"].Value.ToString();
                txtalamat.Text = row.Cells["Alamat"].Value.ToString();
                txtkodeprodi.Text = row.Cells["KodeProdi"].Value.ToString();
            }

        }

        private void clearform()
        {
            txtnim.Clear();
            txtnama.Clear();
            txtjeniskelamin.Clear();
            txttanggallahir.Clear();
            txtalamat.Clear();
            txtkodeprodi.Clear();
        }
        private void form1_Load(object sender, EventArgs e)
        {
            cmbJK.items.Clear();
            cmbJK.items.add("L");
            cmbJK.Items.add("R");


        }
}
