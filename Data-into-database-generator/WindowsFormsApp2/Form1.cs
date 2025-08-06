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

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        OracleConnection con = new OracleConnection(@"-");
        Random rnd = new Random();
        string path = @"C:\Users\Sikma\Desktop\Uczelnia\Pluzek\generator_danych_zapytania\zapytania.txt";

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

        public int get_last_AgentID()
        {
            //wyszukanie ostatniego rekordu (właściwie jego ID, żeby kolejne rekordy dodać licząc od ostatniego
            var search_last_agentid = "SELECT COALESCE (MAX(ID_agenta),0) FROM agent";
            OracleCommand cmd_search_last_agentid = new OracleCommand(search_last_agentid, con);
            OracleDataReader reader_agent = cmd_search_last_agentid.ExecuteReader();
            reader_agent.Read();
            int last_agentid = Int32.Parse(reader_agent["COALESCE(MAX(ID_AGENTA),0)"].ToString()); //przypisanie ostatniego ID do zmiennej
            reader_agent.Close();

            return last_agentid;
        }

        public int get_last_CollegeID()
        {
            //wyszukanie ostatniego rekordu (właściwie jego ID, żeby kolejne rekordy dodać licząc od ostatniego
            var search_last_collegeid = "SELECT COALESCE (MAX(ID_college),0) FROM college";
            OracleCommand cmd_search_last_collegeid = new OracleCommand(search_last_collegeid, con);
            OracleDataReader reader_college = cmd_search_last_collegeid.ExecuteReader();
            reader_college.Read();
            int last_collegeid = Int32.Parse(reader_college["COALESCE(MAX(ID_COLLEGE),0)"].ToString()); //przypisanie ostatniego ID do zmiennej
            reader_college.Close();

            return last_collegeid;
        }
        public int get_last_ZawodnikID()
        {
            //wyszukanie ostatniego rekordu (właściwie jego ID, żeby kolejne rekordy dodać licząc od ostatniego
            var search_last_zawodnikid = "SELECT COALESCE (MAX(ID_zawodnika),0) FROM zawodnik";
            OracleCommand cmd_search_last_zawodnikid = new OracleCommand(search_last_zawodnikid, con);
            OracleDataReader reader_zawodnik = cmd_search_last_zawodnikid.ExecuteReader();

            reader_zawodnik.Read();
            int last_zawodnikid = Int32.Parse(reader_zawodnik["COALESCE(MAX(ID_ZAWODNIKA),0)"].ToString()); //przypisanie ostatniego ID do zmiennej
            reader_zawodnik.Close();

            return last_zawodnikid;
        }
        public int get_last_TestyID()
        {
            //wyszukanie ostatniego rekordu (właściwie jego ID, żeby kolejne rekordy dodać licząc od ostatniego
            var search_last_testid = "SELECT COALESCE (MAX(ID_testu),0) FROM his_testow_sprawn";
            OracleCommand cmd_search_last_testid = new OracleCommand(search_last_testid, con);
            OracleDataReader reader_test = cmd_search_last_testid.ExecuteReader();
            reader_test.Read();
            int last_testid = Int32.Parse(reader_test["COALESCE(MAX(ID_testu),0)"].ToString()); //przypisanie ostatniego ID do zmiennej
            reader_test.Close();

            return last_testid;
        }
        public int get_last_TrenerID()
        {
            //wyszukanie ostatniego rekordu (właściwie jego ID, żeby kolejne rekordy dodać licząc od ostatniego
            var search_last_trenerid = "SELECT COALESCE (MAX(ID_trenera),0) FROM trener";
            OracleCommand cmd_search_last_trenerid = new OracleCommand(search_last_trenerid, con);
            OracleDataReader reader_trener = cmd_search_last_trenerid.ExecuteReader();

            reader_trener.Read();
            int last_trenerid = Int32.Parse(reader_trener["COALESCE(MAX(ID_trenera),0)"].ToString()); //przypisanie ostatniego ID do zmiennej
            reader_trener.Close();

            return last_trenerid;
        }
        public int get_last_DzialID()
        {
            //wyszukanie ostatniego rekordu (właściwie jego ID, żeby kolejne rekordy dodać licząc od ostatniego
            var search_last_dzialid = "SELECT COALESCE (MAX(ID_działu),0) FROM dzial";
            OracleCommand cmd_search_last_dzialid = new OracleCommand(search_last_dzialid, con);
            OracleDataReader reader_dzial = cmd_search_last_dzialid.ExecuteReader();

            reader_dzial.Read();
            int last_dzialid = Int32.Parse(reader_dzial["COALESCE(MAX(ID_DZIAŁU),0)"].ToString()); //przypisanie ostatniego ID do zmiennej
            reader_dzial.Close();

            return last_dzialid;
        }
        public int get_last_SzkoleniowiecID()
        {
            //wyszukanie ostatniego rekordu (właściwie jego ID, żeby kolejne rekordy dodać licząc od ostatniego
            var search_last_szkoleniowiecid = "SELECT COALESCE (MAX(ID_szkoleniowca),0) FROM szkoleniowiec";
            OracleCommand cmd_search_last_szkoleniowiecid = new OracleCommand(search_last_szkoleniowiecid, con);
            OracleDataReader reader_szkoleniowiec = cmd_search_last_szkoleniowiecid.ExecuteReader();

            reader_szkoleniowiec.Read();
            int last_szkoleniowiecid = Int32.Parse(reader_szkoleniowiec["COALESCE(MAX(ID_szkoleniowca),0)"].ToString()); //przypisanie ostatniego ID do zmiennej
            reader_szkoleniowiec.Close();

            return last_szkoleniowiecid;
        }
        public int get_last_HalaID()
        {
            //wyszukanie ostatniego rekordu (właściwie jego ID, żeby kolejne rekordy dodać licząc od ostatniego
            var search_last_halaid = "SELECT COALESCE (MAX(ID_hali),0) FROM hala_sportowa";
            OracleCommand cmd_search_last_halaid = new OracleCommand(search_last_halaid, con);
            OracleDataReader reader_hala = cmd_search_last_halaid.ExecuteReader();

            reader_hala.Read();
            int last_halaid = Int32.Parse(reader_hala["COALESCE(MAX(ID_HALI),0)"].ToString()); //przypisanie ostatniego ID do zmiennej
            reader_hala.Close();

            return last_halaid;
        }
        public int get_last_TreningID()
        {
            //wyszukanie ostatniego rekordu (właściwie jego ID, żeby kolejne rekordy dodać licząc od ostatniego
            var search_last_treningid = "SELECT COALESCE (MAX(ID_treningu),0) FROM trening";
            OracleCommand cmd_search_last_treningid = new OracleCommand(search_last_treningid, con);
            OracleDataReader reader_trening = cmd_search_last_treningid.ExecuteReader();

            reader_trening.Read();
            int last_treningid = Int32.Parse(reader_trening["COALESCE(MAX(ID_treningu),0)"].ToString()); //przypisanie ostatniego ID do zmiennej
            reader_trening.Close();

            return last_treningid;
        }
        public int get_last_MeczID()
        {
            //wyszukanie ostatniego rekordu (właściwie jego ID, żeby kolejne rekordy dodać licząc od ostatniego
            var search_last_meczid = "SELECT COALESCE (MAX(ID_meczu),0) FROM mecz";
            OracleCommand cmd_search_last_meczid = new OracleCommand(search_last_meczid, con);
            OracleDataReader reader_mecz = cmd_search_last_meczid.ExecuteReader();

            reader_mecz.Read();
            int last_meczid = Int32.Parse(reader_mecz["COALESCE(MAX(ID_meczu),0)"].ToString()); //przypisanie ostatniego ID do zmiennej
            reader_mecz.Close();

            return last_meczid;
        }
        public int get_last_StatystykiID()
        {
            //wyszukanie ostatniego rekordu (właściwie jego ID, żeby kolejne rekordy dodać licząc od ostatniego
            var search_last_statystykiid = "SELECT COALESCE (MAX(ID_statystyki),0) FROM statystyki";
            OracleCommand cmd_search_last_statystykiid = new OracleCommand(search_last_statystykiid, con);
            OracleDataReader reader_statystyki = cmd_search_last_statystykiid.ExecuteReader();

            reader_statystyki.Read();
            int last_statystykiid = Int32.Parse(reader_statystyki["COALESCE(MAX(ID_statystyki),0)"].ToString()); //przypisanie ostatniego ID do zmiennej
            reader_statystyki.Close();

            return last_statystykiid;
        }
        private void button1_Click(object sender, EventArgs e)
        {

            //IDictionary<int,string> random_names = new Dictionary<int,string>();
            //random_names.Add(0, "Mike");
            //random_names.Add(1, "James");
            //random_names.Add(2, "Josh");
            //random_names.Add(3, "Joel");
            //random_names.Add(4, "Drazen");


            string[] fnames = new string[] { "James", "Mike", "Josh", "Stephen", "Kevin", "Chris", "Anthony", "Charles", "Kobe", "Ray", "Carmelo", "Alex", "Julis", "Walt", "Richard", "Andre" };
            //int rnd_int_fname = rnd.Next(16);
            string[] lnames = new string[] { "Woods", "Harden", "Hubbard", "Porter", "Molina", "Harrison", "Sikma", "Hayes", "Guerrero", "Sengun", "Curry", "Green", "Allen", "Jordan", "Paul", "Love", "Nater" };
            //int rnd_int_lname = rnd.Next(16);
            string[] playerpositions = new string[] { "rozgrywający", "rzutowy obrońca", "skrzydłowy", "center" };
            //int rnd_int_playerpositions = rnd.Next(4);
            string[] collegestates = new string[] { "Arizona", "Ohio", "Michigan", "Florida", "Wayne", "Georgia", "Louisiana", "Washington", "Chicago", "Virginia", "Texas", "Mississippi", "Oklahoma" };
            //int rnd_int_collegestate = rnd.Next(13);
            string[] collegecities = new string[] { "Tempe", "Columbus", "East Lansing", "Anchorage", "Houston", "Dallas", "Madison", "Honolulu", "Corvallis", "Spokane", "El Paso", "Miami", "Boston" }; 
            //int rnd_int_collegecity = rnd.Next(13);
            string[] departmentspecializations = new string[] { "zwinność", "szybkość", "kondycja", "wytrzymałość", "rzut", "siła", "psychika", "refleks" };
            //int rnd_int_departmentspecialization = rnd.Next(8);
            string[] localizations = new string[] { "USA_Waszyngton_334_1st_Avenue_North", "USA_Waszyngton_300_W_Harrison_St", "USA_Waszyngton_112_Roy_St", "USA_Waszyngton_2901_3rd_Ave", "USA_Waszyngton_334_211_Dexter_Ave_N" };
            //int rnd_int_localization = rnd.Next(5);
            string[] testORworkouttypes = new string[] { "zwinnościowy", "szybkościowy", "kondycyjny", "wytrzymałościowy", "rzutowy", "siłowy", "psychiki", "na refleks" };
            //int rnd_int_testORworkouttype = rnd.Next(8);
            string[] testgrades = new string[] { "F", "F+", "D-", "D", "D+", "C-", "C", "C+", "B-", "B", "B+", "A-", "A", "A+"};
            //int rnd_int_testgrade = rnd.Next(14);
            string[] gameopponents = new string[] { "Houston Rockets", "Golden State Warriors", "Atlanta Hawks", "Boston Celtics", "Dallas Mavericks", "San Antonio Spurs", "Miami Heat", "Washington Wizzards", "Sacramento Kings", "Milwaukee Bucks", "Denver Nuggets", "Memphis Grizzlies",  "Minnesota Timberwolves", "Philadelphia 76ers", "Brooklyn Nets" };
            //int rnd_int_gameopponent = rnd.Next(15);


            string user_table_choice = textBox1.Text;
            switch (user_table_choice)
            {
                case "Agent":
                    int last_AgentID = get_last_AgentID();

                    //w pętli for dodawanie kolejnych rekordów (ilość "i" podana przez użytkownika)
                    for (int i = 1; i <= Int32.Parse(textBox2.Text); i++)
                    {
                        int rnd_int_fname = rnd.Next(16);
                        int rnd_int_lname = rnd.Next(16);
                        //var main_query = String.Format("INSERT INTO Agent (ID_Agenta, Imię, Nazwisko, Pensja) VALUES({0}, 'przykład' , 'przykładowy', {1})", last_id + i, rnd.Next(20000, 80000))
                        var main_query = String.Format(@"INSERT INTO Agent (ID_Agenta, Imię, Nazwisko, Pensja) VALUES({0}, '{1}' , '{2}', {3})", last_AgentID + i, fnames[rnd_int_fname], lnames[rnd_int_lname], rnd.Next(20000, 80000));
                        File.AppendAllText(path, main_query + ";" + Environment.NewLine);
                        OracleCommand cmd_main_query = new OracleCommand(main_query, con);
                        cmd_main_query.ExecuteNonQuery();
                    }
                    break;

                case "College":
                    int last_CollegeID = get_last_CollegeID();

                    //w pętli for dodawanie kolejnych rekordów (ilość "i" podana przez użytkownika)
                    for (int i = 1; i <= Int32.Parse(textBox2.Text); i++)
                    {
                        int rnd_int_collegestate = rnd.Next(13);
                        int rnd_int_collegecity = rnd.Next(13);
                        var main_query = String.Format("INSERT INTO College (ID_college, Stan, Miejscowość)VALUES({0}, '{1}', '{2}')", last_CollegeID + i, collegestates[rnd_int_collegestate], collegecities[rnd_int_collegecity]);
                        File.AppendAllText(path, main_query + ";" + Environment.NewLine);
                        OracleCommand cmd_main_query = new OracleCommand(main_query, con);
                        cmd_main_query.ExecuteNonQuery();
                    }
                    break;

                case "Dzial":
                    int last_DzialID = get_last_DzialID();

                    //w pętli for dodawanie kolejnych rekordów (ilość "i" podana przez użytkownika)
                    for (int i = 1; i <= Int32.Parse(textBox2.Text); i++)
                    {
                        int rnd_int_departmentspecialization = rnd.Next(8);
                        var main_query = String.Format("INSERT INTO Dzial (ID_działu, Specjalizacja) VALUES ({0}, '{1}')", last_DzialID + i, departmentspecializations[rnd_int_departmentspecialization]);
                        File.AppendAllText(path, main_query + ";" + Environment.NewLine);
                        OracleCommand cmd_main_query = new OracleCommand(main_query, con);
                        cmd_main_query.ExecuteNonQuery();
                    }
                    break;

                case "Hala_sportowa":
                    int last_HalaID = get_last_HalaID();

                    //w pętli for dodawanie kolejnych rekordów (ilość "i" podana przez użytkownika)
                    for (int i = 1; i <= Int32.Parse(textBox2.Text); i++)
                    {
                        int rnd_int_localization = rnd.Next(5);
                        var main_query = String.Format("INSERT INTO hala_sportowa (ID_hali, lokalizacja) VALUES ({0}, '{1}')", last_HalaID + i, localizations[rnd_int_localization]);
                        File.AppendAllText(path, main_query + ";" + Environment.NewLine);
                        OracleCommand cmd_main_query = new OracleCommand(main_query, con);
                        cmd_main_query.ExecuteNonQuery();
                    }
                    break;

                case "Zawodnik":
                    int last_ZawodnikID = get_last_ZawodnikID();
                    int last_PlayerCollegeID = get_last_CollegeID();
                    int last_PlayerAgentID = get_last_AgentID();

                    //w pętli for dodawanie kolejnych rekordów (ilość "i" podana przez użytkownika)
                    for (int i = 1; i <= Int32.Parse(textBox2.Text); i++)
                    {
                        int rnd_int_fname = rnd.Next(16);
                        int rnd_int_lname = rnd.Next(16);
                        int rnd_int_playerpositions = rnd.Next(4);

                        var main_query = String.Format("INSERT INTO Zawodnik (ID_zawodnika, Imię, Nazwisko, Pozycja, Wiek, Wzrost, Waga, Kontrakt, AGENT_ID_AGENTA, COLLEGE_ID_COLLEGE) VALUES ({0}, '{1}', '{2}', '{3}', {4}, {5}, {6}, {7}, {8}, {9})", last_ZawodnikID + i, fnames[rnd_int_fname], lnames[rnd_int_lname], playerpositions[rnd_int_playerpositions], rnd.Next(18, 36), rnd.Next(174, 221), rnd.Next(70, 131), rnd.Next(1000000, 45000000), rnd.Next(1, last_PlayerAgentID + 1), rnd.Next(1, last_PlayerCollegeID + 1));
                        File.AppendAllText(path, main_query + ";" + Environment.NewLine);
                        OracleCommand cmd_main_query = new OracleCommand(main_query, con);
                        cmd_main_query.ExecuteNonQuery();
                    }
                    break;

                case "Trener":
                    int last_TrenerID = get_last_TrenerID();

                    //w pętli for dodawanie kolejnych rekordów (ilość "i" podana przez użytkownika)
                    for (int i = 1; i <= Int32.Parse(textBox2.Text); i++)
                    {
                        int rnd_int_fname = rnd.Next(16);
                        int rnd_int_lname = rnd.Next(16);

                        var main_query = String.Format("INSERT INTO Trener (ID_trenera, Imię, Nazwisko, Wiek, Lata_kariery, Pensja) VALUES ({0}, '{1}', '{2}', {3}, {4}, {5})", last_TrenerID + i, fnames[rnd_int_fname], lnames[rnd_int_lname], rnd.Next(40, 75), rnd.Next(0, 30), rnd.Next(500000, 10000000));
                        File.AppendAllText(path, main_query + ";" + Environment.NewLine);
                        OracleCommand cmd_main_query = new OracleCommand(main_query, con);
                        cmd_main_query.ExecuteNonQuery();
                    }
                    break;

                case "His_testow_sprawn":
                    int last_TestID = get_last_TestyID();
                    int last_TestZawodnikID = get_last_ZawodnikID();

                    //w pętli for dodawanie kolejnych rekordów (ilość "i" podana przez użytkownika)
                    for (int i = 1; i <= Int32.Parse(textBox2.Text); i++)
                    {
                        //wyszukanie ostatniej umieszczonej daty
                        var search_last_testdate = "SELECT COALESCE(MAX(data),TO_DATE('2023-01-01')) as data_testu FROM his_testow_sprawn";
                        OracleCommand cmd_search_last_testdate = new OracleCommand(search_last_testdate, con);
                        OracleDataReader reader_testdate = cmd_search_last_testdate.ExecuteReader();
                        reader_testdate.Read();
                        DateTime last_testdate = DateTime.Parse(reader_testdate["data_testu"].ToString()); //przypisanie ostatniej daty do zmiennej
                        reader_testdate.Close();
                        DateTime randomDate = last_testdate.AddDays(rnd.Next(6)); //dodanie do ostatniej daty z tabeli dni z zasięgu 0-6
                        string corrected_date = randomDate.ToString("yyyy-MM-dd"); //wrzucenie zmienionej daty do nowego stringa


                        int rnd_int_testORworkouttype = rnd.Next(8);
                        int rnd_int_testgrade = rnd.Next(14);

                        var main_query = String.Format("INSERT INTO His_testow_sprawn (ID_testu, Typ, Data, Ocena, ZAWODNIK_ID_ZAWODNIKA) VALUES ({0}, '{1}', '{2}', '{3}', {4})", last_TestID + i, testORworkouttypes[rnd_int_testORworkouttype], corrected_date, testgrades[rnd_int_testgrade], rnd.Next(1, last_TestZawodnikID + 1));
                        File.AppendAllText(path, main_query + ";" + Environment.NewLine);
                        OracleCommand cmd_main_query = new OracleCommand(main_query, con);
                        cmd_main_query.ExecuteNonQuery();
                    }
                    break;

                case "Szkoleniowiec":
                    int last_SzkoleniowiecID = get_last_SzkoleniowiecID();
                    int last_SzkoleniowiecDzialID = get_last_DzialID();

                    //w pętli for dodawanie kolejnych rekordów (ilość "i" podana przez użytkownika)
                    for (int i = 1; i <= Int32.Parse(textBox2.Text); i++)
                    {
                        int rnd_int_fname = rnd.Next(16);
                        int rnd_int_lname = rnd.Next(16);

                        var main_query = String.Format("INSERT INTO Szkoleniowiec (ID_szkoleniowca, Imię, Nazwisko, Wiek, Pensja, DZIAL_ID_DZIAŁU) VALUES ({0}, '{1}', '{2}', {3}, {4}, {5})", last_SzkoleniowiecID + i, fnames[rnd_int_fname], lnames[rnd_int_lname], rnd.Next(25, 65), rnd.Next(50000, 400000), rnd.Next(1, last_SzkoleniowiecDzialID + 1));
                        File.AppendAllText(path, main_query + ";" + Environment.NewLine);
                        OracleCommand cmd_main_query = new OracleCommand(main_query, con);
                        cmd_main_query.ExecuteNonQuery();
                    }
                    break;

                case "Trening":
                    int last_TreningID = get_last_TreningID();
                    int last_TreningHalaID = get_last_HalaID();

                    //w pętli for dodawanie kolejnych rekordów (ilość "i" podana przez użytkownika)
                    for (int i = 1; i <= Int32.Parse(textBox2.Text); i++)
                    {
                        //wyszukanie ostatniej umieszczonej daty
                        var search_last_treningdate = "SELECT COALESCE(MAX(data),TO_DATE('2023-01-01')) as data_treningu FROM trening";
                        OracleCommand cmd_search_last_treningdate = new OracleCommand(search_last_treningdate, con);
                        OracleDataReader reader_treningdate = cmd_search_last_treningdate.ExecuteReader();
                        reader_treningdate.Read();
                        DateTime last_treningdate = DateTime.Parse(reader_treningdate["data_treningu"].ToString()); //przypisanie ostatniej daty do zmiennej
                        reader_treningdate.Close();
                        DateTime randomDate = last_treningdate.AddDays(rnd.Next(6)); //dodanie do ostatniej daty z tabeli dni z zasięgu 0-6
                        string corrected_date = randomDate.ToString("yyyy-MM-dd"); //wrzucenie zmienionej daty do nowego stringa


                        int rnd_int_testORworkouttype = rnd.Next(8);

                        var main_query = String.Format("INSERT INTO Trening (ID_treningu, Typ, Data, HALA_SPORTOWA_ID_HALI) VALUES ({0}, '{1}', '{2}', {3})", last_TreningID + i, testORworkouttypes[rnd_int_testORworkouttype], corrected_date, rnd.Next(1, last_TreningHalaID));
                        File.AppendAllText(path, main_query + ";" + Environment.NewLine);
                        OracleCommand cmd_main_query = new OracleCommand(main_query, con);
                        cmd_main_query.ExecuteNonQuery();
                    }
                    break;

                case "Mecz":
                    int last_MeczID = get_last_MeczID();
                    int last_MeczTrenerID = get_last_TrenerID();

                    //w pętli for dodawanie kolejnych rekordów (ilość "i" podana przez użytkownika)
                    for (int i = 1; i <= Int32.Parse(textBox2.Text); i++)
                    {
                        //wyszukanie ostatniej umieszczonej daty
                        var search_last_meczdate = "SELECT COALESCE(MAX(data),TO_DATE('2023-01-01')) as data_meczu FROM mecz";
                        OracleCommand cmd_search_last_meczdate = new OracleCommand(search_last_meczdate, con);
                        OracleDataReader reader_meczdate = cmd_search_last_meczdate.ExecuteReader();
                        reader_meczdate.Read();
                        DateTime last_meczdate = DateTime.Parse(reader_meczdate["data_meczu"].ToString()); //przypisanie ostatniej daty do zmiennej
                        reader_meczdate.Close();
                        DateTime randomDate = last_meczdate.AddDays(rnd.Next(6)); //dodanie do ostatniej daty z tabeli dni z zasięgu 0-6
                        string corrected_date = randomDate.ToString("yyyy-MM-dd"); //wrzucenie zmienionej daty do nowego stringa


                        int rnd_int_localizations = rnd.Next(5);
                        int rnd_int_gameopponent = rnd.Next(15);

                        var main_query = String.Format("INSERT INTO Mecz (ID_meczu, Lokalizacja, Data, Przeciwnik, Wynik, TRENER_ID_TRENERA) VALUES ({0}, '{1}', '{2}', '{3}', '{4}:{5}', {6})", last_MeczID + i, localizations[rnd_int_localizations], corrected_date, gameopponents[rnd_int_gameopponent], rnd.Next(80, 140), rnd.Next(80, 140), rnd.Next(1, last_MeczTrenerID + 1));
                        File.AppendAllText(path, main_query + ";" + Environment.NewLine);
                        OracleCommand cmd_main_query = new OracleCommand(main_query, con);
                        cmd_main_query.ExecuteNonQuery();
                    }
                    break;

                case "Statystyki":
                    int last_StatystykiID = get_last_StatystykiID();

                    //w pętli for dodawanie kolejnych rekordów (ilość "i" podana przez użytkownika)
                    for (int i = 1; i <= Int32.Parse(textBox2.Text); i++)
                    {
                        var main_query = String.Format("INSERT INTO Statystyki (ID_STATYSTYKI, Punkty, Asysty, Zbiórki, Bloki, Przechwyty, MECZ_ID_MECZU) VALUES ({0}, {1}, {2}, {3}, {4}, {5}, {0})", last_StatystykiID + i, rnd.Next(80, 140), rnd.Next(15, 30), rnd.Next(25, 55), rnd.Next(2, 10), rnd.Next(4, 12));
                        File.AppendAllText(path, main_query + ";" + Environment.NewLine);
                        OracleCommand cmd_main_query = new OracleCommand(main_query, con);
                        cmd_main_query.ExecuteNonQuery();
                    }
                    for (int i = 1; i <= Int32.Parse(textBox2.Text); i++)
                    {
                        var main_query = String.Format("UPDATE Mecz SET STATYSTYKI_ID_STATYSTYKI={0} WHERE Mecz.ID_meczu={0}", last_StatystykiID + i);
                        File.AppendAllText(path, main_query + ";" + Environment.NewLine);
                        OracleCommand cmd_main_query = new OracleCommand(main_query, con);
                        cmd_main_query.ExecuteNonQuery();
                    }
                    break;

                case "relation_7":
                    for (int i = 1; i <= Int32.Parse(textBox2.Text); i++)
                    {
                        int last_Rel7TreningID = get_last_TreningID();
                        int last_Rel7ZawodnikID = get_last_ZawodnikID();
                        int last_Rel7similiar = 0;
                        do
                        {
                            int trening_id_treningu = rnd.Next(1, last_Rel7TreningID + 1);
                            int zawodnik_id_zawodnika = rnd.Next(1, last_Rel7ZawodnikID + 1);

                            var search_if_similar = "SELECT COUNT(1) AS liczba_wierszy FROM RELATION_7 WHERE TRENING_ID_TRENINGU=" + trening_id_treningu + " AND ZAWODNIK_ID_ZAWODNIKA=" + zawodnik_id_zawodnika;
                            OracleCommand cmd_search_if_similar = new OracleCommand(search_if_similar, con);
                            OracleDataReader reader_similarity = cmd_search_if_similar.ExecuteReader();
                            reader_similarity.Read();
                            last_Rel7similiar = Int32.Parse(reader_similarity["liczba_wierszy"].ToString());
                            reader_similarity.Close();

                            if (last_Rel7similiar == 0)
                            {
                                var main_query = String.Format("INSERT INTO relation_7 (ZAWODNIK_ID_ZAWODNIKA, TRENING_ID_TRENINGU) VALUES ({0}, {1})", zawodnik_id_zawodnika, trening_id_treningu);
                                File.AppendAllText(path, main_query + ";" + Environment.NewLine);
                                OracleCommand cmd_main_query = new OracleCommand(main_query, con);
                                cmd_main_query.ExecuteNonQuery();
                            }
                        }
                        while (last_Rel7similiar != 0);
                    }
                    break;

                case "relation_8":
                    for (int i = 1; i <= Int32.Parse(textBox2.Text); i++)
                    {
                        int last_Rel8TreningID = get_last_TreningID();
                        int last_Rel8SzkoleniowiecID = get_last_SzkoleniowiecID();
                        int last_Rel8similiar = 0;
                        do
                        {
                            int trening_id_treningu = rnd.Next(1, last_Rel8TreningID + 1);
                            int szkoleniowiec_id_szkoleniowca = rnd.Next(1, last_Rel8SzkoleniowiecID + 1);

                            var search_if_similar = "SELECT COUNT(1) AS liczba_wierszy FROM RELATION_8 WHERE TRENING_ID_TRENINGU=" + trening_id_treningu + " AND SZKOLENIOWIEC_ID_SZKOLENIOWCA=" + szkoleniowiec_id_szkoleniowca;
                            OracleCommand cmd_search_if_similar = new OracleCommand(search_if_similar, con);
                            OracleDataReader reader_similarity = cmd_search_if_similar.ExecuteReader();
                            reader_similarity.Read();
                            last_Rel8similiar = Int32.Parse(reader_similarity["liczba_wierszy"].ToString());
                            reader_similarity.Close();

                            if (last_Rel8similiar == 0)
                            {
                                var main_query = String.Format("INSERT INTO relation_8 (TRENING_ID_TRENINGU, SZKOLENIOWIEC_ID_SZKOLENIOWCA) VALUES ({0}, {1})", trening_id_treningu, szkoleniowiec_id_szkoleniowca);
                                File.AppendAllText(path, main_query + ";" + Environment.NewLine);
                                OracleCommand cmd_main_query = new OracleCommand(main_query, con);
                                cmd_main_query.ExecuteNonQuery();
                            }
                        }
                        while (last_Rel8similiar != 0);
                    }
                    break;

                case "relation_14":
                    for (int i = 1; i <= Int32.Parse(textBox2.Text); i++)
                    {
                        int last_Rel14MeczID = get_last_MeczID();
                        int last_Rel14ZawodnikID = get_last_ZawodnikID();
                        int last_Rel14similiar = 0;
                        do
                        {
                            int mecz_id_meczu = rnd.Next(1, last_Rel14MeczID + 1);
                            int zawodnik_id_zawodnika = rnd.Next(1, last_Rel14ZawodnikID + 1);

                            var search_if_similar = "SELECT COUNT(1) AS liczba_wierszy FROM RELATION_14 WHERE MECZ_ID_MECZU=" + mecz_id_meczu + " AND ZAWODNIK_ID_ZAWODNIKA=" + zawodnik_id_zawodnika;
                            OracleCommand cmd_search_if_similar = new OracleCommand(search_if_similar, con);
                            OracleDataReader reader_similarity = cmd_search_if_similar.ExecuteReader();
                            reader_similarity.Read();
                            last_Rel14similiar = Int32.Parse(reader_similarity["liczba_wierszy"].ToString());
                            reader_similarity.Close();

                            if (last_Rel14similiar == 0)
                            {
                                var main_query = String.Format("INSERT INTO relation_14 (MECZ_ID_MECZU, ZAWODNIK_ID_ZAWODNIKA) VALUES ({0}, {1})", mecz_id_meczu, zawodnik_id_zawodnika);
                                File.AppendAllText(path, main_query + ";" + Environment.NewLine);
                                OracleCommand cmd_main_query = new OracleCommand(main_query, con);
                                cmd_main_query.ExecuteNonQuery();
                            }
                        }
                        while (last_Rel14similiar != 0);
                    }
                    break;

                case "all":
                    //pobranie wszystkich ostatnich ID z tabel. gdy jedna z tabel zostanie wypełniona następuje przypisanie do poniższych zmiennych na nowo pobranymi ostatnim ID, by kolejne inserty (do tabel, które mogą korzystać z tych już zmienionych) miały już "odświeżone" informacje
                    int last_allCollegeID = get_last_CollegeID();
                    int last_allAgentID = get_last_AgentID();
                    int last_allZawodnikID = get_last_ZawodnikID();
                    int last_allTestID = get_last_TestyID();
                    int last_allTrenerID = get_last_TrenerID();
                    int last_allDzialID = get_last_DzialID();
                    int last_allSzkoleniowiecID = get_last_SzkoleniowiecID();
                    int last_allHalaID = get_last_HalaID();
                    int last_allTreningID = get_last_TreningID();
                    int last_allMeczID = get_last_MeczID();
                    int last_allStatystykiID = get_last_StatystykiID();

                    //DODANIE WIERSZY DO TABELI AGENT
                    for (int i = 1; i <= Int32.Parse(textBox2.Text); i++)
                    {
                        int rnd_int_fname = rnd.Next(16);
                        int rnd_int_lname = rnd.Next(16);
                        //var main_query = String.Format("INSERT INTO Agent (ID_Agenta, Imię, Nazwisko, Pensja) VALUES({0}, 'przykład' , 'przykładowy', {1})", last_id + i, rnd.Next(20000, 80000));
                        var main_query = String.Format("INSERT INTO Agent (ID_Agenta, Imię, Nazwisko, Pensja) VALUES({0}, '{1}' , '{2}', {3})", last_allAgentID + i, fnames[rnd_int_fname], lnames[rnd_int_lname], rnd.Next(20000, 80000));
                        File.AppendAllText(path, main_query + ";" + Environment.NewLine);
                        OracleCommand cmd_main_query = new OracleCommand(main_query, con);
                        cmd_main_query.ExecuteNonQuery();
                    }
                    last_allAgentID = get_last_AgentID(); //przypisanie do zmiennej na nowo pobranym ostatnim ID

                    //DODANIE WIERSZY DO TABELI COLLEGE
                    for (int i = 1; i <= Int32.Parse(textBox2.Text); i++)
                    {
                        int rnd_int_collegestate = rnd.Next(13);
                        int rnd_int_collegecity = rnd.Next(13);
                        var main_query = String.Format("INSERT INTO College (ID_college, Stan, Miejscowość)VALUES({0}, '{1}', '{2}')", last_allCollegeID + i, collegestates[rnd_int_collegestate], collegecities[rnd_int_collegecity]);
                        File.AppendAllText(path, main_query + ";" + Environment.NewLine);
                        OracleCommand cmd_main_query = new OracleCommand(main_query, con);
                        cmd_main_query.ExecuteNonQuery();
                    }
                    last_allCollegeID = get_last_CollegeID();

                    //DODANIE WIERSZY DO TABELI ZAWODNIK
                    for (int i = 1; i <= Int32.Parse(textBox2.Text); i++)
                    {
                        int rnd_int_fname = rnd.Next(16);
                        int rnd_int_lname = rnd.Next(16);
                        int rnd_int_playerpositions = rnd.Next(4);

                        var main_query = String.Format("INSERT INTO Zawodnik (ID_zawodnika, Imię, Nazwisko, Pozycja, Wiek, Wzrost, Waga, Kontrakt, AGENT_ID_AGENTA, COLLEGE_ID_COLLEGE) VALUES ({0}, '{1}', '{2}', '{3}', {4}, {5}, {6}, {7}, {8}, {9})", last_allZawodnikID + i, fnames[rnd_int_fname], lnames[rnd_int_lname], playerpositions[rnd_int_playerpositions], rnd.Next(18, 36), rnd.Next(174, 221), rnd.Next(70, 131), rnd.Next(1000000, 45000000), rnd.Next(1, last_allAgentID + 1), rnd.Next(1, last_allCollegeID + 1));
                        File.AppendAllText(path, main_query + ";" + Environment.NewLine);
                        OracleCommand cmd_main_query = new OracleCommand(main_query, con);
                        cmd_main_query.ExecuteNonQuery();
                    }
                    last_allZawodnikID = get_last_ZawodnikID();

                    //DODANIE WIERSZY DO TABELI HIS_TESTOW_SPRAWN
                    for (int i = 1; i <= Int32.Parse(textBox2.Text); i++)
                    {
                        //wyszukanie ostatniej umieszczonej daty
                        var search_last_testdate = "SELECT COALESCE(MAX(data),TO_DATE('2023-01-01')) as data_testu FROM his_testow_sprawn";
                        OracleCommand cmd_search_last_testdate = new OracleCommand(search_last_testdate, con);
                        OracleDataReader reader_testdate = cmd_search_last_testdate.ExecuteReader();
                        reader_testdate.Read();
                        DateTime last_testdate = DateTime.Parse(reader_testdate["data_testu"].ToString()); //przypisanie ostatniej daty do zmiennej
                        reader_testdate.Close();
                        DateTime randomDate = last_testdate.AddDays(rnd.Next(6)); //dodanie do ostatniej daty z tabeli dni z zasięgu 0-6
                        string corrected_date = randomDate.ToString("yyyy-MM-dd"); //wrzucenie zmienionej daty do nowego stringa


                        int rnd_int_testORworkouttype = rnd.Next(8);
                        int rnd_int_testgrade = rnd.Next(14);

                        var main_query = String.Format("INSERT INTO His_testow_sprawn (ID_testu, Typ, Data, Ocena, ZAWODNIK_ID_ZAWODNIKA) VALUES ({0}, '{1}', '{2}', '{3}', {4})", last_allTestID + i, testORworkouttypes[rnd_int_testORworkouttype], corrected_date, testgrades[rnd_int_testgrade], rnd.Next(1, last_allZawodnikID + 1));
                        File.AppendAllText(path, main_query + ";" + Environment.NewLine);
                        OracleCommand cmd_main_query = new OracleCommand(main_query, con);
                        cmd_main_query.ExecuteNonQuery();
                    }
                    last_allTestID = get_last_TestyID();

                    //DODANIE WIERSZY DO TABELI TRENER
                    for (int i = 1; i <= Int32.Parse(textBox2.Text); i++)
                    {
                        int rnd_int_fname = rnd.Next(16);
                        int rnd_int_lname = rnd.Next(16);

                        var main_query = String.Format("INSERT INTO Trener (ID_trenera, Imię, Nazwisko, Wiek, Lata_kariery, Pensja) VALUES ({0}, '{1}', '{2}', {3}, {4}, {5})", last_allTrenerID + i, fnames[rnd_int_fname], lnames[rnd_int_lname], rnd.Next(40, 75), rnd.Next(0, 30), rnd.Next(500000, 10000000));
                        File.AppendAllText(path, main_query + ";" + Environment.NewLine);
                        OracleCommand cmd_main_query = new OracleCommand(main_query, con);
                        cmd_main_query.ExecuteNonQuery();
                    }
                    last_allTrenerID = get_last_TrenerID();

                    //DODANIE WIERSZY DO TABELI DZIAL
                    for (int i = 1; i <= Int32.Parse(textBox2.Text); i++)
                    {
                        int rnd_int_departmentspecialization = rnd.Next(8);
                        var main_query = String.Format("INSERT INTO Dzial (ID_działu, Specjalizacja) VALUES ({0}, '{1}')", last_allDzialID + i, departmentspecializations[rnd_int_departmentspecialization]);
                        File.AppendAllText(path, main_query + ";" + Environment.NewLine);
                        OracleCommand cmd_main_query = new OracleCommand(main_query, con);
                        cmd_main_query.ExecuteNonQuery();
                    }
                    last_allDzialID = get_last_DzialID();

                    //DODANIE WIERSZY DO TABELI SZKOLENIOWIEC
                    for (int i = 1; i <= Int32.Parse(textBox2.Text); i++)
                    {
                        int rnd_int_fname = rnd.Next(16);
                        int rnd_int_lname = rnd.Next(16);

                        var main_query = String.Format("INSERT INTO Szkoleniowiec (ID_szkoleniowca, Imię, Nazwisko, Wiek, Pensja, DZIAL_ID_DZIAŁU) VALUES ({0}, '{1}', '{2}', {3}, {4}, {5})", last_allSzkoleniowiecID + i, fnames[rnd_int_fname], lnames[rnd_int_lname], rnd.Next(25, 65), rnd.Next(50000, 400000), rnd.Next(1, last_allDzialID + 1));
                        File.AppendAllText(path, main_query + ";" + Environment.NewLine);
                        OracleCommand cmd_main_query = new OracleCommand(main_query, con);
                        cmd_main_query.ExecuteNonQuery();
                    }
                    last_allSzkoleniowiecID = get_last_SzkoleniowiecID();

                    //DODANIE WIERSZY DO TABELI HALA_SPORTOWA
                    for (int i = 1; i <= Int32.Parse(textBox2.Text); i++)
                    {
                        int rnd_int_localization = rnd.Next(5);
                        var main_query = String.Format("INSERT INTO hala_sportowa (ID_hali, lokalizacja) VALUES ({0}, '{1}')", last_allHalaID + i, localizations[rnd_int_localization]);
                        File.AppendAllText(path, main_query + ";" + Environment.NewLine);
                        OracleCommand cmd_main_query = new OracleCommand(main_query, con);
                        cmd_main_query.ExecuteNonQuery();
                    }
                    last_allHalaID = get_last_HalaID();

                    //DODANIE WIERSZY DO TABELI TRENING
                    for (int i = 1; i <= Int32.Parse(textBox2.Text); i++)
                    {
                        //wyszukanie ostatniej umieszczonej daty
                        var search_last_treningdate = "SELECT COALESCE(MAX(data),TO_DATE('2023-01-01')) as data_treningu FROM trening";
                        OracleCommand cmd_search_last_treningdate = new OracleCommand(search_last_treningdate, con);
                        OracleDataReader reader_treningdate = cmd_search_last_treningdate.ExecuteReader();
                        reader_treningdate.Read();
                        DateTime last_treningdate = DateTime.Parse(reader_treningdate["data_treningu"].ToString()); //przypisanie ostatniej daty do zmiennej
                        reader_treningdate.Close();
                        DateTime randomDate = last_treningdate.AddDays(rnd.Next(6)); //dodanie do ostatniej daty z tabeli dni z zasięgu 0-6
                        string corrected_date = randomDate.ToString("yyyy-MM-dd"); //wrzucenie zmienionej daty do nowego stringa


                        int rnd_int_testORworkouttype = rnd.Next(8);

                        var main_query = String.Format("INSERT INTO Trening (ID_treningu, Typ, Data, HALA_SPORTOWA_ID_HALI) VALUES ({0}, '{1}', '{2}', {3})", last_allTreningID + i, testORworkouttypes[rnd_int_testORworkouttype], corrected_date, rnd.Next(1, last_allHalaID + 1));
                        File.AppendAllText(path, main_query + ";" + Environment.NewLine);
                        OracleCommand cmd_main_query = new OracleCommand(main_query, con);
                        cmd_main_query.ExecuteNonQuery();
                    }
                    last_allTreningID = get_last_TreningID();

                    //DODANIE WIERSZY DO TABELI MECZ
                    for (int i = 1; i <= Int32.Parse(textBox2.Text); i++)
                    {
                        //wyszukanie ostatniej umieszczonej daty
                        var search_last_meczdate = "SELECT COALESCE(MAX(data),TO_DATE('2023-01-01')) as data_meczu FROM mecz";
                        OracleCommand cmd_search_last_meczdate = new OracleCommand(search_last_meczdate, con);
                        OracleDataReader reader_meczdate = cmd_search_last_meczdate.ExecuteReader();
                        reader_meczdate.Read();
                        DateTime last_meczdate = DateTime.Parse(reader_meczdate["data_meczu"].ToString()); //przypisanie ostatniej daty do zmiennej
                        reader_meczdate.Close();
                        DateTime randomDate = last_meczdate.AddDays(rnd.Next(6)); //dodanie do ostatniej daty z tabeli dni z zasięgu 0-6
                        string corrected_date = randomDate.ToString("yyyy-MM-dd"); //wrzucenie zmienionej daty do nowego stringa


                        int rnd_int_localizations = rnd.Next(5);
                        int rnd_int_gameopponent = rnd.Next(15);

                        var main_query = String.Format("INSERT INTO Mecz (ID_meczu, Lokalizacja, Data, Przeciwnik, Wynik, TRENER_ID_TRENERA) VALUES ({0}, '{1}', '{2}', '{3}', '{4}:{5}', {6})", last_allMeczID + i, localizations[rnd_int_localizations], corrected_date, gameopponents[rnd_int_gameopponent], rnd.Next(80, 140), rnd.Next(80, 140), rnd.Next(1, last_allTrenerID + 1));
                        File.AppendAllText(path, main_query + ";" + Environment.NewLine);
                        OracleCommand cmd_main_query = new OracleCommand(main_query, con);
                        cmd_main_query.ExecuteNonQuery();
                    }
                    last_allMeczID = get_last_MeczID();

                    //DODANIE WIERSZY DO TABELI STATYSTYKI I ZAKTUALIZOWANIE TABELI MECZ
                    for (int i = 1; i <= Int32.Parse(textBox2.Text); i++)
                    {
                        var main_query = String.Format("INSERT INTO Statystyki (ID_STATYSTYKI, Punkty, Asysty, Zbiórki, Bloki, Przechwyty, MECZ_ID_MECZU) VALUES ({0}, {1}, {2}, {3}, {4}, {5}, {0})", last_allStatystykiID + i, rnd.Next(80, 140), rnd.Next(15, 30), rnd.Next(25, 55), rnd.Next(2, 10), rnd.Next(4, 12));
                        File.AppendAllText(path, main_query + ";" + Environment.NewLine);
                        OracleCommand cmd_main_query = new OracleCommand(main_query, con);
                        cmd_main_query.ExecuteNonQuery();
                    }
                    for (int i = 1; i <= Int32.Parse(textBox2.Text); i++)
                    {
                        var main_query = String.Format("UPDATE Mecz SET STATYSTYKI_ID_STATYSTYKI={0} WHERE Mecz.ID_meczu={0}", last_allStatystykiID + i);
                        File.AppendAllText(path, main_query + ";" + Environment.NewLine);
                        OracleCommand cmd_main_query = new OracleCommand(main_query, con);
                        cmd_main_query.ExecuteNonQuery();
                    }
                    last_allStatystykiID = get_last_StatystykiID();

                    //DODANIE WIERSZY DO TABELI RELATION_7  -   ZAWODNIK,TRENING
                    for (int i = 1; i <= Int32.Parse(textBox2.Text); i++)
                    {
                        int last_similiar = 0;
                        do
                        {
                            int trening_id_treningu = rnd.Next(1, last_allTreningID + 1);
                            int zawodnik_id_zawodnika = rnd.Next(1, last_allZawodnikID + 1);

                            var search_if_similar = "SELECT COUNT(1) AS liczba_wierszy FROM RELATION_7 WHERE TRENING_ID_TRENINGU=" + trening_id_treningu + " AND ZAWODNIK_ID_ZAWODNIKA=" + zawodnik_id_zawodnika;
                            OracleCommand cmd_search_if_similar = new OracleCommand(search_if_similar, con);
                            OracleDataReader reader_similarity = cmd_search_if_similar.ExecuteReader();
                            reader_similarity.Read();
                            last_similiar = Int32.Parse(reader_similarity["liczba_wierszy"].ToString());
                            reader_similarity.Close();

                            if (last_similiar == 0)
                            {
                                var main_query = String.Format("INSERT INTO relation_7 (ZAWODNIK_ID_ZAWODNIKA, TRENING_ID_TRENINGU) VALUES ({0}, {1})", zawodnik_id_zawodnika, trening_id_treningu);
                                File.AppendAllText(path, main_query + ";" + Environment.NewLine);
                                OracleCommand cmd_main_query = new OracleCommand(main_query, con);
                                cmd_main_query.ExecuteNonQuery();
                            }
                        }
                        while (last_similiar != 0);
                    }

                    //DODANIE WIERSZY DO TABELI RELATION_8  -   TRENING,SZKOLENIOWIEC
                    for (int i = 1; i <= Int32.Parse(textBox2.Text); i++)
                    {
                        int last_similiar = 0;
                        do
                        {
                            int trening_id_treningu = rnd.Next(1, last_allTreningID + 1);
                            int szkoleniowiec_id_szkoleniowca = rnd.Next(1, last_allSzkoleniowiecID + 1);

                            var search_if_similar = "SELECT COUNT(1) AS liczba_wierszy FROM RELATION_8 WHERE TRENING_ID_TRENINGU=" + trening_id_treningu + " AND SZKOLENIOWIEC_ID_SZKOLENIOWCA=" + szkoleniowiec_id_szkoleniowca;
                            OracleCommand cmd_search_if_similar = new OracleCommand(search_if_similar, con);
                            OracleDataReader reader_similarity = cmd_search_if_similar.ExecuteReader();
                            reader_similarity.Read();
                            last_similiar = Int32.Parse(reader_similarity["liczba_wierszy"].ToString());
                            reader_similarity.Close();

                            if (last_similiar == 0)
                            {
                                var main_query = String.Format("INSERT INTO relation_8 (TRENING_ID_TRENINGU, SZKOLENIOWIEC_ID_SZKOLENIOWCA) VALUES ({0}, {1})", trening_id_treningu, szkoleniowiec_id_szkoleniowca);
                                File.AppendAllText(path, main_query + ";" + Environment.NewLine);
                                OracleCommand cmd_main_query = new OracleCommand(main_query, con);
                                cmd_main_query.ExecuteNonQuery();
                            }
                        }
                        while (last_similiar != 0);
                    }

                    //DODANIE WIERSZY DO TABELI RELATION_14  -   MECZ,ZAWODNIK
                    for (int i = 1; i <= Int32.Parse(textBox2.Text); i++)
                    {
                        int last_similiar;
                        do
                        {
                            int mecz_id_meczu = rnd.Next(1, last_allMeczID + 1);
                            int zawodnik_id_zawodnika = rnd.Next(1, last_allZawodnikID + 1);

                            var search_if_similar = "SELECT COUNT(1) AS liczba_wierszy FROM RELATION_14 WHERE MECZ_ID_MECZU=" + mecz_id_meczu + " AND ZAWODNIK_ID_ZAWODNIKA=" + zawodnik_id_zawodnika;
                            OracleCommand cmd_search_if_similar = new OracleCommand(search_if_similar, con);
                            OracleDataReader reader_similarity = cmd_search_if_similar.ExecuteReader();
                            reader_similarity.Read();
                            last_similiar = Int32.Parse(reader_similarity["liczba_wierszy"].ToString());
                            reader_similarity.Close();

                            if (last_similiar == 0)
                            {
                                var main_query = String.Format("INSERT INTO relation_14 (MECZ_ID_MECZU, ZAWODNIK_ID_ZAWODNIKA) VALUES ({0}, {1})", mecz_id_meczu, zawodnik_id_zawodnika);
                                File.AppendAllText(path, main_query + ";" + Environment.NewLine);
                                OracleCommand cmd_main_query = new OracleCommand(main_query, con);
                                cmd_main_query.ExecuteNonQuery();
                            }
                        }
                        while(last_similiar!=0);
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

    }
}
