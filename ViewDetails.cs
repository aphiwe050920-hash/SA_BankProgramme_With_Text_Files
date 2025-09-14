using System;
using System.IO;
using System.Windows.Forms;

namespace SA_BankProgramme_With_Text_Files
{
    public partial class frmViewDetails : Form
    {
        public frmViewDetails()
        {
            InitializeComponent();
        }

        private void lblOutput_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnDetails_Click(object sender, EventArgs e)
        {
            string lineReader;

            StreamReader r = new StreamReader(@"C:\Users\S.A mkhize\Documents\Visual Studio 2022\Transactions.txt");
            using (r)
            {
                lineReader = r.ReadLine();
                while (lineReader != null)
                {
                    lstOutput.Items.Add(lineReader);
                    lineReader = r.ReadLine();
                }


            }
        }
    }
}
