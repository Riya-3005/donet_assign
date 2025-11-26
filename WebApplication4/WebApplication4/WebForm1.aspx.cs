using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace WebApplication4
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        public class Person
        {
            public string Name;
            public int Age;

            public Person()
            {
                Name = "Riya";
                Age = 22;
            }

            
            public Person(string name, int age)
            {
                Name = name;
                Age = age;
            }

            public string DisplayPerson()
            {
                string str = "Name: " + Name + "  Age: " + Age;
                return str;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string name = TextBox1.Text;
            int age;
            if (int.TryParse(TextBox2.Text, out age))
            {
                Person p = new Person(name, age);
                Label1.Text=p.DisplayPerson();
            }
            else
            {
                Label1.Text = "please enter a valid age!!";
            }
        }
    }
}