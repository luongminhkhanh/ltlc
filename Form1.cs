using quanlimonhoc.BUS;
using quanlimonhoc.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace quanlimonhoc
{
    public partial class dgvHienThi : Form
    {
        public dgvHienThi()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Load khoa vào ComboBox
            cboMaKhoa.DataSource = khoaBUS.GetAll();
            cboMaKhoa.DisplayMember = "TenKhoa";
            cboMaKhoa.ValueMember = "MaKhoa";

            // Load bảng môn học
            dgvHienThi.DataSource = monHocBUS.GetAll();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            monHocBUS.Delete(txtMaMH.Text);
            dgvHienThi.DataSource = monHocBUS.GetAll();
        }

        private void txtSoTinChi_TextChanged(object sender, EventArgs e)
        {

        }

        private void butSua_Click(object sender, EventArgs e)
        {
            MonHoc mh = new MonHoc
            {
                MaMH = txtMaMH.Text,
                TenMH = txtTenMH.Text,
                SoTinChi = int.Parse(txtSoTinChi.Text),
                HocKy = int.Parse(txtHocKy.Text),
                MaKhoa = cboMaKhoa.SelectedValue.ToString()
            };

            monHocBUS.Update(mh);
            dgvHienThi.DataSource = monHocBUS.GetAll();
        }

        private void butThoat_Click(object sender, EventArgs e)
        {

        }

        private void butTim_Click(object sender, EventArgs e)
        {

        }

        private void txtTenMH_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void txtHocKy_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void txtSoTinChi_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void txtMaMH_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void butNhap_Click(object sender, EventArgs e)
        {
            MonHoc mh = new MonHoc
            {
                MaMH = txtMaMH.Text,
                TenMH = txtTenMH.Text,
                SoTinChi = int.Parse(txtSoTinChi.Text),
                HocKy = int.Parse(txtHocKy.Text),
                MaKhoa = cboMaKhoa.SelectedValue.ToString()
            };

            monHocBUS.Insert(mh);
            dgvHienThi.DataSource = monHocBUS.GetAll();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int index = e.RowIndex;
            if (index < 0) return;

            txtMaMH.Text = dgvHienThi.Rows[index].Cells["MaMH"].Value.ToString();
            txtTenMH.Text = dgvHienThi.Rows[index].Cells["TenMH"].Value.ToString();
            txtSoTinChi.Text = dgvHienThi.Rows[index].Cells["SoTinChi"].Value.ToString();
            txtHocKy.Text = dgvHienThi.Rows[index].Cells["HocKy"].Value.ToString();
            cboMaKhoa.SelectedValue = dgvHienThi.Rows[index].Cells["MaKhoa"].Value.ToString();
        }
    }
}
