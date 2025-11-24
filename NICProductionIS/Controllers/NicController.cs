using NICProductionIS.Models;
using NICProductionIS.Utils;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NICProductionIS.Controllers
{
    public class NicController
    {
        public NicModel Insert(NicModel model)
        {
            try
            {
                var conn = new NpgsqlConnection(DatabaseUtils.ConnectionString);
                conn.Open();
                string query = @"
INSERT INTO public.""NicTable""(
	 name, surname, ""fatherName"", ""motherName"", height, ""bornPlace"", ""bornDate"", profession, photo, gender, ""issueDate"", ""expiredDate"")
	VALUES ( @name, @surname, @fatherName, @motherName, @height, @bornPlace, @bordDate, @profession, @photo, @gender, @issueDate, @expiredDate);
";
                var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@name", model.Name);
                cmd.Parameters.AddWithValue("@surname", model.Surname);
                cmd.Parameters.AddWithValue("@fatherName", model.FatherName);
                cmd.Parameters.AddWithValue("@motherName", model.MotherName);
                cmd.Parameters.AddWithValue("@height", model.Height);
                cmd.Parameters.AddWithValue("@bornPlace", model.BornPlace);
                cmd.Parameters.AddWithValue("@bordDate", model.BornDate);
                cmd.Parameters.AddWithValue("@profession", model.Profession);
                cmd.Parameters.AddWithValue("@photo", model.Photo);
                cmd.Parameters.AddWithValue("@gender", model.Gender == Gender.male ? 'M' : 'F');
                cmd.Parameters.AddWithValue("@issueDate", model.IssueDate);
                cmd.Parameters.AddWithValue("@expiredDate", model.ExpiredDate);

                cmd.ExecuteNonQuery();

                conn.Close();

                return model;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.Message);
                return null;
            }
        }
        public List<NicModel> GetAll()
        {
            try
            {
                var conn = new NpgsqlConnection(DatabaseUtils.ConnectionString);
                conn.Open();
                string query = @"SELECT ""id"", ""name"", ""surname"", ""fatherName"", ""motherName"", ""height"", ""bornPlace"", ""bornDate"", ""profession"", ""photo"", ""gender"", ""issueDate"", ""expiredDate"" From public.""NicTable"";";

                var cmd = new NpgsqlCommand(query, conn);
                var reader = cmd.ExecuteReader();
                List<NicModel> nics = new List<NicModel>();
                while (reader.Read())
                {
                    var nic = new NicModel();
                    nic.Id = reader.GetInt32(0);
                    nic.Name = reader.GetString(1);
                    nic.Surname = reader.GetString(2);
                    nic.FatherName = reader.GetString(3);
                    nic.MotherName = reader.GetString(4);
                    nic.Height = reader.GetInt32(5);
                    nic.BornPlace = reader.GetString(6);
                    nic.BornDate = reader.GetDateTime(7);
                    nic.Profession = reader.GetString(8);
                    nic.Photo = (byte[])reader[9];
                    nic.Gender = reader.GetChar(10) == 'M' ? Gender.male : Gender.female;
                    nic.IssueDate = reader.GetDateTime(11);
                    nic.ExpiredDate = reader.GetDateTime(12);
                    nics.Add(nic);
                }
                conn.Close();
                return nics;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.Message);
                return null;
            }
        }

        public NicModel Update(NicModel model)
        {
            try
            {
                var conn = new NpgsqlConnection(DatabaseUtils.ConnectionString);
                conn.Open();
                string query = @"
UPDATE public.""NicTable""
SET name = @name,
    surname = @surname,
    ""fatherName"" = @fatherName,
    ""motherName"" = @motherName,
    height = @height,
    ""bornPlace"" = @bornPlace,
    ""bornDate"" = @bordDate,
    profession = @profession,
    photo = @photo,
    gender = @gender
WHERE id = @id;";
                var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@name", model.Name);
                cmd.Parameters.AddWithValue("@surname", model.Surname);
                cmd.Parameters.AddWithValue("@fatherName", model.FatherName);
                cmd.Parameters.AddWithValue("@motherName", model.MotherName);
                cmd.Parameters.AddWithValue("@height", model.Height);
                cmd.Parameters.AddWithValue("@bornPlace", model.BornPlace);
                cmd.Parameters.AddWithValue("@bordDate", model.BornDate);
                cmd.Parameters.AddWithValue("@profession", model.Profession);
                cmd.Parameters.AddWithValue("@photo", model.Photo);
                cmd.Parameters.AddWithValue("@gender", model.Gender == Gender.male ? 'M' : 'F');
                cmd.Parameters.AddWithValue("@id", model.Id);

                cmd.ExecuteNonQuery();

                conn.Close();

                return model;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.Message);
                return null;
            }
        }

        public int? Delete(int id)
        {
            try
            {
                var conn = new NpgsqlConnection(DatabaseUtils.ConnectionString);
                conn.Open();
                string query = @"DELETE FROM public.""NicTable"" WHERE id = @id;";
                var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);

                cmd.ExecuteNonQuery();

                conn.Close();

                return id;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.Message);
                return null;
            }
        }
    }
}
