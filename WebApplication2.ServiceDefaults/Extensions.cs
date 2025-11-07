using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
namespace collageinfowebsite
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            string name = TextBox1.Text; string email = TextBox2.Text; string mobileno = TextBox3.Text; string gender = "";
            if (RadioButton1.Checked == true) gender
            = "Male";
            else if (RadioButton2.Checked == true) gender = "Female"; string userid =
            TextBox4.Text; string password = TextBox5.Text; string confirmpassword
            = TextBox6.Text;

            TextBox7.Text = name + Environment.NewLine + email + Environment.NewLine + gender + Environment.NewLine + userid + Environment.NewLine + password + Environment.NewLine + confirmpassword;
        }
    }
}

