using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace HOTEL_M
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        // Helper to show a user control inside panel2. It clears existing controls and adds the requested control.
        private void ShowUserControl(UserControl uc)
        {
            if (uc == null) return;

            // Prefer a panel named "panelMain" if present (some projects use that name), otherwise fall back to panel2.
            Panel host = null;
            try
            {
                var matches = this.Controls.Find("panelMain", true);
                if (matches != null && matches.Length > 0 && matches[0] is Panel)
                    host = (Panel)matches[0];
            }
            catch { }

            if (host == null)
            {
                host = panel2; // existing default
            }

            if (host == null) return;

            host.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            host.Controls.Add(uc);
            uc.Visible = true;
            uc.BringToFront();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnCustomerRegistration_Click(object sender, EventArgs e)
        {
            MovingPanel.Left = btnCustomerRegistration.Left + 18;
            // create a fresh instance to ensure it loads correctly
            var reg = new HOTEL_M.All_User_Controll.UC_CustomerRegistration();
            ShowUserControl(reg);
        }

        private void btnAddRoom_Click(object sender, EventArgs e)
        {
            MovingPanel.Left = btnAddRoom.Left + 18;
            var add = new HOTEL_M.All_User_Controll.UC_AddRoom();
            ShowUserControl(add);
        }

        private void btnChechOut_Click(object sender, EventArgs e)
        {
            MovingPanel.Left = btnChechOut.Left + 18;
            // create a fresh instance to ensure it loads correctly
            var co = new HOTEL_M.All_User_Controll.UC_CustomerCheckOut();
            ShowUserControl(co);
        }

        private void btnCustomerDetails_Click(object sender, EventArgs e)
        {
            MovingPanel.Left = btnCustomerDetails.Left + 18;
            // show customer details control
            var details = new HOTEL_M.All_User_Controll.UC_CustomerDetails();
            ShowUserControl(details);
        }

        private void btnEmployee_Click(object sender, EventArgs e)
        {
            MovingPanel.Left = btnEmployee.Left + 18;
            // Try to load UC_Employee dynamically if it exists, otherwise show message
            var t = Type.GetType("HOTEL_M.All_User_Controll.UC_Employee, " + typeof(Dashboard).Assembly.FullName);
            if (t != null)
            {
                try
                {
                    var uc = Activator.CreateInstance(t) as UserControl;
                    if (uc != null) ShowUserControl(uc);
                }
                catch
                {
                    MessageBox.Show("Failed to load Employee control.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Employee module not available.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            uC_AddRoom1.Visible = false;
            uC_CustomerRegistration1.Visible = false;
            // ensure checkout control is hidden initially
            if (uC_CustomerCheckOut1 != null) uC_CustomerCheckOut1.Visible = false;
            // show add room by default
            var add = new HOTEL_M.All_User_Controll.UC_AddRoom();
            ShowUserControl(add);
        }

        // Called by child controls to request the AddRoom user control refresh its data.
        public void RefreshAddRoomData()
        {
            if (uC_AddRoom1 != null)
            {
                uC_AddRoom1.LoadRoomData();
            }
        }
    }
}
