using System;
using System.IO;
using System.Windows.Forms;
using System.IO;    

namespace SA_BankProgramme_With_Text_Files
{
    public partial class frmBankProgramme : Form
    {
        public frmBankProgramme()
        {
            InitializeComponent();
        }

        private void btnValidation_Click(object sender, EventArgs e)
        {
            frmValidationCheck v = new frmValidationCheck();
            v.ShowDialog();
        }

        private void btnPerformTransactions_Click(object sender, EventArgs e)
        {
            frmTransactions t = new frmTransactions();
            t.ShowDialog();
        }

        private void btnAccountDetails_Click(object sender, EventArgs e)
        {
            frmViewDetails d = new frmViewDetails();
            d.ShowDialog();
        }

        private void btnReadBackUp_Click(object sender, EventArgs e)
        {
            frmBackUpDetails d = new frmBackUpDetails();
            d.ShowDialog();

           
        }

        private void btnBackUp_Click(object sender, EventArgs e)
        {
            StreamReader r = new StreamReader(@"C:\Users\S.A mkhize\Documents\Visual Studio 2022\Transactions.txt");
            using (r)
            {
                string line = r.ReadLine();
                while (line != null)
                {
                    StreamWriter w = new StreamWriter(@"C:\Users\S.A mkhize\Documents\Visual Studio 2022\BackUpTextFile.txt");
                    using (w)
                    {
                        w.WriteLine(line);
                    }
                    line = r.ReadLine();
                }
                MessageBox.Show("Back Up Text File Created", "Notice");
            }
        }
    }
}
