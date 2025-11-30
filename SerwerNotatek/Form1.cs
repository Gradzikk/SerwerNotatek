using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace SerwerNotatek
{
    public partial class Form1 : Form
    {
        private Dictionary<string, List<Notatka>> userNotes = new Dictionary<string, List<Notatka>>();
        private TcpListener listener;
        private bool running = false;
        private int port = 5000;
        private Szyfrowanie szyfr = new Szyfrowanie();
        private string currentUser = "";
        private string desktopPath;

        public Form1()
        {
            InitializeComponent();
            desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

            // Ustaw pole has³a jako edytowalne
            txtPassword.ReadOnly = false;
            txtPassword.UseSystemPasswordChar = true; // Ukryj wpisywany tekst

            LoadAllNotes();
            RefreshUsersList();
            StartServer();
        }

        private void StartServer()
        {
            try
            {
                listener = new TcpListener(IPAddress.Any, port);
                listener.Start();
                running = true;
                lblStatus.Text = "Serwer uruchomiony na porcie {port}";
                lblStatus.ForeColor = System.Drawing.Color.Green;
                Task.Run(() => AcceptClients());
            }
            catch (Exception ex)
            {
                lblStatus.Text = "B³¹d: " + ex.Message;
                lblStatus.ForeColor = System.Drawing.Color.Red;
            }
        }

        private void AcceptClients()
        {
            while (running)
            {
                try
                {
                    TcpClient client = listener.AcceptTcpClient();
                    Task.Run(() => HandleClient(client));
                }
                catch { }
            }
        }

        private void HandleClient(TcpClient client)
        {
            try
            {
                NetworkStream stream = client.GetStream();
                byte[] buffer = new byte[1024];
                int read = stream.Read(buffer, 0, buffer.Length);
                string request = Encoding.UTF8.GetString(buffer, 0, read);

                if (request.StartsWith("SYNC|"))
                {
                    string username = request.Substring(5);
                    LoadAllNotes();
                    Invoke((Action)(() => RefreshUsersList()));
                    SendNotes(stream, username);
                }

                stream.Close();
                client.Close();
            }
            catch { }
        }

        private void SendNotes(NetworkStream stream, string username)
        {
            if (!userNotes.ContainsKey(username))
            {
                userNotes[username] = new List<Notatka>();
            }

            foreach (var note in userNotes[username])
            {
                string json = System.Text.Json.JsonSerializer.Serialize(note);
                byte[] payload = Encoding.UTF8.GetBytes(json);

                byte lenHi = (byte)((payload.Length >> 8) & 0xFF);
                byte lenLo = (byte)(payload.Length & 0xFF);
                byte type = 0x01;

                byte[] frame = new byte[3 + payload.Length];
                frame[0] = lenHi;
                frame[1] = lenLo;
                frame[2] = type;
                Array.Copy(payload, 0, frame, 3, payload.Length);

                stream.Write(frame, 0, frame.Length);
                stream.Flush();
            }

            byte[] endFrame = new byte[3];
            endFrame[0] = 0;
            endFrame[1] = 0;
            endFrame[2] = 0xFF;
            stream.Write(endFrame, 0, endFrame.Length);
        }

        private void LoadAllNotes()
        {
            userNotes.Clear();

            string[] files = Directory.GetFiles(desktopPath, "*_notes.xml");

            foreach (string file in files)
            {
                string fileName = Path.GetFileName(file);
                string username = fileName.Replace("_notes.xml", "");

                if (username == "server") continue;

                try
                {
                    if (File.Exists(file))
                    {
                        XDocument doc = XDocument.Load(file);
                        List<Notatka> notes = new List<Notatka>();

                        foreach (var elem in doc.Descendants("note"))
                        {
                            notes.Add(new Notatka
                            {
                                Id = Guid.Parse(elem.Attribute("id")?.Value ?? Guid.NewGuid().ToString()),
                                Title = elem.Element("title")?.Value ?? "",
                                Body = elem.Element("body")?.Value ?? "",
                                Created = elem.Element("created")?.Value ?? "",
                                Tags = elem.Element("tags")?.Value ?? "",
                                PasswordSerwer = elem.Element("password_serwer")?.Value ?? ""
                            });
                        }

                        if (notes.Count > 0)
                        {
                            userNotes[username] = notes;
                        }
                    }
                }
                catch { }
            }
        }

        private void RefreshUsersList()
        {
            lstUsers.Items.Clear();
            foreach (var user in userNotes.Keys)
                lstUsers.Items.Add(user);
        }

        private void RefreshBtn_Click(object sender, EventArgs e)
        {
            LoadAllNotes();
            RefreshUsersList();
            // Poprawiona wiadomoœæ z rzeczywist¹ liczb¹ u¿ytkowników
            MessageBox.Show("Odœwie¿ono! Znaleziono {userNotes.Count} u¿ytkowników.");
        }

        private void lstUsers_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstUsers.SelectedIndex < 0) return;
            currentUser = lstUsers.Items[lstUsers.SelectedIndex].ToString();
            RefreshNotes();
        }

        private void RefreshNotes()
        {
            lstNotes.Items.Clear();
            txtContent.Text = "";
            txtPassword.Text = ""; // Wyczyœæ pole has³a przy zmianie u¿ytkownika

            if (userNotes.ContainsKey(currentUser))
            {
                foreach (var n in userNotes[currentUser])
                    lstNotes.Items.Add(n.Title);
            }
        }

        private void lstNotes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstNotes.SelectedIndex < 0 || string.IsNullOrEmpty(currentUser)) return;

            if (userNotes.ContainsKey(currentUser) && lstNotes.SelectedIndex < userNotes[currentUser].Count)
            {
                Notatka n = userNotes[currentUser][lstNotes.SelectedIndex];
                txtContent.Text = n.Body;
                // USUNIÊTO AUTOMATYCZNE WYŒWIETLANIE HAS£A
                txtPassword.Text = ""; // Wyczyœæ pole has³a przy zmianie notatki
            }
        }

        private void btnDecrypt_Click(object sender, EventArgs e)
        {
            if (lstNotes.SelectedIndex < 0 || string.IsNullOrEmpty(currentUser)) return;

            if (!userNotes.ContainsKey(currentUser) || lstNotes.SelectedIndex >= userNotes[currentUser].Count)
                return;

            Notatka n = userNotes[currentUser][lstNotes.SelectedIndex];
            string userPassword = txtPassword.Text;

            if (!string.IsNullOrEmpty(userPassword))
            {
                try
                {
                    string decrypted = szyfr.Odszyfruj(n.Body, userPassword);
                    txtContent.Text = decrypted;
                    MessageBox.Show("Odszyfrowano!");
                }
                catch
                {
                    MessageBox.Show("B³¹d odszyfrowania! SprawdŸ has³o.");
                }
            }
            else
            {
                MessageBox.Show("Wpisz has³o do odszyfrowania!");
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentUser)) return;
            string query = txtSearch.Text.ToLower();
            lstNotes.Items.Clear();

            if (userNotes.ContainsKey(currentUser))
            {
                foreach (var n in userNotes[currentUser])
                {
                    if (n.Title.ToLower().Contains(query) || n.Tags.ToLower().Contains(query))
                        lstNotes.Items.Add(n.Title);
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            LoadAllNotes();
            XDocument doc = new XDocument(new XElement("server"));

            foreach (var user in userNotes)
            {
                XElement userElem = new XElement("user", new XAttribute("name", user.Key));
                foreach (var n in user.Value)
                {
                    userElem.Add(new XElement("note",
                        new XAttribute("id", n.Id),
                        new XAttribute("version", 1),
                        new XElement("title", n.Title),
                        new XElement("created", n.Created),
                        new XElement("body", n.Body),
                        new XElement("tags", n.Tags),
                        new XElement("password_serwer", n.PasswordSerwer)
                    ));
                }
                doc.Root.Add(userElem);
            }

            string savePath = Path.Combine(desktopPath, "server_notes.xml");
            doc.Save(savePath);
            MessageBox.Show("Zapisano!");
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            running = false;
            if (listener != null)
                listener.Stop();
            base.OnFormClosing(e);
        }

        public class Notatka
        {
            public Guid Id { get; set; }
            public string Title { get; set; }
            public string Body { get; set; }
            public string Created { get; set; }
            public string Tags { get; set; }
            public string PasswordSerwer { get; set; }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }

    public class Szyfrowanie
    {
        public string Szyfruj(string tekst, string haslo)
        {
            byte[] text = Encoding.UTF8.GetBytes(tekst);
            byte[] pass = Encoding.UTF8.GetBytes(haslo);
            byte[] enc = new byte[text.Length];
            for (int i = 0; i < text.Length; i++)
                enc[i] = (byte)(text[i] ^ pass[i % pass.Length]);
            return Convert.ToBase64String(enc);
        }

        public string Odszyfruj(string encrypted, string haslo)
        {
            byte[] enc = Convert.FromBase64String(encrypted);
            byte[] pass = Encoding.UTF8.GetBytes(haslo);
            byte[] dec = new byte[enc.Length];
            for (int i = 0; i < enc.Length; i++)
                dec[i] = (byte)(enc[i] ^ pass[i % pass.Length]);
            return Encoding.UTF8.GetString(dec);
        }
    }
}