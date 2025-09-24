# Simple Product Management System

Aplikasi web sederhana untuk mengelola data produk menggunakan .NET Core 6.0 dengan ASP.NET Core MVC.

## Fitur

- ✅ **Tambah Produk Baru** - Form input untuk menambahkan produk dengan validasi
- ✅ **Daftar Produk** - Menampilkan semua produk dalam tabel yang rapi
- ✅ **Edit Produk** - Mengubah data produk yang sudah ada
- ✅ **Hapus Produk** - Menghapus produk dengan konfirmasi
- ✅ **Validasi Form** - Validasi client-side dan server-side
- ✅ **UI Modern** - Interface yang responsif menggunakan Bootstrap 5

## Data Produk

Setiap produk memiliki field:
- **Nama Produk** (wajib)
- **Deskripsi** (wajib)
- **Harga** (wajib, minimal Rp 0.01)
- **Stok** (wajib, minimal 0)
- **Kategori** (opsional)

## Cara Menjalankan

1. **Pastikan .NET 6.0 SDK terinstall**
   ```bash
   dotnet --version
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Jalankan aplikasi**
   ```bash
   dotnet run
   ```

4. **Buka browser dan kunjungi**
   ```
   https://localhost:5001
   ```

## Struktur Project

```
SimpleProduct/
├── Controllers/
│   └── ProductController.cs      # Controller untuk CRUD produk
├── Models/
│   └── Product.cs                # Model data produk
├── Views/
│   ├── Product/
│   │   ├── Index.cshtml          # Halaman daftar produk
│   │   ├── Create.cshtml         # Form tambah produk
│   │   ├── Edit.cshtml           # Form edit produk
│   │   └── Delete.cshtml         # Konfirmasi hapus produk
│   └── Shared/
│       ├── _Layout.cshtml        # Layout utama
│       ├── _ViewStart.cshtml     # View start
│       ├── _ViewImports.cshtml   # View imports
│       └── _ValidationScriptsPartial.cshtml
├── Program.cs                    # Entry point aplikasi
├── SimpleProduct.csproj          # Project file
└── README.md                     # Dokumentasi
```

## Teknologi yang Digunakan

- **.NET 6.0** - Framework utama
- **ASP.NET Core MVC** - Web framework
- **Bootstrap 5** - CSS framework untuk UI
- **Font Awesome** - Icon library
- **jQuery** - JavaScript library
- **jQuery Validation** - Client-side validation

## Catatan

- Data disimpan dalam memori (tidak persistent)
- Setiap kali restart aplikasi, data akan hilang
- Untuk production, gunakan database seperti SQL Server, PostgreSQL, atau SQLite
