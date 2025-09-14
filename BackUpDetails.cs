using System.Windows.Forms;
using System.IO;

namespace SA_BankProgramme_With_Text_Files
{
    public partial class frmBackUpDetails : Form
    {
        public frmBackUpDetails()
        {
            InitializeComponent();
        }

        private void frmBackUpDetails_Load(object sender, System.EventArgs e)
        {

        }

        private void btnBackUpDetails_Click(object sender, System.EventArgs e)
        {
            StreamReader r = new StreamReader(@"C:\Users\S.A mkhize\Documents\Visual Studio 2022\BackUpTextFile.txt");
            using (r)
            {
                string line = r.ReadLine();
                while (line != null)
                {
                    lstBackUpOutput.Items.Add(line);
                    r.ReadLine();
                }
            }
        }
    }
}
