using Randomizer.Properties;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Randomizer
{
    internal class Randomizer
    {
        Random rnd = new Random();

        public decimal Num_Generator(int Start, int End)
        {
            decimal Result = 0;
            
            return Result = Convert.ToDecimal(rnd.Next(Start, End + 1));
        }

        public int Select_Num(int Start, int End)
        {
            int Result_index = 0;

            return Result_index = rnd.Next(Start, End);
        }

        public string Word_Generator(string Langauge)
        {
            string Word = string.Empty;
            List<string> words_list = new List<string>();
            FileStream fs;
            StreamReader sr;
            string temp_string = string.Empty;

            switch (Langauge)
            {
                case "Russian":
                    fs = new FileStream("Words_list\\Russian.txt", FileMode.Open, FileAccess.Read);
                    sr = new StreamReader(fs);

                    while (sr.EndOfStream == false)
                    {
                        temp_string = sr.ReadLine();
                        words_list.Add(temp_string);
                    }

                    sr.Close();
                    fs.Close();
                    break;

                case "English":
                    fs = new FileStream("Words_list\\English.txt", FileMode.Open, FileAccess.Read);
                    sr = new StreamReader(fs);

                    while (sr.EndOfStream == false)
                    {
                        temp_string = sr.ReadLine();
                        words_list.Add(temp_string);
                    }

                    sr.Close();
                    fs.Close();
                    break;

                case "Russian_and_English":
                    fs = new FileStream("Words_list\\Russian.txt", FileMode.Open, FileAccess.Read);
                    sr = new StreamReader(fs);

                    while (sr.EndOfStream == false)
                    {
                        temp_string = sr.ReadLine();
                        words_list.Add(temp_string);
                    }

                    sr.Close();
                    fs.Close();

                    fs = new FileStream("Words_list\\English.txt", FileMode.Open, FileAccess.Read);
                    sr = new StreamReader(fs);

                    while (sr.EndOfStream == false)
                    {
                        temp_string = sr.ReadLine();
                        words_list.Add(temp_string);
                    }

                    sr.Close();
                    fs.Close();
                    break;
            }

            return Word = words_list[rnd.Next(0, words_list.Count)];
        }

        public string Word_Selection(ListBox list)
        {
            string Word_Selected = string.Empty;
            return Word_Selected = list.Items[rnd.Next(0, list.Items.Count)].ToString();
        }

        public string Drop_coin()
        {
            string[] Coin_Result = { "Орёл", "Решка" };
            return Coin_Result[rnd.Next(0, Coin_Result.Length)];
        }

        public int Drop_cube()
        {
            int[] nums = {1,2,3,4,5,6};
            return nums[rnd.Next(0, nums.Length)];
        }

        public string Generate_Country()
        {
            List<string> Country_list = new List<string>();
            string Country_name = string.Empty;
            FileStream fs = new FileStream("Country_list\\Countreis.txt", FileMode.Open, FileAccess.Read);
            StreamReader sr = new StreamReader(fs);

            while (sr.EndOfStream == false)
            {
                Country_list.Add(sr.ReadLine());
            }

            sr.Close();
            fs.Close();

            return Country_name = Country_list[rnd.Next(0, Country_list.Count)];
        }

        public string Generate_City()
        {
            List<string> City_list = new List<string>();
            string City_name = string.Empty;
            FileStream fs = new FileStream("City_list\\Cities.txt", FileMode.Open, FileAccess.Read);
            StreamReader sr = new StreamReader(fs);

            while (sr.EndOfStream == false)
            {
                City_list.Add(sr.ReadLine());
            }

            sr.Close();
            fs.Close();

            return City_name = City_list[rnd.Next(0, City_list.Count)];
        }

        public short Give_a_answer()
        {
            return Convert.ToInt16(rnd.Next(1, 2 + 1));
        }

        public string Generate_Animal()
        {
            List<string> Animal_list = new List<string>();
            string Animal_name = string.Empty;
            FileStream fs = new FileStream("Animals_list\\Animals.txt", FileMode.Open, FileAccess.Read);
            StreamReader sr = new StreamReader(fs);

            while (sr.EndOfStream == false)
            {
                Animal_list.Add(sr.ReadLine());
            }

            sr.Close();
            fs.Close();

            return Animal_name = Animal_list[rnd.Next(0, Animal_list.Count)];
        }

        public string Generate_Profession()
        {
            List<string> Profession_list = new List<string>();
            string Profession_name = string.Empty;
            FileStream fs = new FileStream("Profession_list\\Professions.txt", FileMode.Open, FileAccess.Read);
            StreamReader sr = new StreamReader(fs);

            while (sr.EndOfStream == false)
            {
                Profession_list.Add(sr.ReadLine());
            }

            sr.Close();
            fs.Close();

            return Profession_name = Profession_list[rnd.Next(0, Profession_list.Count)];
        }
    }
}
