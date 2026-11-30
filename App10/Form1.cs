using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;


namespace App10
{
    public partial class Form1 : Form
    {
        MySqlConnection connection = new MySqlConnection();
        DataSet myDS = new DataSet();
        MySqlDataAdapter myDA;

        int recCount;
        int resPOS;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string connectionString = @"server=localhost;user id=root;password=;database=student_db";
            connection = new MySqlConnection(connectionString);
            connection.Open();
            MessageBox.Show(connection.State.ToString());


            this.getAllRecords();
            txtid.Text = myDS.Tables["myTBL"].Rows[0][0].ToString();
            txtname.Text = myDS.Tables["myTBL"].Rows[0][1].ToString();
            txtcourse.Text = myDS.Tables["myTBL"].Rows[0][2].ToString();
            txtbatch.Text = myDS.Tables["myTBL"].Rows[0][3].ToString();
            txtaddress.Text = myDS.Tables["myTBL"].Rows[0][4].ToString();
            connection.Close();
        }

        private void btnconnect_Click(object sender, EventArgs e)
        {


        }


        private void getAllRecords()
        {
            String getAllSQL = "SELECT*FROM student_info";
            myDA = new MySqlDataAdapter(getAllSQL, connection);
            myDS.Tables.Clear();
            myDA.Fill(myDS, "myTBL");

            recCount = myDS.Tables["myTBL"].Rows.Count;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (connection.State == ConnectionState.Closed)
            {
                connection.Open();
                string insertSQL = "INSERT INTO student_info VALUES(" + txtid.Text + ",'" + txtname.Text + "','" + txtbatch.Text + "','"
                    + txtcourse.Text + "','" + txtaddress.Text + "')";

                MySqlCommand sqlcmd = new MySqlCommand(insertSQL, connection);
                sqlcmd.ExecuteNonQuery();
                MessageBox.Show("New Record Added!","sandini");


                this.getAllRecords();
                this.calltoDGV();

            }
            else
            {

            }
        }
        public void recordcallFormDB()
        {
            txtid.Text = myDS.Tables["myTBL"].Rows[resPOS][0].ToString();
            txtname.Text = myDS.Tables["myTBL"].Rows[resPOS][1].ToString();
            txtcourse.Text = myDS.Tables["myTBL"].Rows[resPOS][2].ToString();
            txtbatch.Text = myDS.Tables["myTBL"].Rows[resPOS][3].ToString();
            txtaddress.Text = myDS.Tables["myTBL"].Rows[resPOS][4].ToString();
        }
        private void btnnext_Click(object sender, EventArgs e)
        {
            resPOS++;
            if (resPOS <= recCount - 1)
            {
                this.recordcallFormDB();
            }
            else
            {
                DialogResult respond = MessageBox.Show("You are in the last record. \nDo you want to move to" +
                    "first Record? Are you sure?", "Next", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button1);
                if (respond == DialogResult.Yes)
                {
                    resPOS = 0;
                    this.recordcallFormDB();
                }
                else
                {

                }
            }
        }

        private void clear()
        {
            txtid.Text = "";
            txtname.Text = "";
            txtbatch.Text = "";
            txtcourse.Text = "";
            txtaddress.Text = "";
        }


        private void btnprevious_Click(object sender, EventArgs e)
        {
            resPOS--;
            if (resPOS >= 0)
            {
                this.recordcallFormDB();
            }
            else
            {
                DialogResult respond = MessageBox.Show("You are in the first record.\nDo you want to move to" +
                    "last Record?", "Previous", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button1);
                if (respond == DialogResult.Yes)
                {
                    resPOS = recCount - 1;
                    this.recordcallFormDB();
                }
                else
                {
                    resPOS = 0;
                }
            }

        }

        private void btnfirst_Click(object sender, EventArgs e)
        {
            txtid.Text = myDS.Tables["myTBL"].Rows[0][0].ToString();
            txtname.Text = myDS.Tables["myTBL"].Rows[0][1].ToString();
            txtcourse.Text = myDS.Tables["myTBL"].Rows[0][2].ToString();
            txtbatch.Text = myDS.Tables["myTBL"].Rows[0][3].ToString();
            txtaddress.Text = myDS.Tables["myTBL"].Rows[0][4].ToString();
        }

        private void btnlast_Click(object sender, EventArgs e)
        {
            txtid.Text = myDS.Tables["myTBL"].Rows[recCount - 1][0].ToString();
            txtname.Text = myDS.Tables["myTBL"].Rows[recCount - 1][1].ToString();
            txtcourse.Text = myDS.Tables["myTBL"].Rows[recCount - 1][2].ToString();
            txtbatch.Text = myDS.Tables["myTBL"].Rows[recCount - 1][3].ToString();
            txtaddress.Text = myDS.Tables["myTBL"].Rows[recCount - 1][4].ToString();
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            DialogResult = MessageBox.Show("Do you really want to update this selected record.Are you sure?", "Update",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (DialogResult == DialogResult.Yes)
            {
                if (connection.State != ConnectionState.Open)
                {
                    connection.Open();
                }

                string updateSQL = "UPDATE student_info SET stName = '" + txtname.Text.Trim() + "',Batch='" + txtbatch.Text.Trim() + "',Course='" +
                    txtcourse.Text.Trim() + "',Address='" + txtaddress.Text.Trim() + "' WHERE ID='" + int.Parse(txtid.Text.Trim()) + "'";



                MessageBox.Show(updateSQL);

                MySqlCommand sqlcmd = new MySqlCommand(updateSQL, connection);

                sqlcmd.ExecuteNonQuery();

                MessageBox.Show("Record Updated!");
                this.clear();
                this.getAllRecords();
                this.calltoDGV();


                if (connection.State != ConnectionState.Closed)
                {
                    connection.Close();
                }
            }
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            DialogResult = MessageBox.Show("Do you really want to delete this selected record", "Delete",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (DialogResult == DialogResult.Yes)
            {
                if (connection.State != ConnectionState.Open)
                {
                    connection.Open();
                }

                string deleteSQL = "DELETE FROM student_info WHERE ID='" + int.Parse(txtid.Text.Trim()) + "'";

                MySqlCommand sqlcmd = new MySqlCommand(deleteSQL, connection);

                sqlcmd.ExecuteNonQuery();

                MessageBox.Show("Record Deleted!");
                this.clear();
                this.getAllRecords();
                this.calltoDGV();


                if (connection.State != ConnectionState.Closed)
                {
                    connection.Close();
                }

            }
        }

        private void calltoDGV()
        {
            dgv.DataSource = myDS.Tables["myTBL"];

            dgv.Columns[0].HeaderText = "Student ID";
            dgv.Columns[1].HeaderText = "Full Name";
            dgv.Columns[2].HeaderText = "Batch";
            dgv.Columns[3].HeaderText = "Course";
            dgv.Columns[4].HeaderText = "Address";

            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        }



        private void btngrid_Click(object sender, EventArgs e)
        {
            if (connection.State != ConnectionState.Open)
            {
                connection.Open();
            }

            dgv.Refresh();
            this.calltoDGV();
            
            connection.Close();

        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowid = e.RowIndex;
            txtid.Text = dgv.Rows[rowid].Cells[1].Value.ToString();
            txtname.Text = dgv.Rows[rowid].Cells[2].Value.ToString();
            txtbatch.Text = dgv.Rows[rowid].Cells[3].Value.ToString();
            txtcourse.Text = dgv.Rows[rowid].Cells[4].Value.ToString();
            txtaddress.Text = dgv.Rows[rowid].Cells[5].Value.ToString();
        }

        private void btnsrows_Click(object sender, EventArgs e)
        {
            for(int x=0;x<=dgv.RowCount-1;x++)
            {
                bool val = Convert.ToBoolean(dgv.Rows[x].Cells[0].Value);
                if(val)
                {
                    MessageBox.Show(dgv.Rows[x].Cells[1].Value.ToString());
                }
            }
        }
    }
    }

