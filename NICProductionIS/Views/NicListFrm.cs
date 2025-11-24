using NICProductionIS.Controllers;
using NICProductionIS.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NICProductionIS.Views
{
    public partial class NicListFrm : Form
    {
        public NicListFrm()
        {
            InitializeComponent();
            LoadDataGridView();
        }

        private void LoadDataGridView()
        {
            var nicController = new NicController();
            var nics = nicController.GetAll();
            if (nics == null)
            {
                return;
            }

            foreach (var nic in nics) {
                DataGridViewRow row = new DataGridViewRow();
                row.Cells.Add(new DataGridViewTextBoxCell { Value = nic.Id });
                row.Cells.Add(new DataGridViewTextBoxCell { Value = nic.Name });
                row.Cells.Add(new DataGridViewTextBoxCell { Value = nic.Surname });
                row.Cells.Add(new DataGridViewTextBoxCell { Value = nic.Height });
                row.Cells.Add(new DataGridViewTextBoxCell { Value = nic.Profession });
                row.Cells.Add(new DataGridViewTextBoxCell { Value = nic.BornDate.ToString("dd/MM/yyyy") });
                row.Cells.Add(new DataGridViewTextBoxCell { Value = nic.BornPlace });
                row.Cells.Add(new DataGridViewTextBoxCell { Value = nic.Gender == Gender.male ? "Masculin" : "Feminin" });
                row.Cells.Add(new DataGridViewTextBoxCell { Value = nic.FatherName });
                row.Cells.Add(new DataGridViewTextBoxCell { Value = nic.MotherName });
                row.Cells.Add(new DataGridViewTextBoxCell { Value = nic.IssueDate.ToString("dd/MM/yyyy") });
                row.Cells.Add(new DataGridViewTextBoxCell { Value = nic.ExpiredDate.ToString("dd/MM/yyyy") });
                row.Cells.Add(new DataGridViewImageCell { Value = Utils.Utils.ByteArrayToImage(nic.Photo) });

                DataGridView.Rows.Add(row);
            }
        }
    }
}
