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
        private List<NicModel> Nics = new List<NicModel>();

        public NicListFrm()
        {
            InitializeComponent();
            LoadNicList();
        }

        private void LoadNicList()
        {
            Nics.Clear();
            var nicController = new NicController();
            var nics = nicController.GetAll();
            if (nics == null)
            {
                return;
            }
            nics.ForEach(nic => { Nics.Add(nic); });
            LoadDataGridView(nics);
        }

        private void LoadDataGridView(List<NicModel> nics)
        {
            DataGridView.Rows.Clear();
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
                row.Cells.Add(new DataGridViewImageCell 
                { 
                    Value = Utils.Utils.ByteArrayToImage(nic.Photo),
                    ImageLayout = DataGridViewImageCellLayout.Zoom
                });

                row.Height = 50;

                DataGridView.Rows.Add(row);
            }
        }

        private void SearchTxtBox_TextChanged(object sender, EventArgs e)
        {
            string searchKey = SearchTxtBox.Text;
            if (string.IsNullOrEmpty(searchKey)) 
            {
                LoadDataGridView(Nics);
            } else
            {
                var nics = Nics.Where((nic) =>
                    nic.Name.ToLower().Contains(searchKey.ToLower()) ||
                    nic.Surname.ToLower().Contains(searchKey.ToLower()) ||
                    nic.FatherName.ToLower().Contains(searchKey.ToLower()) ||
                    nic.MotherName.ToLower().Contains(searchKey.ToLower())
                ).ToList();
                LoadDataGridView(nics);
            }
        }

        private void NewBtn_Click(object sender, EventArgs e)
        {
            var nicFrm = new NicFrm();
            nicFrm.ShowDialog();
        }

        private void RefreshBtn_Click(object sender, EventArgs e)
        {
            SearchTxtBox.Text = string.Empty;
            LoadNicList();
        }

        private void UpdateBtn_Click(object sender, EventArgs e)
        {
            if (DataGridView.SelectedRows.Count < 1)
            {
                MessageBox.Show("Vous devez sélectionner une ligne !", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var row = DataGridView.SelectedRows[0];
            var nic = new NicModel
            {
                Id = (int)row.Cells["IdDgvTxtBoxCol"].Value,
                Name = row.Cells["NamdDgvTxtBoxCol"].Value.ToString(),
                Surname = row.Cells["SurnameDgvTxtBoxCol"].Value.ToString(),
                Height = (int)row.Cells["HeightDgvTxtBoxCol"].Value,
                Profession = row.Cells["ProfessionDgvTxtBoxCol"].Value.ToString(),
                BornDate = DateTime.Parse(row.Cells["BornDateDgvTxtBoxCol"].Value.ToString()),
                BornPlace = row.Cells["BornPlaceDgvTxtBoxCol"].Value.ToString(),
                Gender = row.Cells["GenderDgvTxtBoxCol"].Value.ToString().StartsWith("M")
                    ? Gender.male
                    : Gender.female,
                FatherName = row.Cells["FatherNameDgvTxtBoxCol"].Value.ToString(),
                MotherName = row.Cells["MotherNameDgvTxtBoxCol"].Value.ToString(),
                IssueDate = DateTime.Parse(row.Cells["IssueDateDgvTxtBoxCol"].Value.ToString()),
                ExpiredDate = DateTime.Parse(row.Cells["ExpiredDateDgvTxtBoxCol"].Value.ToString()),
                Photo = Utils.Utils.ImageToByteArray((Image)row.Cells["PictureDgvImgCol"].Value)
            };
            var nicFrm = new NicFrm(nic);
            nicFrm.ShowDialog();
        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            if (DataGridView.SelectedRows.Count < 1)
            {
                MessageBox.Show("Vous devez sélectionner une ligne !", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var dialog = MessageBox.Show(
                "La suppression sera définitive.\nEtes-vous sûr de vouloir supprimer cette carte d'identité ?", 
                "Attention", 
                MessageBoxButtons.YesNo, 
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);
            if (dialog == DialogResult.No)
            {
                return;
            }

            var id = (int)DataGridView.SelectedRows[0].Cells["IdDgvTxtBoxCol"].Value;
            var nicController = new NicController();
            var resId = nicController.Delete(id);
            if (resId == null)
            {
                MessageBox.Show("Une erreur s'est produite !", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Carte d'identité supprimée avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadNicList();
        }
    }
}
