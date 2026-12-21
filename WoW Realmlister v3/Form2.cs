using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;
using WoW_Realmlister_v3.Properties;

namespace WoW_Realmlister_v3
{
    public partial class Form2 : Form
    {
        public Form2(string name, string realmlist, string rpath, string wpath, string args)
        {
            InitializeComponent();
            textBox1.Text = name;
            textBox2.Text = realmlist;
            textBox3.Text = rpath;
            textBox4.Text = wpath;
            textBox5.Text = args;

            this.name = name;
            this.realmlist = realmlist;
            this.rpath = rpath;
            this.wpath = wpath;
            this.args = args;

            button3.Visible = true;
        }

        public Form2()
        {
            InitializeComponent();
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            this.Dispose();
            this.Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            OpenFileDialog opdf = new OpenFileDialog();
            opdf.Filter = "Realmlist (.wtf)|realmlist.wtf";
            if (opdf.ShowDialog() == DialogResult.OK)
                textBox3.Text = opdf.FileName.ToString();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            OpenFileDialog opdf = new OpenFileDialog();
            opdf.Filter = "WoW Client (*.exe)|*.exe|All files (*.*)|*.*";
            if (opdf.ShowDialog() == DialogResult.OK)
                textBox4.Text = opdf.FileName.ToString();
        }

        private void mephobiaButton1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Trim().Length != 0 && textBox2.Text.Trim().Length != 0)
            {
                try
                {
                    XDocument doc = XDocument.Load(Settings.Default["xml_filename"].ToString());
                    XElement Realm = new XElement("Realm", new XElement("Name", textBox1.Text),
                        new XElement("Realmlist", textBox2.Text),
                        new XElement("rPath", textBox3.Text),
                        new XElement("wPath", textBox4.Text),
                        new XElement("Args", textBox5.Text.Trim()));
                    doc.Root.Add(Realm);
                    doc.Save(Settings.Default["xml_filename"].ToString());
                }
                catch
                {
                    // Exceptions: wrong xml structure, empty file
                    //- So we create a new xml configuration file
                    Form1 form1 = new Form1();
                    form1.CreateDefaultXMLConfFile();

                    //- We add new data which failed in this exception
                    XDocument doc = XDocument.Load(Settings.Default["xml_filename"].ToString());
                    XElement Realm = new XElement("Realm", new XElement("Name", textBox1.Text),
                        new XElement("Realmlist", textBox2.Text),
                        new XElement("rPath", textBox3.Text),
                        new XElement("wPath", textBox4.Text),
                        new XElement("Args", textBox5.Text.Trim()));
                    doc.Root.Add(Realm);

                    doc.Save(Settings.Default["xml_filename"].ToString());
                    MessageBox.Show("An error was ocurred while adding new data in configuration file, we recommend you to restart your application.");
                }
            }

            this.Dispose();
            this.Close();
        }

        private void mephobiaButton2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Trim().Length != 0 && textBox2.Text.Trim().Length != 0)
            {
                try
                {
                    XmlDocument doc = new XmlDocument();
                    doc.Load(Settings.Default["xml_filename"].ToString());

                    //- Find the realm being edited by its original name
                    XmlNode realmNode = null;
                    foreach (XmlNode node in doc.SelectNodes("ServerInfo/Realm"))
                    {
                        XmlNode nameNode = node.SelectSingleNode("Name");
                        if (nameNode != null && nameNode.InnerText == this.name)
                        {
                            realmNode = node;
                            break;
                        }
                    }

                    if (realmNode == null)
                        throw new Exception("Realm not found: " + this.name);

                    SetChildText(doc, realmNode, "Name", textBox1.Text);
                    SetChildText(doc, realmNode, "Realmlist", textBox2.Text);
                    SetChildText(doc, realmNode, "rPath", textBox3.Text);
                    SetChildText(doc, realmNode, "wPath", textBox4.Text);
                    SetChildText(doc, realmNode, "Args", textBox5.Text.Trim());

                    doc.Save(Settings.Default["xml_filename"].ToString());
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            this.Dispose();
            this.Close();
        }

        //! Updates the text of a child element, adding the element when missing
        //! (so <Args> is created for realms saved by older versions).
        private static void SetChildText(XmlDocument doc, XmlNode parent, string childName, string value)
        {
            XmlNode child = parent.SelectSingleNode(childName);
            if (child == null)
            {
                child = doc.CreateElement(childName);
                parent.AppendChild(child);
            }
            if (child.InnerText != value)
                child.InnerText = value;
        }

        private string name;
        private string realmlist;
        private string rpath;
        private string wpath;
        private string args;
    }
}
