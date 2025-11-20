using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MozaikaApp
{
    public partial class Form1 : Form
    {
        DBConnection database = new DBConnection();
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string log = textBox1.Text;
            string password = textBox2.Text;

            if (string.IsNullOrWhiteSpace(log) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Заполните поля!", "Ошибка заполнения полей", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            database.SetConnection();

            SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
            DataTable dt = new DataTable();

            string queryString = $"use DBShoes; select Логин, Роль from Пользователи where Логин = '{log}' and Пароль = '{password}'";

            SqlCommand command = new SqlCommand(queryString, database.getConnection());

            try
            {
                sqlDataAdapter.SelectCommand = command;
                sqlDataAdapter.Fill(dt);

                string role = dt.Rows[0]["Роль"].ToString();

                if (dt.Rows.Count == 1)
                {
                    MessageBox.Show("Вы успешно зашли в систему!", "Вход", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Form2 form2 = new Form2();
                    form2.database = database;
                    form2.Role = role;
                    form2.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Неправильный логин или пароль. Или аккаунт не существует!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
