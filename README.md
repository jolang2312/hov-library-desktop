# HovLibrary Desktop

Aplikasi desktop sistem manajemen perpustakaan HovLibrary berbasis C# WinForms & EF6 untuk katalog buku, data anggota, lokasi rak, dan transaksi peminjaman.

## Fitur Utama
- **Master Buku & Lokasi:** Pengelolaan detail buku, penerbit, bahasa, dan lokasi rak.
- **Manajemen Anggota & Pegawai:** Pendaftaran dan pembaruan data member serta pegawai.
- **Sirkulasi Peminjaman:** Form peminjaman baru dan pelacakan status peminjaman buku.

## Tech Stack
- **Bahasa & Framework:** C#, .NET Framework WinForms
- **Database / Backend:** SQL Server, Entity Framework 6 & Typed DataSet
- **Autentikasi & Tools:** Visual Studio, HovLibraryDataSet

## Struktur Projek
```text
HovLibrary/
├── FormLogin.cs / HovLibrary.cs# Autentikasi & menu utama
├── FormMasterBook.cs / BookLiist.cs
├── FormMember.cs               # Pengelolaan data anggota
├── FormBorrowing.cs / NewBorrowing.cs
├── Model1.edmx                 # Entitas EF6 perpustakaan
└── HovLibrary.csproj
```

## Cara Menjalankan / Build
1. Buka file `.sln` / `.slnx` atau `.csproj` menggunakan **Visual Studio** (dengan workload *.NET Desktop Development*).
2. Jika projek terhubung ke SQL Server, siapkan database lokal dan sesuaikan connection string di `App.config` atau kelas koneksi.
3. Jalankan **Restore NuGet Packages** jika diperlukan, lalu tekan **F5** atau klik **Start** untuk mem-build dan menjalankan aplikasi.
