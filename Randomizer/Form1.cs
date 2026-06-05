using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Randomizer
{
    public partial class Form1 : Form
    {
        Randomizer randomizer = new Randomizer();
        int Start = 0, End = 0;
        decimal Add_Element = 0;
        //List<string> word_list = new List<string>();
        bool Has_nums = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void Start_text_box_TextChanged(object sender, EventArgs e)
        {
            try
            {
                Start = Convert.ToInt32(Start_text_box.Text);
            }
            catch
            {

            }
        }

        private void End_text_box_TextChanged(object sender, EventArgs e)
        {
            try
            {
                End = Convert.ToInt32(End_text_box.Text);
            }
            catch
            {

            }
        }

        private void Generator_Result_Click(object sender, EventArgs e)
        {
            if (Start_text_box.Text != string.Empty && End_text_box.Text != string.Empty)
                try
                {
                    Result_text_box.Text = randomizer.Num_Generator(Start, End).ToString();
                }
                catch
                {
                    MessageBox.Show("Ошибка заполнения", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            else
                MessageBox.Show("Поля пустые", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void Enter_Element_TextChanged(object sender, EventArgs e)
        {
            try
            {
                Add_Element = Convert.ToDecimal(Enter_Element.Text);
            }
            catch (FormatException)
            {
                Enter_Element.Text = string.Empty;
            }
            catch
            {

            }
        }

        private void Add_num_Click(object sender, EventArgs e)
        {
            if (Enter_Element.Text != string.Empty)
            {
                Nums_list.Items.Add(Add_Element);
                Enter_Element.Clear();
            }
            else
                MessageBox.Show("Поле пустое", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void Remove_Number_Click(object sender, EventArgs e)
        {
            Nums_list.Items.Remove(Nums_list.SelectedItem);
        }

        private void Clear_Result_Click(object sender, EventArgs e)
        {
            Result_text_box_2.Clear();
        }

        private void Generate_Word_button_Click(object sender, EventArgs e)
        {
            int Index = Chose_language.SelectedIndex;

            if (Index > -1)
            {
                switch (Index)
                {
                    case 0:
                        Random_word_text_box.Text = randomizer.Word_Generator("Russian");
                        break;

                    case 1:
                        Random_word_text_box.Text = randomizer.Word_Generator("English");
                        break;

                    case 2:
                        Random_word_text_box.Text = randomizer.Word_Generator("Russian_and_English");
                        break;
                }
            }
            else
            {
                MessageBox.Show("Выберете язык", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Select_random_num_button_Click(object sender, EventArgs e)
        {
            if (Nums_list.Items.Count > 0)
                Result_text_box_2.Text = Nums_list.Items[randomizer.Select_Num(0, Nums_list.Items.Count)].ToString();
            else
                MessageBox.Show("Список пуст добавьте какое-либо число", "Пустой список", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void Clear_Result2_Click(object sender, EventArgs e)
        {
            Word_list_result_text_box.Clear();
        }

        private void Remove_word_from_list_button_Click(object sender, EventArgs e)
        {
            Word_list.Items.Remove(Word_list.SelectedItem);
        }


        private void Add_word_to_list_text_box_TextChanged(object sender, EventArgs e)
        {
            Has_nums = false;
            for (int i = 0; i < Add_word_to_list_text_box.Text.ToCharArray().Length; i++)
            {
                if (char.IsDigit(Add_word_to_list_text_box.Text.ToCharArray()[i]) == true)
                    Has_nums = true;
            }

            if (Has_nums == true)
                Add_word_to_list_text_box.Text = string.Empty;
        }

        private void Chose_random_word_button_Click(object sender, EventArgs e)
        {
            try
            {
                Word_list_result_text_box.Text = randomizer.Word_Selection(Word_list);
            }
            catch (ArgumentOutOfRangeException)
            {
                MessageBox.Show("Список пуст", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void Add_word_to_list_button_Click(object sender, EventArgs e)
        {
            if (Add_word_to_list_text_box.Text != string.Empty)
            {
                if (Has_nums == false)
                {
                    Word_list.Items.Add(Add_word_to_list_text_box.Text);
                }
            }
            else
                MessageBox.Show("Поле пустое", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

            Add_word_to_list_text_box.Clear();
        }

        private void Drop_coin_button_Click(object sender, EventArgs e)
        {
            Drop_coin_result.Text = randomizer.Drop_coin();
        }

        private void Drop_cube_button_Click(object sender, EventArgs e)
        {
            Drop_cube_Result.Text = randomizer.Drop_cube().ToString();
        }

        private void Generate_Country_Button_Click(object sender, EventArgs e)
        {
            Generate_Country_Result.Text = randomizer.Generate_Country();
        }

        private void Generate_city_button_Click(object sender, EventArgs e)
        {
            Generate_city_text_box.Text = randomizer.Generate_City();
        }

        private void Give_a_answer_Click(object sender, EventArgs e)
        {
            if (User_Question.Text != string.Empty)
            {
                switch (randomizer.Give_a_answer())
                {
                    case 1:
                        Answer_label.Text = "Да";
                        break;

                    case 2:
                        Answer_label.Text = "Нет";
                        break;
                }
            }
            else
                MessageBox.Show("Поле пустое", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void Generate_Animal_button_Click(object sender, EventArgs e)
        {
            Generate_animal_text_box.Text = randomizer.Generate_Animal();
        }

        private void Generate_Profession_button_Click(object sender, EventArgs e)
        {
            Generate_Proffesion_text_box.Text = randomizer.Generate_Profession();
        }
    }
}