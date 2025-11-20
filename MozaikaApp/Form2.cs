using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace MozaikaApp
{
    public partial class Form2 : Form
    {
        public DBConnection database { get; set; }

        public string Role { get; set; }

        public Form2()
        {
            InitializeComponent();
        }

        private void OpenTable(string nameTable)
        {
            Form3 form3 = new Form3();
            form3.database = database;
            form3.selectedTable = nameTable;
            form3.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (sender == button1)
            {
                OpenTable("Заказы");
            }
            else
            {
                OpenTable("Товары");
            }
            

        }

        private void Form2_Load(object sender, EventArgs e)
        {
            if (Role == "Авторизированный клиент")
            {
                button2.Visible = true;
                button1.Enabled = false;
                button1.Visible = false;
            }
            else if(Role == "Менеджер" || Role == "Администратор")
            {
                button2.Visible = true;
                button1.Enabled = true;
                button1.Visible = true;
            }
        }
    }
}
