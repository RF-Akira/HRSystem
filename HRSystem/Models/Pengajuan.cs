namespace HRSystem.Models
{
    public class Pengajuan
    {
        public int Id { get; set; }
        public string? NamaPegawai { get; set; } // Tambah ? agar boleh null
        public string? Tipe { get; set; }
        public string? Keterangan { get; set; }
        public string? Tanggal { get; set; }
        public string? Status { get; set; }

        // Helper untuk warna (Logika UI)
        public string StatusColor
        {
            get
            {
                if (Status == "Disetujui") return "Green";
                if (Status == "Ditolak") return "Red";
                return "Orange"; // Pending
            }
        }

        // Helper untuk visibilitas tombol
        public string ActionVisibility
        {
            get { return Status == "Pending" ? "Visible" : "Collapsed"; }
        }
    }
}