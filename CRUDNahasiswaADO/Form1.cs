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
using System.Drawing.Text;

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

            Private void btninsert_click(object sender, EventArgs e)
            {
                try
                {
                    if (conn.State == System.Data.ConnectionState.closed)
                    {
                        conn.Open();
                    }
                    if (txtNIM.text == "")
                    {
                        MessageBox.Show("NIM tidak boleh kosong");
                        txtNIM.Focus();
                        return;
                    }
                    if (txtNama.text == "")
                    {
                        MessageBox.Show("Nama tidak boleh kosong");
                        txtNama.Focus();
                        return;
                    }
                    if (txtJenisKelamin.text == "")
                    {
                        MessageBox.Show("Jenis Kelamin harus dipilih");
                        cmbJK.Focus();
                        return;
                    }
                    if (txtTanggalLahir.text == "")
                    {
                        MessageBox.Show("Kode Prodi harus diisi");
                        txtkodeProdi.Focus();
                        return;
                    }
                    string query = "INSERT INTO Mahasiswa (NIM, Nama, JenisKelamin, TanggalLahir, Alamat, KodeProdi) VALUES (@NIM, @Nama, @JenisKelamin, @TanggalLahir, @Alamat, @KodeProdi, @TanggalDaftar)";
                    Sqlcommand cmd = new SqlCommand(query, conn);

                    cmd.parameters.addwithvalue("@NIM", txtNIM.text);
                    cmd.parameters.addwithvalue("@Nama", txtNama.text);
                    cmd.parameters.addwithvalue("@JK", txtJenisKelamin.text);
                    cmd.parameters.addwithvalue("@TanggalLahir", dtpTanggalLahir.value.date);
                    cmd.parameters.addwithvalue("@Alamat", txtAlamat.text);
                    cmd.parameters.addwithvalue("@KodeProdi", txtkodeProdi.text);
                    cmd.parameters.addwithvalue("@TanggalDaftar", DateTime.Now);
                    
                    int result = cmd.executeNonQuery();

                    if(result > 0)
                    {
                        MessageBox.Show("Data berhasil ditambahkan");
                        clearform();
                        btnload.Performclick();
                    }
                    else
                    {
                        MessageBox.Show("Data Gagal Ditambahkan");
                    }
                }
                 Catch (Exception ex)
                    {
                    MessageBox.Show("Terjadi Kesalahan " + ex.Message);
                }
            }

            Private void btnupdate_click(object sender, EventArgs e)
            {
                try
                {
                    if (conn.State == System.Data.ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    if (txtNIM.text == "")
                    {
                        MessageBox.Show("NIM tidak boleh kosong");
                        txtNIM.Focus();
                        return;
                    }
                    string query = "UPDATE Mahasiswa SET Nama = @Nama, JenisKelamin = @JenisKelamin, TanggalLahir = @TanggalLahir, Alamat = @Alamat, KodeProdi = @KodeProdi WHERE NIM = @NIM";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Nama", txtNama.Text);
                    cmd.Parameters.AddWithValue("@JenisKelamin", txtJenisKelamin.Text);
                    cmd.Parameters.AddWithValue("@TanggalLahir", dtpTanggalLahir.Value.Date);
                    cmd.Parameters.AddWithValue("@Alamat", txtAlamat.Text);
                    cmd.Parameters.AddWithValue("@KodeProdi", txtkodeProdi.Text);
                    cmd.Parameters.AddWithValue("@NIM", txtNIM.Text);
                    int result = cmd.ExecuteNonQuery();
                    if (result > 0)
                    {
                        MessageBox.Show("Data berhasil diupdate");
                        clearform();
                        btnload.PerformClick();
                    }
                    else
                    {
                        MessageBox.Show("Data Gagal Diupdate");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Terjadi Kesalahan " + ex.Message);
                }
            }
            Private void btndelete_click(object sender, EventArgs e)
            {
                try
                {
                    if (conn.State == System.Data.ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    DialogResult result = MessageBox.Show("Apakah Anda yakin ingin menghapus data ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (resultconfirm == DialogResult.yes)
                    {
                        string query = "DELETE FROM Mahasiswa WHERE NIM = @NIM";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@NIM", txtNIM.Text);

                        int result = cmd.ExecuteNonQuery();
                        if (result > 0)
                        {
                            MessageBox.Show("Data berhasil dihapus");
                            clearform();
                            btnload.PerformClick();
                        }
                        else
                        {
                            MessageBox.Show("Data Gagal Dihapus");
                        }
                    }
                }
                  Catch (Exception ex)
                {
                    Messagebox.show("Terjadi Kesalahan " + ex.Message);
                }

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

            datagridview1_selectionmode = datagridviewselectionmode.fullrowselect;
            datagridview1_multiselect = false;
            datagridview1.readonly = true;
            datagridview1.allowuseraddrows = false;
            datagridview1.autosizecolumnsmode = datagridviewautosizecolumnsmode.fill;
            datagridview1_cellclick += datagridview1_cellclick;
        }
}
