using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bakery_managmeny_system
{
    public partial class Bakery : Form
    {
        public Bakery()
        {
            InitializeComponent();
            DisplayElement("ProdTab", productsDGV);
            ClientBillDGV.ColumnCount = 5;

            ClientBillDGV.Columns[0].Name = "ID";
            ClientBillDGV.Columns[1].Name = "Product";
            ClientBillDGV.Columns[2].Name = "Quantity";
            ClientBillDGV.Columns[3].Name = "Price";
            ClientBillDGV.Columns[4].Name = "Total";
            DisplayElement("ProdTab", productsDGV);

        }
        private void label18_Click(object sender, EventArgs e)
        {
            Login obj = new Login();
            obj.Show();
            this.Hide();

        }
        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\User\Documents\BakeryMS.mdf;Integrated Security=True;Connect Timeout=30");
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {
            

        }
       

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tabPage4_Click(object sender, EventArgs e)
        {

        }

        private void label16_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 0;
            DisplayElement("CustTab", CustDGV);
        }

        private void label13_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 1;
            DisplayElement("ProdTab", productsDGV);
        }

        private void label17_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 2;
            DisplayElement("CategoryTab", CategoriesDGV);
        }

        private void label15_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 3;
            DisplayElement("ProdTab", BproductDGV);
            DisplayElement("STab", BillingDGV);
            GetCustomer();

        }

        private void label14_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 4;
        }
      

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }
        int GraTotal = 0;
        private void button11_Click(object sender, EventArgs e)
        {
            if (BProQutbtn.Text == "")
            {
                MessageBox.Show("Enter the Quantity!");
            }
            else
            {
                int qty = Convert.ToInt32(BProQutbtn.Text);
                int price = Convert.ToInt32(BProPricebtn.Text.Replace(" ", " "));
                int total = qty * price;

                ClientBillDGV.Rows.Add(
                    ClientBillDGV.Rows.Count,
                    BProNamebtn.Text,
                    qty,
                    price,
                    total);
                GraTotal = total;
            }
        }
        private void DisplayElement(string TName, DataGridView DGV)
        {
            Con.Open();
            String Query = "Select * From " + TName + "";
            SqlDataAdapter sda = new SqlDataAdapter(Query, Con);
            SqlCommandBuilder Builder = new SqlCommandBuilder(sda);
            var ds = new DataSet();
            sda.Fill(ds);
            DGV.DataSource = ds.Tables[0];
            Con.Close();

        }
        private void savebtn_Click(object sender, EventArgs e)
        {
            if (pronametb.Text == "" || pricetb.Text == "" || quantitytb.Text == "" || catcb.SelectedIndex == -1)
            {
                MessageBox.Show("Missing Information!!");
            }
            else
            {
                try
                {
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("Insert into prodtab(ProdName , ProdQut , ProdPrice , ProdCat ) values(@PN , @PQ , @PP , @PC) ", Con);
                    cmd.Parameters.AddWithValue("@PN", pronametb.Text);
                    cmd.Parameters.AddWithValue("@PC", catcb.SelectedIndex.ToString());
                    cmd.Parameters.AddWithValue("@PP", pricetb.Text);
                    cmd.Parameters.AddWithValue("@PQ", quantitytb.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Product Added Successfully !!! ");
                    Con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
        int Key = 0;
        private void productsDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            pronametb.Text = productsDGV.SelectedRows[0].Cells[1].Value.ToString();
            pricetb.Text = productsDGV.SelectedRows[0].Cells[2].Value.ToString();
            quantitytb.Text = productsDGV.SelectedRows[0].Cells[3].Value.ToString();
            catcb.Text = productsDGV.SelectedRows[0].Cells[4].Value.ToString();
            if (pronametb.Text == "")
            {
                Key = 0;
            }
            else
            {
                Key = Key = Convert.ToInt32(productsDGV.SelectedRows[0].Cells[0].Value.ToString());
            }
        }

        private void editbtn_Click(object sender, EventArgs e)
        {
            if (pronametb.Text == "" || pricetb.Text == "" || quantitytb.Text == "" || catcb.SelectedIndex == -1)
            {
                MessageBox.Show("Missing Information!!");
            }
            else
            {
                try
                {
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("Update prodTab set ProdName = @PN , ProdQut = @PQ , ProdPrice = @PP , ProdCat = @PC where ProdID = @PKey ", Con);
                    cmd.Parameters.AddWithValue("@PN", pronametb.Text);
                    cmd.Parameters.AddWithValue("@PC", catcb.SelectedIndex.ToString());
                    cmd.Parameters.AddWithValue("@PP", pricetb.Text);
                    cmd.Parameters.AddWithValue("@PQ", quantitytb.Text);
                    cmd.Parameters.AddWithValue("@PKey", Key);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Product Updated Successfully !!! ");
                    Con.Close();
                    DisplayElement("ProdTab", productsDGV);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void AddCbtn_Click(object sender, EventArgs e)
        {
            if (Cnametbtn.Text == "" || Cphonebtn.Text == "" || Caddressbtn.Text == "")
            {
                MessageBox.Show("Missing Information!!");
            }
            else
            {
                try
                {
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("Insert into CustTab(CustName , CustPhone , CustAddress ) values(@CN , @CP , @CA ) ", Con);
                    cmd.Parameters.AddWithValue("CN", Cnametbtn.Text);
                    cmd.Parameters.AddWithValue("@CP", Cphonebtn.Text);
                    cmd.Parameters.AddWithValue("@CA", Caddressbtn.Text);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Customer Added Successfully !!! ");
                    Con.Close();
                    DisplayElement("CustTab", CustDGV);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
        int CKey = 0;

        public SqlCommand SqlCommand { get; private set; }

        private void CustDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || CustDGV.Rows.Count == 0)
                return;

            DataGridViewRow row = CustDGV.Rows[e.RowIndex];

            Cnametbtn.Text = row.Cells[1].Value?.ToString();
            Cphonebtn.Text = row.Cells[2].Value?.ToString();
            Caddressbtn.Text = row.Cells[3].Value?.ToString();

            if (Cnametbtn.Text == "")
            {
                CKey = 0;
            }
            else
            {
                CKey = Convert.ToInt32(row.Cells[0].Value.ToString());
            }
        }

        private void DellCbtn_Click(object sender, EventArgs e)
        {
            if (CKey == 0)
            {
                MessageBox.Show("Select the Cutomer Data Delete!");
            }
            else
            {
                try
                {
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("Delete from CustTab where CustID=@PKey", Con);
                    cmd.Parameters.AddWithValue("@PKey", CKey);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Product Deleted Successfully ✅");
                    Con.Close();
                    Cnametbtn.Text = "";
                    Cphonebtn.Text = "";
                    Caddressbtn.Text = "";

                    CKey = 0;

                    DisplayElement("CustTab", CustDGV);


                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void dellbtn_Click(object sender, EventArgs e)
        {
            if (Key == 0)
            {
                MessageBox.Show("Select the Product to Delete!");
            }
            else
            {
                try
                {
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("Delete from ProdTab where ProdID=@PKey", Con);
                    cmd.Parameters.AddWithValue("@PKey", Key);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Product Deleted Successfully ✅");
                    Con.Close();
                    pronametb.Text = "";
                    pricetb.Text = "";
                    quantitytb.Text = "";
                    catcb.SelectedIndex = -1;
                    Key = 0;

                    DisplayElement("ProdTab", productsDGV);


                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void addcatbtn_Click(object sender, EventArgs e)
        {
            if (categoriestb.Text == "")
            {
                MessageBox.Show("Missing Information!!");
            }
            else
            {
                try
                {
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("Insert into CategoryTab(CatName) values( @CN )", Con);
                    cmd.Parameters.AddWithValue("@CN", categoriestb.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Category Added Successfully !!! ");
                    Con.Close();
                    DisplayElement("CategoryTab", CategoriesDGV);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
        private int CaKey = 0;
        private void dellcatbtn_Click(object sender, EventArgs e)
        {
            if (CaKey == 0)
            {
                MessageBox.Show("Select Categories was not Dell!!!");
            }
            else
            {
                try
                {
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("Delete from CategoryTab where CatID=@PKey", Con);
                    cmd.Parameters.AddWithValue("@PKey", CaKey);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Product Deleted Successfully ✅");
                    Con.Close();
                    categoriestb.Text = "";

                    CaKey = 0;

                    DisplayElement("CategoryTab", CategoriesDGV);


                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void editcatbtn_Click(object sender, EventArgs e)
        {
            if (categoriestb.Text == "")
            {
                MessageBox.Show("Missing Information!!");
            }
            else
            {
                try
                {
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("Update CategoryTab set CatName = @CN where CatID = @PKey ", Con);
                    cmd.Parameters.AddWithValue("@CN", categoriestb.Text);
                    cmd.Parameters.AddWithValue("@PKey", CaKey);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Category UpdateT Successfully !!! ");
                    Con.Close();
                    DisplayElement("CategoryTab", CategoriesDGV);
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void EditCbtn_Click(object sender, EventArgs e)
        {
            if (Cnametbtn.Text == "" || Cphonebtn.Text == "" || Caddressbtn.Text == "")
            {
                MessageBox.Show("Missing Information!!");
            }
            else
            {
                try
                {
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("Update CustTab set CustName = @CN , CustPhone = @CP , CustAddress = @CA  where CustID = @PKey ", Con);
                    cmd.Parameters.AddWithValue("@CN", Cnametbtn.Text);
                    cmd.Parameters.AddWithValue("@CP", Cphonebtn.Text);
                    cmd.Parameters.AddWithValue("@CA", Caddressbtn.Text);
                    cmd.Parameters.AddWithValue("@PKey", CKey);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Cutomer Data Updated Successfully !!! ");
                    Con.Close();
                    DisplayElement("CustTab", CustDGV);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void categoriestb_TextChanged(object sender, EventArgs e)
        {

        }

        private void pricetb_TextChanged(object sender, EventArgs e)
        {

        }

        private void CategoriesDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || CategoriesDGV.Rows.Count == 0)
                return;

            DataGridViewRow row = CategoriesDGV.Rows[e.RowIndex];

            categoriestb.Text = row.Cells[1].Value?.ToString();

            if (categoriestb.Text == "")
            {
                CaKey = 0;
            }
            else
            {
                CaKey = Convert.ToInt32(row.Cells[0].Value.ToString());
            }
        }
        int Bkey = 0;
        private void BproductDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pronametb_TextChanged(object sender, EventArgs e)
        {

        }

        private void BillingDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void BproductDGV_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = BproductDGV.Rows[e.RowIndex];

                BProNamebtn.Text = row.Cells[1].Value?.ToString();
                BProPricebtn.Text = row.Cells[3].Value?.ToString();

                if (BProNamebtn.Text == "")
                {
                    Bkey = 0;
                }
                else
                {
                    Bkey = Convert.ToInt32(row.Cells[0].Value.ToString());
                }
            }
        }
        private void GetCustomer()
        {
            Con.Open();
            SqlCommand cmd = new SqlCommand("Select CustId from CustTab ", Con);
            SqlDataReader rdr;
            rdr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("CustId", typeof(int));
            dt.Load(rdr);
            Billcb.ValueMember = "CustId";
            Billcb.DataSource = dt;
            Con.Close();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            BProNamebtn.Text = " ";
            BProPricebtn.Text = " ";
            BProQutbtn.Text = " ";

        }

        private void SaveBillbtn_Click(object sender, EventArgs e)
        {
            if (Billcb.SelectedIndex  == -1)
            {
                MessageBox.Show("Missing Information!!");
            }
            else
            {
                try
                {
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("Insert into STab(Customer , SAmount , SDate) values( @Cu , @SA, @SD )", Con);
                    cmd.Parameters.AddWithValue("@Cu", Billcb.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@SA", GraTotal);
                    cmd.Parameters.AddWithValue("@SD", DateTime.Today.Date);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Sales Added Successfully !!! ");
                    Con.Close();
                    DisplayElement("STab", BillingDGV);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
    }
}

