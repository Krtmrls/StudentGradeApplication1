using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace StudentGradeApplication
{
    public partial class Name : Form
    {
        public Name()
        {
            InitializeComponent();
        }

        

  
private void button1_Click(object sender, EventArgs e)
        {
            string name = txtName.Text;

            double eng, math, sci, fil, his;

            // Validate numeric inputs
            if (!(double.TryParse(txtEnglish.Text, out eng) &&
                  double.TryParse(txtMath.Text, out math) &&
                  double.TryParse(txtScience.Text, out sci) &&
                  double.TryParse(txtFilipino.Text, out fil) &&
                  double.TryParse(txtHistory.Text, out his)))
            {
                MessageBox.Show("Please enter valid numeric grades for all subjects.",
                                "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Compute average
            double average = (eng + math + sci + fil + his) / 5;

            // Determine result
            string result = average >= 75 ? "The student passed." : "The student failed.";

            // Display output
            lblOutput.Text = $"{result}\nThe general average of {name} is {average:F2}.";
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }
    }
}

