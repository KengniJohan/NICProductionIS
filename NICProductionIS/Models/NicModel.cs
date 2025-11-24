using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NICProductionIS.Models
{
    public class NicModel
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Surname { get; set; }

        public string BornPlace { get; set; }

        public DateTime BornDate { get; set; }

        public string Profession { get; set; }

        public Gender Gender { get; set; }

        public string FatherName { get; set; }

        public string MotherName { get; set; }

        public int Height { get; set; }

        public byte[] Photo { get; set; }

        public DateTime IssueDate { get; set; }

        public DateTime ExpiredDate { get; set; }

        public NicModel()
        {
            
        }

        public NicModel(string name, string surname, string bornPlace, DateTime bornDate, string profession, Gender gender, string fatherName, string motherName, int height, byte[] photo, DateTime issueDate, DateTime expiredDate)
        {
            Name = name;
            Surname = surname;
            BornPlace = bornPlace;
            BornDate = bornDate;
            Profession = profession;
            Gender = gender;
            FatherName = fatherName;
            MotherName = motherName;
            Height = height;
            Photo = photo;
            IssueDate = issueDate;
            ExpiredDate = expiredDate;
        }
    }
}
