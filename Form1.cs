using System;
using System.Data.SQLite;
using System.Windows.Forms;
using PdfSharp.Pdf;
using PdfSharp.Drawing;

namespace lina_ans_najiya_app
{
    public partial class Form1 : Form
    {
        private const int GlobalTicketLimit = 50;

        public Form1()
        {
            InitializeComponent();

            // Ticket quantity
            numericUpDown1.Minimum = 1;
            numericUpDown1.Maximum = 2;
            numericUpDown1.Value = 1;

            // Age input
            numericUpDownAge.Minimum = 1;
            numericUpDownAge.Maximum = 120;
            numericUpDownAge.Value = 18; // default age

            // Images
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
        }

        private int GetTotalTicketsSold()
        {
            using var con = Database.GetConnection();
            con.Open();

            using var cmd = new SQLiteCommand("SELECT COUNT(*) FROM Tickets", con);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        private void btnBuyTicket_Click(object sender, EventArgs e)
        {/*
            string username = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string eventName = cmbEvent.Text;
            string ticketType = cmbTicketType.Text;

            // ✅ Age comes from NumericUpDown
            int age = (int)numericUpDownAge.Value;

            // Check required fields
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(eventName) ||
                string.IsNullOrWhiteSpace(ticketType))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            int requestedTickets = (int)numericUpDown1.Value;
            int soldTickets = GetTotalTicketsSold();

            if (soldTickets + requestedTickets > GlobalTicketLimit)
            {
                MessageBox.Show($"Only {GlobalTicketLimit - soldTickets} tickets remaining.");
                return;
            }

            using var con = Database.GetConnection();
            con.Open();

            for (int i = 0; i < requestedTickets; i++)
            {
                var cmd = new SQLiteCommand(
                    "INSERT INTO Tickets (Name, Age, Email, Event, TicketType) VALUES (@n,@a,@e,@ev,@t)",
                    con);

                cmd.Parameters.AddWithValue("@n", username);
                cmd.Parameters.AddWithValue("@a", age);
                cmd.Parameters.AddWithValue("@e", email);
                cmd.Parameters.AddWithValue("@ev", eventName);
                cmd.Parameters.AddWithValue("@t", ticketType);
                cmd.ExecuteNonQuery();

                cmd = new SQLiteCommand("SELECT last_insert_rowid()", con);
                long ticketId = (long)cmd.ExecuteScalar();

                GeneratePDFTicket(ticketId, username, age, email, eventName, ticketType);
            }
            */
            //MessageBox.Show($"{requestedTickets} ticket(s) purchased successfully!");
            MessageBox.Show($"ticket(s) purchased successfully!");
        }

        private void GeneratePDFTicket(long ticketNumber, string username, int age, string email, string eventName, string ticketType)
        {
            string fileName = $"Ticket_{ticketNumber}_{username}.pdf";

            PdfDocument document = new PdfDocument();
            PdfPage page = document.AddPage();
            XGraphics gfx = XGraphics.FromPdfPage(page);

            XFont titleFont = new XFont("Verdana", 20, XFontStyleEx.Bold);
            XFont bodyFont = new XFont("Verdana", 12, XFontStyleEx.Regular);

            int y = 40;

            gfx.DrawString(
                "EVENT TICKET",
                titleFont,
                XBrushes.Black,
                new XRect(0, y, page.Width.Point, page.Height.Point),
                XStringFormats.TopCenter
            );

            y += 50;
            gfx.DrawString($"Ticket #: {ticketNumber}", bodyFont, XBrushes.Black, 40, y);
            y += 25;
            gfx.DrawString($"Username: {username}", bodyFont, XBrushes.Black, 40, y);
            y += 20;
            gfx.DrawString($"Age: {age}", bodyFont, XBrushes.Black, 40, y);
            y += 20;
            gfx.DrawString($"Email: {email}", bodyFont, XBrushes.Black, 40, y);
            y += 20;
            gfx.DrawString($"Event: {eventName}", bodyFont, XBrushes.Black, 40, y);
            y += 20;
            gfx.DrawString($"Ticket Type: {ticketType}", bodyFont, XBrushes.Black, 40, y);

            document.Save(fileName);
        }

        // Intentionally empty (images handled via designer/resources)
        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void pictureBox2_Click(object sender, EventArgs e) { }

        private void txtAge_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
