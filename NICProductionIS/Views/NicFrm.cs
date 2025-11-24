using NICProductionIS.Controllers;
using NICProductionIS.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NICProductionIS
{
    public partial class NicFrm : Form
    {
        public NicFrm()
        {
            InitializeComponent();
        }

        private void PictureBox_Click(object sender, EventArgs e)
        {
            OpenFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            if (OpenFileDialog.ShowDialog() == DialogResult.OK)
            {
                // Afficher l’image dans le PictureBox
                PictureBox.Image = Image.FromFile(OpenFileDialog.FileName);

                // Optionnel : stocker le chemin du fichier
                //txtImagePath.Text = OpenFileDialog.FileName;
            }
        }

        private void SubmitBtn_Click(object sender, EventArgs e)
        {
            var errors = ValidateFields();
            if (!string.IsNullOrEmpty(errors))
            {
                MessageBox.Show(errors, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var nicController = new NicController();
            var fatherName = FatherNameTxtBox.Text.Trim();
            var motherName = MotherNameTxtBox.Text.Trim();
            var nic = nicController.Insert(new Models.NicModel(
                name: NameTxtBox.Text.Trim(),
                surname: SurnameTxtBox.Text.Trim(),
                bornPlace: BornPlaceTxtBox.Text.Trim(),
                bornDate: BornDateTimePiker.Value,
                profession: ProfessionTxtBox.Text.Trim(),
                gender: MaleRadioBtn.Checked ? Models.Gender.male : Models.Gender.female,
                fatherName: string.IsNullOrEmpty(fatherName) ? null : fatherName,
                motherName: string.IsNullOrEmpty(motherName) ? null : motherName,
                height: (int)HeightNumericUD.Value,
                photo: Utils.Utils.ImageToByteArray(PictureBox.Image),
                issueDate: IssueDateTimePicker.Value,
                expiredDate: IssueDateTimePicker.Value.AddYears(10)
                ));

            if (nic == null)
            {
                MessageBox.Show("Une erreur est survenue !", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ClearFields();
            MessageBox.Show("Carte d'identité enregistrée avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            
        }

        private string ValidateFields()
        {
            List<string> errors = new List<string>();

            if (string.IsNullOrEmpty(NameTxtBox.Text.Trim()))
            {
                errors.Add("Le nom est obligatoire !");
            }

            if (string.IsNullOrEmpty(SurnameTxtBox.Text.Trim()))
            {
                errors.Add("Le prenom est obligatoire !");
            }

            if (string.IsNullOrEmpty(ProfessionTxtBox.Text.Trim()))
            {
                errors.Add("La profession est obligatoire !");
            }

            if (string.IsNullOrEmpty(BornPlaceTxtBox.Text.Trim()))
            {
                errors.Add("Le lieu de naissance est obligatoire !");
            }

            if (PictureBox.Image == null)
            {
                errors.Add("La photo est obligatoire !");
            }

            return string.Join("\n", errors);
        }

        private void ClearFields()
        {
            NameTxtBox.Text = string.Empty;
            SurnameTxtBox.Text = string.Empty;
            ProfessionTxtBox.Text = string.Empty;
            FatherNameTxtBox.Text = string.Empty;
            MotherNameTxtBox.Text = string.Empty;
            BornPlaceTxtBox.Text = string.Empty;
            HeightNumericUD.Value = 100;
            //IssueDateTimePicker.Value = DateTime.Now;
            //BornDateTimePiker.Value = DateTime.Now;
            PictureBox.Image = null;
            MaleRadioBtn.Checked = true;
        }
    }
}
