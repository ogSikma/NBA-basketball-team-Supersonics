using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;
using System.Xml.Serialization;
using System.Net;
using System.Xml;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        OracleConnection con = new OracleConnection(@"-");

        public Form1()
        {
            con.Open();
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
  
        private void button1_Click(object sender, EventArgs e)
        {
            string user_table_choice = textBox1.Text;
            switch (user_table_choice)
            {
                case "Agent":
                    string[] AgentKolumny = { "id_agenta", "imię", "nazwisko", "pensja" };

                    string agentSelectQuery = "SELECT "+AgentKolumny[0]+", "+AgentKolumny[1]+", "+AgentKolumny[2]+", "+AgentKolumny[3]+" FROM Agent";
                    using (OracleCommand command = new OracleCommand(agentSelectQuery, con))
                    {
                        using (OracleDataReader reader = command.ExecuteReader())
                        {
                            XmlDocument xmlDoc = new XmlDocument();
                            XmlElement root = xmlDoc.CreateElement("Agenci");
                            xmlDoc.AppendChild(root);
                            while (reader.Read())
                            {
                                XmlElement agentElement = xmlDoc.CreateElement("Agent");

                                for (int i = 0; i < AgentKolumny.Length; i++)
                                {
                                    string column_data = reader[i].ToString();

                                    XmlElement ElementAgent = xmlDoc.CreateElement(AgentKolumny[i]);
                                    ElementAgent.InnerText = column_data;

                                    agentElement.AppendChild(ElementAgent);
                                }
                                root.AppendChild(agentElement);
                            }
                            xmlDoc.Save(@"C:\Users\Sikma\source\repos\WindowsFormsApp2 — kopia/agent.xml");
                        }
                    }
                    break;

                case "College":
                    string[] CollegeKolumny = { "id_college", "stan", "miejscowość" };

                    string collegeSelectQuery = "SELECT " + CollegeKolumny[0] + ", " + CollegeKolumny[1] + ", " + CollegeKolumny[2] + " FROM College";
                    using (OracleCommand command = new OracleCommand(collegeSelectQuery, con))
                    {
                        using (OracleDataReader reader = command.ExecuteReader())
                        {
                            XmlDocument xmlDoc = new XmlDocument();
                            XmlElement root = xmlDoc.CreateElement("Colleges");
                            xmlDoc.AppendChild(root);
                            while (reader.Read())
                            {
                                XmlElement collegeElement = xmlDoc.CreateElement("College");

                                for (int i = 0; i < CollegeKolumny.Length; i++)
                                {
                                    string column_data = reader[i].ToString();

                                    XmlElement ElementCollege = xmlDoc.CreateElement(CollegeKolumny[i]);
                                    ElementCollege.InnerText = column_data;

                                    collegeElement.AppendChild(ElementCollege);
                                }
                                root.AppendChild(collegeElement);
                            }
                            xmlDoc.Save(@"C:\Users\Sikma\source\repos\WindowsFormsApp2 — kopia/college.xml");
                        }
                    }
                    break;

                case "Dzial":
                    string[] DzialKolumny = { "id_działu", "specjalizacja" };

                    string dzialSelectQuery = "SELECT " + DzialKolumny[0] + ", " + DzialKolumny[1] + " FROM Dzial";
                    using (OracleCommand command = new OracleCommand(dzialSelectQuery, con))
                    {
                        using (OracleDataReader reader = command.ExecuteReader())
                        {
                            XmlDocument xmlDoc = new XmlDocument();
                            XmlElement root = xmlDoc.CreateElement("Dzialy");
                            xmlDoc.AppendChild(root);
                            while (reader.Read())
                            {
                                XmlElement dzialElement = xmlDoc.CreateElement("Dzial");

                                for (int i = 0; i < DzialKolumny.Length; i++)
                                {
                                    string column_data = reader[i].ToString();

                                    XmlElement ElementDzial = xmlDoc.CreateElement(DzialKolumny[i]);
                                    ElementDzial.InnerText = column_data;

                                    dzialElement.AppendChild(ElementDzial);
                                }
                                root.AppendChild(dzialElement);
                            }
                            xmlDoc.Save(@"C:\Users\Sikma\source\repos\WindowsFormsApp2 — kopia/dzial.xml");
                        }
                    }
                    break;

                case "Hala_sportowa":
                    string[] HalaKolumny = { "id_hali", "lokalizacja" };

                    string halaSelectQuery = "SELECT " + HalaKolumny[0] + ", " + HalaKolumny[1] + " FROM Hala_sportowa";
                    using (OracleCommand command = new OracleCommand(halaSelectQuery, con))
                    {
                        using (OracleDataReader reader = command.ExecuteReader())
                        {
                            XmlDocument xmlDoc = new XmlDocument();
                            XmlElement root = xmlDoc.CreateElement("Hale");
                            xmlDoc.AppendChild(root);
                            while (reader.Read())
                            {
                                XmlElement halaElement = xmlDoc.CreateElement("Hala_sportowa");

                                for (int i = 0; i < HalaKolumny.Length; i++)
                                {
                                    string column_data = reader[i].ToString();

                                    XmlElement ElementHala = xmlDoc.CreateElement(HalaKolumny[i]);
                                    ElementHala.InnerText = column_data;

                                    halaElement.AppendChild(ElementHala);
                                }
                                root.AppendChild(halaElement);
                            }
                            xmlDoc.Save(@"C:\Users\Sikma\source\repos\WindowsFormsApp2 — kopia/hala_sportowa.xml");
                        }
                    }
                    break;

                case "Zawodnik":
                    string[] ZawodnikKolumny = { "id_zawodnika", "imię", "nazwisko", "pozycja", "wiek", "wzrost", "waga", "kontrakt", "agent_id_agenta", "college_id_college" };

                    string zawodnikSelectQuery = "SELECT " + ZawodnikKolumny[0] + ", " + ZawodnikKolumny[1] + ", " + ZawodnikKolumny[2] + ", " + ZawodnikKolumny[3] + ", " + ZawodnikKolumny[4] + ", " + ZawodnikKolumny[5] + ", " + ZawodnikKolumny[6] + ", " + ZawodnikKolumny[7] + ", " + ZawodnikKolumny[8] + ", " + ZawodnikKolumny[9] + " FROM Zawodnik";
                    using (OracleCommand command = new OracleCommand(zawodnikSelectQuery, con))
                    {
                        using (OracleDataReader reader = command.ExecuteReader())
                        {
                            XmlDocument xmlDoc = new XmlDocument();
                            XmlElement root = xmlDoc.CreateElement("Zawodnicy");
                            xmlDoc.AppendChild(root);
                            while (reader.Read())
                            {
                                XmlElement zawodnikElement = xmlDoc.CreateElement("Zawodnik");

                                for (int i = 0; i < ZawodnikKolumny.Length; i++)
                                {
                                    string column_data = reader[i].ToString();

                                    XmlElement ElementZawodnik = xmlDoc.CreateElement(ZawodnikKolumny[i]);
                                    ElementZawodnik.InnerText = column_data;

                                    zawodnikElement.AppendChild(ElementZawodnik);
                                }
                                root.AppendChild(zawodnikElement);
                            }
                            xmlDoc.Save(@"C:\Users\Sikma\source\repos\WindowsFormsApp2 — kopia/zawodnik.xml");
                        }
                    }
                    break;

                case "Trener":
                    string[] TrenerKolumny = { "id_trenera", "imię", "nazwisko", "wiek", "lata_kariery", "pensja" };

                    string trenerSelectQuery = "SELECT " + TrenerKolumny[0] + ", " + TrenerKolumny[1] + ", " + TrenerKolumny[2] + ", " + TrenerKolumny[3] + ", " + TrenerKolumny[4] + ", " + TrenerKolumny[5] + " FROM Trener";
                    using (OracleCommand command = new OracleCommand(trenerSelectQuery, con))
                    {
                        using (OracleDataReader reader = command.ExecuteReader())
                        {
                            XmlDocument xmlDoc = new XmlDocument();
                            XmlElement root = xmlDoc.CreateElement("Trenerzy");
                            xmlDoc.AppendChild(root);
                            while (reader.Read())
                            {
                                XmlElement trenerElement = xmlDoc.CreateElement("Trener");

                                for (int i = 0; i < TrenerKolumny.Length; i++)
                                {
                                    string column_data = reader[i].ToString();

                                    XmlElement ElementTrener = xmlDoc.CreateElement(TrenerKolumny[i]);
                                    ElementTrener.InnerText = column_data;

                                    trenerElement.AppendChild(ElementTrener);
                                }
                                root.AppendChild(trenerElement);
                            }
                            xmlDoc.Save(@"C:\Users\Sikma\source\repos\WindowsFormsApp2 — kopia/trener.xml");
                        }
                    }
                    break;

                case "His_testow_sprawn":
                    string[] TestyKolumny = { "id_testu", "typ", "data", "ocena", "zawodnik_id_zawodnika" };

                    string testySelectQuery = "SELECT " + TestyKolumny[0] + ", " + TestyKolumny[1] + ", TO_CHAR(TO_DATE(" + TestyKolumny[2] + ", 'YY.MM.DD'), 'YYYY-MM-DD') AS data, " + TestyKolumny[3] + ", " + TestyKolumny[4] + " FROM His_testow_sprawn";
                    Console.WriteLine(testySelectQuery);
                    using (OracleCommand command = new OracleCommand(testySelectQuery, con))
                    {
                        using (OracleDataReader reader = command.ExecuteReader())
                        {
                            XmlDocument xmlDoc = new XmlDocument();
                            XmlElement root = xmlDoc.CreateElement("Testy");
                            xmlDoc.AppendChild(root);
                            while (reader.Read())
                            {
                                XmlElement testyElement = xmlDoc.CreateElement("His_testow_sprawn");

                                for (int i = 0; i < TestyKolumny.Length; i++)
                                {
                                    string column_data = reader[i].ToString();
                                    XmlElement ElementTesty = xmlDoc.CreateElement(TestyKolumny[i]);

                                    ElementTesty.InnerText = column_data;
                                    testyElement.AppendChild(ElementTesty);
                                }
                                root.AppendChild(testyElement);
                            }
                            xmlDoc.Save(@"C:\Users\Sikma\source\repos\WindowsFormsApp2 — kopia/testy.xml");
                        }
                    }
                    break;

                case "Szkoleniowiec":
                    string[] SzkoleniowiecKolumny = { "id_szkoleniowca", "imię", "nazwisko", "wiek", "pensja", "dzial_id_działu" };

                    string szkoleniowiecSelectQuery = "SELECT " + SzkoleniowiecKolumny[0] + ", " + SzkoleniowiecKolumny[1] + ", " + SzkoleniowiecKolumny[2] + ", " + SzkoleniowiecKolumny[3] + ", " + SzkoleniowiecKolumny[4] + ", " + SzkoleniowiecKolumny[5] + " FROM Szkoleniowiec";
                    using (OracleCommand command = new OracleCommand(szkoleniowiecSelectQuery, con))
                    {
                        using (OracleDataReader reader = command.ExecuteReader())
                        {
                            XmlDocument xmlDoc = new XmlDocument();
                            XmlElement root = xmlDoc.CreateElement("Szkoleniowcy");
                            xmlDoc.AppendChild(root);
                            while (reader.Read())
                            {
                                XmlElement szkoleniowiecElement = xmlDoc.CreateElement("Szkoleniowiec");

                                for (int i = 0; i < SzkoleniowiecKolumny.Length; i++)
                                {
                                    string column_data = reader[i].ToString();

                                    XmlElement ElementSzkoleniowiec = xmlDoc.CreateElement(SzkoleniowiecKolumny[i]);
                                    ElementSzkoleniowiec.InnerText = column_data;

                                    szkoleniowiecElement.AppendChild(ElementSzkoleniowiec);
                                }
                                root.AppendChild(szkoleniowiecElement);
                            }
                            xmlDoc.Save(@"C:\Users\Sikma\source\repos\WindowsFormsApp2 — kopia/szkoleniowiec.xml");
                        }
                    }
                    break;

                case "Trening":
                    string[] TreningKolumny = { "id_treningu", "typ", "data", "hala_sportowa_id_hali" };

                    string treningSelectQuery = "SELECT " + TreningKolumny[0] + ", " + TreningKolumny[1] + ",TO_CHAR(TO_DATE(" + TreningKolumny[2] + ", 'YY.MM.DD'), 'YYYY-MM-DD') AS data, " + TreningKolumny[3] + " FROM Trening";
                    using (OracleCommand command = new OracleCommand(treningSelectQuery, con))
                    {
                        using (OracleDataReader reader = command.ExecuteReader())
                        {
                            XmlDocument xmlDoc = new XmlDocument();
                            XmlElement root = xmlDoc.CreateElement("Treningi");
                            xmlDoc.AppendChild(root);
                            while (reader.Read())
                            {
                                XmlElement treningElement = xmlDoc.CreateElement("Trening");

                                for (int i = 0; i < TreningKolumny.Length; i++)
                                {
                                    string column_data = reader[i].ToString();
                                    XmlElement ElementTrening = xmlDoc.CreateElement(TreningKolumny[i]);
                                    ElementTrening.InnerText = column_data;

                                    treningElement.AppendChild(ElementTrening);
                                }
                                root.AppendChild(treningElement);
                            }
                            xmlDoc.Save(@"C:\Users\Sikma\source\repos\WindowsFormsApp2 — kopia/trening.xml");
                        }
                    }
                    break;

                case "Mecz":
                    string[] MeczKolumny = { "id_meczu", "lokalizacja", "data", "przeciwnik", "wynik", "trener_id_trenera", "statystyki_id_statystyki" };

                    string meczSelectQuery = "SELECT " + MeczKolumny[0] + ", " + MeczKolumny[1] + ",TO_CHAR(TO_DATE(" + MeczKolumny[2] + ", 'YY.MM.DD'), 'YYYY-MM-DD') AS data, " + MeczKolumny[3] + ", " + MeczKolumny[4] + ", " + MeczKolumny[5] + ", " + MeczKolumny[6] + " FROM Mecz";
                    using (OracleCommand command = new OracleCommand(meczSelectQuery, con))
                    {
                        using (OracleDataReader reader = command.ExecuteReader())
                        {
                            XmlDocument xmlDoc = new XmlDocument();
                            XmlElement root = xmlDoc.CreateElement("Mecze");
                            xmlDoc.AppendChild(root);
                            while (reader.Read())
                            {
                                XmlElement meczElement = xmlDoc.CreateElement("Mecz");

                                for (int i = 0; i < MeczKolumny.Length; i++)
                                {
                                    string column_data = reader[i].ToString();
                                    XmlElement ElementMecz = xmlDoc.CreateElement(MeczKolumny[i]);
                                    ElementMecz.InnerText = column_data;
                                    meczElement.AppendChild(ElementMecz);
                                }
                                root.AppendChild(meczElement);
                            }
                            xmlDoc.Save(@"C:\Users\Sikma\source\repos\WindowsFormsApp2 — kopia/mecz.xml");
                        }
                    }
                    break;

                case "Statystyki":
                    string[] StatystykiKolumny = { "id_statystyki", "punkty", "asysty", "zbiórki", "bloki", "przechwyty", "mecz_id_meczu" };

                    string statystykiSelectQuery = "SELECT " + StatystykiKolumny[0] + ", " + StatystykiKolumny[1] + ", " + StatystykiKolumny[2] + ", " + StatystykiKolumny[3] + ", " + StatystykiKolumny[4] + ", " + StatystykiKolumny[5] + ", " + StatystykiKolumny[6] + " FROM Statystyki";
                    using (OracleCommand command = new OracleCommand(statystykiSelectQuery, con))
                    {
                        using (OracleDataReader reader = command.ExecuteReader())
                        {
                            XmlDocument xmlDoc = new XmlDocument();
                            XmlElement root = xmlDoc.CreateElement("Statystyki");
                            xmlDoc.AppendChild(root);
                            while (reader.Read())
                            {
                                XmlElement statystykiElement = xmlDoc.CreateElement("Statystyki");

                                for (int i = 0; i < StatystykiKolumny.Length; i++)
                                {
                                    string column_data = reader[i].ToString();

                                    XmlElement ElementStatystyki = xmlDoc.CreateElement(StatystykiKolumny[i]);
                                    ElementStatystyki.InnerText = column_data;

                                    statystykiElement.AppendChild(ElementStatystyki);
                                }
                                root.AppendChild(statystykiElement);
                            }
                            xmlDoc.Save(@"C:\Users\Sikma\source\repos\WindowsFormsApp2 — kopia/statystyki.xml");
                        }
                    }
                    break;

                case "relation_7":
                    string[] Rel7Kolumny = { "zawodnik_id_zawodnika", "trening_id_treningu" };

                    string rel7SelectQuery = "SELECT " + Rel7Kolumny[0] + ", " + Rel7Kolumny[1] + " FROM relation_7";
                    using (OracleCommand command = new OracleCommand(rel7SelectQuery, con))
                    {
                        using (OracleDataReader reader = command.ExecuteReader())
                        {
                            XmlDocument xmlDoc = new XmlDocument();
                            XmlElement root = xmlDoc.CreateElement("Rel7");
                            xmlDoc.AppendChild(root);
                            while (reader.Read())
                            {
                                XmlElement rel7Element = xmlDoc.CreateElement("Relation_7");

                                for (int i = 0; i < Rel7Kolumny.Length; i++)
                                {
                                    string column_data = reader[i].ToString();

                                    XmlElement ElementRel7 = xmlDoc.CreateElement(Rel7Kolumny[i]);
                                    ElementRel7.InnerText = column_data;

                                    rel7Element.AppendChild(ElementRel7);
                                }
                                root.AppendChild(rel7Element);
                            }
                            xmlDoc.Save(@"C:\Users\Sikma\source\repos\WindowsFormsApp2 — kopia/relation7.xml");
                        }
                    }
                    break;

                case "relation_8":
                    string[] Rel8Kolumny = { "trening_id_treningu", "szkoleniowiec_id_szkoleniowca" };

                    string rel8SelectQuery = "SELECT " + Rel8Kolumny[0] + ", " + Rel8Kolumny[1] + " FROM relation_8";
                    using (OracleCommand command = new OracleCommand(rel8SelectQuery, con))
                    {
                        using (OracleDataReader reader = command.ExecuteReader())
                        {
                            XmlDocument xmlDoc = new XmlDocument();
                            XmlElement root = xmlDoc.CreateElement("Rel8");
                            xmlDoc.AppendChild(root);
                            while (reader.Read())
                            {
                                XmlElement rel8Element = xmlDoc.CreateElement("Relation_8");

                                for (int i = 0; i < Rel8Kolumny.Length; i++)
                                {
                                    string column_data = reader[i].ToString();

                                    XmlElement ElementRel8 = xmlDoc.CreateElement(Rel8Kolumny[i]);
                                    ElementRel8.InnerText = column_data;

                                    rel8Element.AppendChild(ElementRel8);
                                }
                                root.AppendChild(rel8Element);
                            }
                            xmlDoc.Save(@"C:\Users\Sikma\source\repos\WindowsFormsApp2 — kopia/relation8.xml");
                        }
                    }
                    break;

                case "relation_14":
                    string[] Rel14Kolumny = { "mecz_id_meczu", "zawodnik_id_zawodnika" };

                    string rel14SelectQuery = "SELECT " + Rel14Kolumny[0] + ", " + Rel14Kolumny[1] + " FROM relation_14";
                    using (OracleCommand command = new OracleCommand(rel14SelectQuery, con))
                    {
                        using (OracleDataReader reader = command.ExecuteReader())
                        {
                            XmlDocument xmlDoc = new XmlDocument();
                            XmlElement root = xmlDoc.CreateElement("Rel14");
                            xmlDoc.AppendChild(root);
                            while (reader.Read())
                            {
                                XmlElement rel14Element = xmlDoc.CreateElement("Relation_14");

                                for (int i = 0; i < Rel14Kolumny.Length; i++)
                                {
                                    string column_data = reader[i].ToString();

                                    XmlElement ElementRel14 = xmlDoc.CreateElement(Rel14Kolumny[i]);
                                    ElementRel14.InnerText = column_data;

                                    rel14Element.AppendChild(ElementRel14);
                                }
                                root.AppendChild(rel14Element);
                            }
                            xmlDoc.Save(@"C:\Users\Sikma\source\repos\WindowsFormsApp2 — kopia/relation14.xml");
                        }
                    }
                    break;
            }
            if (user_table_choice=="all")
            { }
            else
            {
                var select_command = "SELECT * FROM " + user_table_choice;
                OracleCommand cmd_select_command = new OracleCommand(select_command, con);
                OracleDataReader dr = cmd_select_command.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(dr);
                dataGridView1.DataSource = dt;
                dr.Close();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Pliki XML (*.xml)|*.xml";
            openFileDialog.Title = "Wybierz plik XML";
            XmlNodeList nazwyTabel;
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string xmlFilePath = openFileDialog.FileName;
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(xmlFilePath);

                XmlNode nazwaRoot = xmlDoc.DocumentElement;
                nazwyTabel = nazwaRoot.ChildNodes;
                //Console.WriteLine($"root dokumentu: {nazwaRoot.Name}");
                //foreach (XmlNode node in nazwyTabel)
                //{
                //    string value = node.Name;
                //    Console.WriteLine($"nazwy tabel: {value}");
                //}

                List<string> nazwyElementow = new List<string>();
                List<string> wartosciElementow = new List<string>();
                foreach (XmlNode nazwaTabeli in nazwyTabel)
                {
                    //Console.WriteLine($"jedna nazwa tabeli z foreach: {nazwaTabeli.Name}");
                    nazwyElementow.Clear();
                    wartosciElementow.Clear();
                    foreach (XmlNode kolumna in nazwaTabeli.ChildNodes)
                    {
                        //Console.WriteLine($"jedna kolumna w tabeli: {kolumna.Name}");
                        string nazwaElementu = kolumna.Name;
                        string wartoscElementu = kolumna.InnerText;

                        nazwyElementow.Add(nazwaElementu);
                        wartosciElementow.Add(wartoscElementu);
                        //Console.WriteLine($"nazwa elementu: {nazwaElementu}, wartosc elementu: {wartoscElementu}");
                    }

                    if (nazwaTabeli.Name.Equals("Dzial") || nazwaTabeli.Name.Equals("Hala_sportowa"))
                    {
                        var insert_query = String.Format("INSERT INTO " + nazwaTabeli.Name + " (" + nazwyElementow[0] + ", " + nazwyElementow[1] + ") VALUES ({0}, '{1}')", wartosciElementow[0], wartosciElementow[1]);

                        OracleCommand cmd_main_query = new OracleCommand(insert_query, con);
                        cmd_main_query.ExecuteNonQuery();
                    }

                    else if (nazwaTabeli.Name.Equals("relation_7") || nazwaTabeli.Equals("relation_8") || nazwaTabeli.Equals("relation_14"))
                    {
                        var insert_query = String.Format("INSERT INTO " + nazwaTabeli.Name + " (" + nazwyElementow[0] + ", " + nazwyElementow[1] + ") VALUES ('{0}', '{1}')", wartosciElementow[0], wartosciElementow[1]);

                        OracleCommand cmd_main_query = new OracleCommand(insert_query, con);
                        cmd_main_query.ExecuteNonQuery();
                    }

                    else if (nazwaTabeli.Name.Equals("College"))
                    {
                        var insert_query = String.Format("INSERT INTO " + nazwaTabeli.Name + " (" + nazwyElementow[0] + ", " + nazwyElementow[1] + ", " + nazwyElementow[2] + ") VALUES ({0}, '{1}', '{2}')", wartosciElementow[0], wartosciElementow[1], wartosciElementow[2]);

                        OracleCommand cmd_main_query = new OracleCommand(insert_query, con);
                        cmd_main_query.ExecuteNonQuery();
                    }

                    else if (nazwaTabeli.Name.Equals("Trening"))
                    {
                        var insert_query = String.Format("INSERT INTO " + nazwaTabeli.Name + " (" + nazwyElementow[0] + ", " + nazwyElementow[1] + ", " + nazwyElementow[2] + ", " + nazwyElementow[3] + ") VALUES ({0}, '{1}', '{2}', {3})", wartosciElementow[0], wartosciElementow[1], wartosciElementow[2], wartosciElementow[3]);

                        OracleCommand cmd_main_query = new OracleCommand(insert_query, con);
                        cmd_main_query.ExecuteNonQuery();
                    }

                    else if (nazwaTabeli.Name.Equals("His_testow_sprawn"))
                    {
                        var insert_query = String.Format("INSERT INTO " + nazwaTabeli.Name + " (" + nazwyElementow[0] + ", " + nazwyElementow[1] + ", " + nazwyElementow[2] + ", " + nazwyElementow[3] + ", " + nazwyElementow[4] + ") VALUES ({0}, '{1}', '{2}', '{3}', {4})", wartosciElementow[0], wartosciElementow[1], wartosciElementow[2], wartosciElementow[3], wartosciElementow[4]);
                        Console.WriteLine(nazwyElementow[0], nazwyElementow[1], nazwyElementow[2], nazwyElementow[3], nazwyElementow[4]);

                        Console.WriteLine(insert_query);
                        OracleCommand cmd_main_query = new OracleCommand(insert_query, con);
                        cmd_main_query.ExecuteNonQuery();
                    }
                    else if (nazwaTabeli.Name.Equals("Trener") || nazwaTabeli.Name.Equals("Szkoleniowiec"))
                    {
                        var insert_query = String.Format("INSERT INTO "+ nazwaTabeli.Name+" (" + nazwyElementow[0] + ", " + nazwyElementow[1] + ", " + nazwyElementow[2] + ", " + nazwyElementow[3] + ", " + nazwyElementow[4] + ", " + nazwyElementow[5] + ") VALUES ({0}, '{1}', '{2}', {3}, {4}, {5})", wartosciElementow[0], wartosciElementow[1], wartosciElementow[2], wartosciElementow[3], wartosciElementow[4], wartosciElementow[5]);

                        OracleCommand cmd_main_query = new OracleCommand(insert_query, con);
                        cmd_main_query.ExecuteNonQuery();
                    }
                    else if (nazwaTabeli.Name.Equals("Mecz", StringComparison.OrdinalIgnoreCase))
                    {
                        var insert_query = String.Format("INSERT INTO " + nazwaTabeli.Name + " (" + nazwyElementow[0] + ", " + nazwyElementow[1] + ", " + nazwyElementow[2] + ", " + nazwyElementow[3] + ", " + nazwyElementow[4] + ", " + nazwyElementow[5] + ") VALUES ({0}, '{1}', '{2}', '{3}', '{4}', {5})", wartosciElementow[0], wartosciElementow[1], wartosciElementow[2], wartosciElementow[3], wartosciElementow[4], wartosciElementow[5]);

                        OracleCommand cmd_main_query = new OracleCommand(insert_query, con);
                        cmd_main_query.ExecuteNonQuery();
                    }
                    else if (nazwaTabeli.Name.Equals("Statystyki"))
                    {
                        var insert_query = String.Format("INSERT INTO " + nazwaTabeli.Name + " (" + nazwyElementow[0] + ", " + nazwyElementow[1] + ", " + nazwyElementow[2] + ", " + nazwyElementow[3] + ", " + nazwyElementow[4] + ", " + nazwyElementow[5] + ", " + nazwyElementow[6] + ") VALUES ({0}, {1}, {2}, {3}, {4}, {5}, {6})", wartosciElementow[0], wartosciElementow[1], wartosciElementow[2], wartosciElementow[3], wartosciElementow[4], wartosciElementow[5], wartosciElementow[6]);

                        OracleCommand cmd_main_query = new OracleCommand(insert_query, con);
                        cmd_main_query.ExecuteNonQuery();
                    }
                    else if (nazwaTabeli.Name.Equals("Zawodnik"))
                    {
                        var insert_query = String.Format("INSERT INTO " + nazwaTabeli.Name + " (" + nazwyElementow[0] + ", " + nazwyElementow[1] + ", " + nazwyElementow[2] + ", " + nazwyElementow[3] + ", " + nazwyElementow[4] + ", " + nazwyElementow[5] + ", " + nazwyElementow[6] + ", " + nazwyElementow[7] + ", " + nazwyElementow[8] + ", " + nazwyElementow[9] + ") VALUES ({0}, '{1}', '{2}', '{3}', {4}, {5}, {6}, {7}, {8}, {9})", wartosciElementow[0], wartosciElementow[1], wartosciElementow[2], wartosciElementow[3], wartosciElementow[4], wartosciElementow[5], wartosciElementow[6], wartosciElementow[7], wartosciElementow[8], wartosciElementow[9]);

                        OracleCommand cmd_main_query = new OracleCommand(insert_query, con);
                        cmd_main_query.ExecuteNonQuery();
                    }
                }
                foreach (XmlNode tabela in nazwyTabel)
                {
                    Console.WriteLine(tabela.Name);
                }
                if (nazwyTabel.Cast<XmlNode>().All(x => x.Name == nazwyTabel[0].Name))
                {
                    var select_command = "SELECT * FROM " + nazwyTabel[0].Name;
                    OracleCommand cmd_select_command = new OracleCommand(select_command, con);
                    OracleDataReader dr = cmd_select_command.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(dr);
                    dataGridView2.DataSource = dt;
                    dr.Close();
                }
            }

        }
    }
}
