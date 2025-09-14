using System;
using System.IO;
using System.Windows.Forms;

namespace SA_BankProgramme_With_Text_Files
{
    public partial class frmTransactions : Form
    {
        public frmTransactions()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnPerfom_Click(object sender, EventArgs e)
        {
            //declare variables
            int Camount;
            double amount, Total = 0.0d;
            string password, LineReader;
            string[] array = new string[3];


            //input
            amount = double.Parse(txtAmount.Text);
            password = txtPassword.Text;

            //processing
            StreamReader r = new StreamReader(@"C:\Users\S.A mkhize\Documents\Visual Studio 2022\BankDetails.txt");//instantiated
            using (r)//opened my stream
            {
                LineReader = r.ReadLine();//red the first line of the text file
                while (LineReader != null) //serves as condition to check
                {
                    array = LineReader.Split('\t');//splitting text file lines
                    Camount = int.Parse(array[1]);
                    if (radDeposit.Checked)
                    {
                        Total = Camount + amount;
                    }
                    else if (radWithdraw.Checked)
                    {
                        Total = Camount - amount;
                    }

                    if (array[2] == password)
                    {
                        StreamWriter w = new StreamWriter(@"C:\Users\S.A mkhize\Documents\Visual Studio 2022\Transactions.txt", true);
                        using (w)//openning my StreamWriter 
                        {
                            w.Write("Bank Account Number (" + array[0] + ")" + "\n" + "Password (" + array[2] + ")" + "\n" + "Current Amount (R " + array[1] + ")" + "\n" + "Final Amount (R " + Total + ")" + "\n\n");
                        }
                        MessageBox.Show("Transaction saved", "Notification");
                    }
                    //else if (array[2] != password)
                    //{
                    //    MessageBox.Show("information is incorrect!!");
                    //}


                    LineReader = r.ReadLine();
                }






            }
















        }
    }
}
