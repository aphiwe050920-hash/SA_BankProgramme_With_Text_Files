using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace SA_BankProgramme_With_Text_Files
{
    public partial class frmValidationCheck : Form
    {
        public frmValidationCheck()
        {
            InitializeComponent();
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            //declaring variables
            string acc, initials,lineRec="",Message,Message1;
            string[]Array=new string[3];

            //user input
            acc=txtBankNumber.Text;
            initials=txtInitials.Text;

            //process
            StreamReader w = new StreamReader(@"C:\Users\S.A mkhize\Documents\Visual Studio 2022\BankDetails.txt");

            using (w)//open stream
            {
                Message = " Welcome " + initials;
               Message1 = "Logging unsuccessful";
               lineRec=w.ReadLine();//reading first line from stream
                MessageBox.Show(Message1);
                while (lineRec != null)
                {
                    Array = lineRec.Split('\t');//spliting line
                    if (acc == Array[0])//checking
                    {
                        MessageBox.Show(Message, "Notification");
                    }
                   
                   lineRec=w.ReadLine();
                }
                //if (acc != Array[0])
                //{
                //    MessageBox.Show(Message1);
                //}
            }
        }
    }
}
