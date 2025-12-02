using NICProductionIS.Controllers;
using NICProductionIS.Models;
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
        private int NicIdToUpdate = -1;

        public NicFrm()
        {
            InitializeComponent();
        }

        public NicFrm(NicModel nic)
        {
            InitializeComponent();
            InitializeFields(nic);
        }

        private void InitializeFields(NicModel nic)
        {
            NicIdToUpdate = nic.Id;
            TitleLbl.Text = "Formulaire de modification d'une carte nationale d'identité";

            NameTxtBox.Text = nic.Name;
            SurnameTxtBox.Text = nic.Surname;
            BornPlaceTxtBox.Text = nic.BornPlace;
            ProfessionTxtBox.Text = nic.Profession;
            BornDateTimePiker.Value = nic.BornDate;
            HeightNumericUD.Value = nic.Height;
            MotherNameTxtBox.Text = nic.MotherName;
            FatherNameTxtBox.Text = nic.FatherName;
            PictureBox.Image = Utils.Utils.ByteArrayToImage(nic.Photo);
            if (nic.Gender == Gender.male)
            {
                MaleRadioBtn.Checked = true;
            }
            else
            {
                FemaleRadioBtn.Checked = true;
            }
            IssueDateTimePicker.Value = nic.IssueDate;
            IssueDateTimePicker.Enabled = false;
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
            var dataForm = new Models.NicModel(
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
                );

            NicModel nic = null;
            var forCreate = NicIdToUpdate == -1;
            if (forCreate)
            {
                nic = nicController.Insert(dataForm);
            }
            else
            {
                dataForm.Id = NicIdToUpdate;
                nic = nicController.Update(dataForm);
            
        }
            NotifyIssue(nic, forCreate);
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

        private void NotifyIssue(NicModel nic, bool forCreate)
        {
            if (nic == null)
            {
                MessageBox.Show("Une erreur est survenue !", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ClearFields();
            if (forCreate)
            {
                MessageBox.Show("Carte d'identité enregistrée avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            MessageBox.Show("Carte d'identité modifiée avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}
