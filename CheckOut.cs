using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace HOTEL_M
{
    public partial class CheckOut : Form
    {
        public CheckOut()
        {
            InitializeComponent();
        }

        private void CheckOut_Load(object sender, EventArgs e)
        {
            // Prepare grid columns and sample data
            dgvOccupied.Columns.Clear();
            dgvOccupied.Columns.Add("RoomNo", "Room No");
            dgvOccupied.Columns.Add("Name", "Customer Name");
            dgvOccupied.Columns.Add("CheckIn", "Check-In");
            dgvOccupied.Columns.Add("Price", "Price Per Day");
            dgvOccupied.Columns.Add("Days", "Days");
            dgvOccupied.Columns.Add("Total", "Total");

            // Sample occupied rooms (in a real app this would come from a database)
            dgvOccupied.Rows.Add("101", "Alice Smith", DateTime.Now.AddDays(-3).ToString("yyyy-MM-dd"), "50", "3", "150");
            dgvOccupied.Rows.Add("102", "Bob Johnson", DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd"), "75", "1", "75");
            dgvOccupied.Rows.Add("201", "Carol Lee", DateTime.Now.AddDays(-5).ToString("yyyy-MM-dd"), "60", "5", "300");

            ClearInputs();
        }

        private void PopulateFromSelectedRow()
        {
            if (dgvOccupied.SelectedRows.Count == 0) return;
            var row = dgvOccupied.SelectedRows[0];
            txtRoomNo.Text = row.Cells[0].Value?.ToString() ?? string.Empty;
            txtName.Text = row.Cells[1].Value?.ToString() ?? string.Empty;
            DateTime dt;
            if (DateTime.TryParse(row.Cells[2].Value?.ToString(), out dt))
                dtpCheckIn.Value = dt;
            txtPrice.Text = row.Cells[3].Value?.ToString() ?? string.Empty;
            txtDays.Text = row.Cells[4].Value?.ToString() ?? string.Empty;
            txtTotal.Text = row.Cells[5].Value?.ToString() ?? string.Empty;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            var key = txtRoomNo.Text.Trim();
            if (string.IsNullOrEmpty(key))
            {
                MessageBox.Show("Please enter a room number to search.", "Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            foreach (DataGridViewRow row in dgvOccupied.Rows)
            {
                if ((row.Cells[0].Value?.ToString() ?? string.Empty).Equals(key, StringComparison.OrdinalIgnoreCase))
                {
                    row.Selected = true;
                    dgvOccupied.FirstDisplayedScrollingRowIndex = row.Index;
                    PopulateFromSelectedRow();
                    return;
                }
            }

            MessageBox.Show("Room not found or not occupied.", "Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dgvOccupied_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            dgvOccupied.Rows[e.RowIndex].Selected = true;
            PopulateFromSelectedRow();
        }

        private void btnCheckOut_Click(object sender, EventArgs e)
        {
            if (dgvOccupied.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a booking to check out.", "Check Out", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var row = dgvOccupied.SelectedRows[0];
            var room = row.Cells[0].Value?.ToString() ?? "";
            var name = row.Cells[1].Value?.ToString() ?? "";

            var res = MessageBox.Show($"Check out {name} from room {room}?", "Confirm Check Out", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                dgvOccupied.Rows.Remove(row);
                ClearInputs();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void ClearInputs()
        {
            txtRoomNo.Text = string.Empty;
            txtName.Text = string.Empty;
            dtpCheckIn.Value = DateTime.Now;
            txtPrice.Text = string.Empty;
            txtDays.Text = string.Empty;
            txtTotal.Text = string.Empty;
            if (dgvOccupied.SelectedRows.Count > 0)
                dgvOccupied.ClearSelection();
        }

        private void txtDays_TextChanged(object sender, EventArgs e)
        {
            CalculateTotal();
        }

        private void CalculateTotal()
        {
            decimal price;
            int days;
            if (decimal.TryParse(txtPrice.Text.Trim(), out price) && int.TryParse(txtDays.Text.Trim(), out days))
            {
                txtTotal.Text = (price * days).ToString("0.##");
            }
            else
            {
                txtTotal.Text = string.Empty;
            }
        }
    }
}
