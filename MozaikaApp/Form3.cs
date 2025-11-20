using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MozaikaApp
{
    public partial class Form3 : Form
    {

        public DBConnection database { get; set; }
        public string selectedTable { get; set; }


        public Form3()
        {
            InitializeComponent();

            tabControl1.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabControl1.Appearance = TabAppearance.Normal;
            tabControl1.ItemSize = new Size(0, 1);
            tabControl1.SizeMode = TabSizeMode.Fixed;
            tabControl1.Multiline = true;
        }
        

        private void ShowTable(string table, DataGridView dgw)
        {

            string queryString;

            database.openConnection();

            queryString = $"use DBShoes; select * from {table}";
          
            SqlCommand command = new SqlCommand(queryString, database.getConnection());

            SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataTable dt = new DataTable();

            adapter.Fill(dt);
            
            dgw.DataSource = dt;
            database.closeConnection();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            if (selectedTable == "Заказы")
            {
                tabControl1.SelectedTab = tabPage1;
                ShowTable("Заказы", dataGridView1);
            }
            else if (selectedTable == "Товары")
            {
                tabControl1.SelectedTab = tabPage2;
                ShowTable("Товар", dataGridView2);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
        
    
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int id = 0;
            DataGridView dwg;

            if (selectedTable == "Заказы")
            {
                id = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);
                dwg = dataGridView1;
            }
            else if (selectedTable == "Товары")
            {
                id = Convert.ToInt32(dataGridView2.CurrentRow.Cells[0].Value);
            }
            
            if (id != 0)
            {
                string queryString;

                database.openConnection();

                queryString = $"use DBShoes; delete from {selectedTable} where id = {id}";

                SqlCommand command = new SqlCommand(queryString, database.getConnection());

                database.closeConnection();


                if (selectedTable == "Заказы")
                {
                    ShowTable("Заказы", dataGridView1);
                }
                else if (selectedTable == "Товары")
                {
                    ShowTable("Товар", dataGridView2);
                }
            }
            else
            {
                MessageBox.Show("Ошибка удаления!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
           
        }

        private void button4_Click(object sender, EventArgs e)
        {
            //int id;

            //if (selectedTable == "Заказы")
            //{
            //    id = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);
            //}
            //else if (selectedTable == "Товары")
            //{
            //    id = Convert.ToInt32(dataGridView2.CurrentRow.Cells[0].Value);
            //}
            
        }
    }
}
