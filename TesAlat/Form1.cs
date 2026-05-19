using ESC_POS_USB_NET.Printer;

namespace TesAlat
{
    public partial class Form1 : Form
    {
        private List<string> keranjang = new List<string>();
        private int totalBelanja = 0;
        public Form1()
        {
            InitializeComponent();
            txtBarcode.KeyDown += TxtBarcode_KeyDown;
            btnPrint.Click += BtnPrint_Click;
        }
        private void TxtBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            // Scanner otomatis mengirim perintah 'Enter' di akhir ketikan
            if (e.KeyCode == Keys.Enter)
            {
                string kode = txtBarcode.Text;
                if (!string.IsNullOrWhiteSpace(kode))
                {
                    // Simulasi barang masuk (karena tidak pakai database)
                    string namaBarang = "Item [" + kode + "]";
                    int harga = 15000;

                    keranjang.Add($"{namaBarang} - Rp {harga}");
                    totalBelanja += harga;

                    // Perbarui tampilan UI
                    listCart.Items.Add($"{namaBarang} - Rp {harga}");
                    lblTotal.Text = $"Total: Rp {totalBelanja}";

                    // Bersihkan TextBox agar siap untuk scan barang berikutnya
                    txtBarcode.Clear();
                }

                // Mencegah bunyi "beep/ding" error dari Windows saat menekan Enter
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }
        private void BtnPrint_Click(object sender, EventArgs e)
        {
            if (keranjang.Count == 0)
            {
                MessageBox.Show("Keranjang kosong! Scan barang dulu.");
                return;
            }
            try
            {
                // PENTING: Ganti dengan nama printer yang terdaftar di Control Panel Windows
                Printer printer = new Printer("Nama_Printer_Thermal_Anda");

                // --- HEADER STRUK ---
                printer.AlignCenter();
                printer.BoldMode("TES HARDWARE KASIR");
                printer.Append("--------------------------------");

                // --- DAFTAR BARANG ---
                printer.AlignLeft();
                foreach (string item in keranjang)
                {
                    printer.Append(item);
                }
                printer.Append("--------------------------------");

                // --- TOTAL ---
                printer.AlignRight();
                printer.BoldMode($"TOTAL: Rp {totalBelanja}");

                // --- PERINTAH HARDWARE KHUSUS ---
                printer.NewLines(2);       // Memberi jarak beberapa baris kosong di bagian bawah
                printer.FullPaperCut();    // Memotong kertas secara otomatis
                printer.OpenDrawer();      // Menendang laci uang agar terbuka otomatis (jika ada)

                // --- EKSEKUSI CETAK ---
                printer.PrintDocument();

                // Reset UI setelah berhasil cetak
                keranjang.Clear();
                listCart.Items.Clear();
                totalBelanja = 0;
                lblTotal.Text = "Total: Rp 0";
                txtBarcode.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gagal mencetak! Pastikan printer bernama benar dan terhubung.\n\nError Detail: {ex.Message}",
                                "Printer Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
