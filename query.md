# Skema dan Kueri Database Manajemen Karyawan

Dokumen ini berisi kumpulan kueri SQL untuk membuat skema database sederhana guna mengelola data karyawan, cabang, dan jabatan. Terdapat juga stored procedure untuk mengambil data karyawan yang kontraknya akan segera berakhir.

## 🏛️ Definisi Skema (DDL)

Bagian ini berisi kueri untuk membuat tabel-tabel yang dibutuhkan dalam database.

### 1. Tabel `cabang`
Menyimpan informasi mengenai cabang perusahaan.
```sql
CREATE TABLE cabang (
    id_cabang INT PRIMARY KEY IDENTITY(1,1),
    nama_cabang NVARCHAR(100),
    alamat NVARCHAR(200)
);
```

### 2. Tabel `jabatan`
Menyimpan informasi mengenai jabatan yang ada di perusahaan.
```sql
CREATE TABLE jabatan (
    id_jabatan INT PRIMARY KEY IDENTITY(1,1),
    nama_jabatan NVARCHAR(100)
);
```

### 3. Tabel `pegawai`
Tabel utama yang menyimpan data pegawai dan menghubungkan antara cabang dan jabatan.
```sql
CREATE TABLE pegawai (
    id_pegawai INT PRIMARY KEY IDENTITY(1,1),
    nama_pegawai NVARCHAR(100),
    nik NVARCHAR(50) UNIQUE,
    id_cabang INT FOREIGN KEY REFERENCES cabang(id_cabang),
    id_jabatan INT FOREIGN KEY REFERENCES jabatan(id_jabatan),
    tgl_mulai_kontrak DATE,
    tgl_habis_kontrak DATE
);
```

### 4. Tabel `berkas`
Menyimpan informasi mengenai berkas yang diunggah.
```sql
CREATE TABLE berkas (
    id_berkas INT PRIMARY KEY IDENTITY(1,1),
    nama_berkas NVARCHAR(100),
    tgl_unggah DATE
);
```

---

## ⚙️ Logika Program (Stored Procedure)

Stored procedure ini digunakan untuk mendapatkan daftar karyawan yang masa kontraknya akan habis dalam 30 hari ke depan. Hasilnya dapat difilter berdasarkan cabang dan jabatan.

### `get_pegawai_kontrak`
```sql
CREATE PROCEDURE get_pegawai_kontrak
    @cabang NVARCHAR(100) = NULL,
    @jabatan NVARCHAR(100) = NULL
AS
BEGIN
    DECLARE @SQL NVARCHAR(MAX)
    SET @SQL = '
        SELECT p.nama_pegawai, p.nik, c.nama_cabang, j.nama_jabatan, 
               p.tgl_mulai_kontrak, p.tgl_habis_kontrak
        FROM pegawai p
        JOIN cabang c ON p.id_cabang = c.id_cabang
        JOIN jabatan j ON p.id_jabatan = j.id_jabatan
        WHERE p.tgl_habis_kontrak <= DATEADD(DAY, 30, GETDATE())
    '

    IF @cabang IS NOT NULL
        SET @SQL += ' AND c.nama_cabang = ''' + @cabang + ''''
    IF @jabatan IS NOT NULL
        SET @SQL += ' AND j.nama_jabatan = ''' + @jabatan + ''''

    EXEC sp_executesql @SQL
END;
```

---

## 📊 Contoh Data (DML)

Berikut adalah contoh data awal untuk mengisi tabel yang telah dibuat.

### Data `cabang`
```sql
INSERT INTO cabang (nama_cabang, alamat)
VALUES
('Jakarta', 'Jl. Merdeka No.1'),
('Bandung', 'Jl. Asia Afrika No.2'),
('Malang', 'Jl. Topaz No.7');
```

### Data `jabatan`
```sql
INSERT INTO jabatan (nama_jabatan)
VALUES
('Staff'),
('Supervisor'),
('Manager');
```

### Data `pegawai`
```sql
INSERT INTO pegawai (nama_pegawai, nik, id_cabang, id_jabatan, tgl_mulai_kontrak, tgl_habis_kontrak)
VALUES
('Fahmi Agil', 'NIK001', 1, 1, '2024-01-01', '2025-01-01'),
('Saputra Raka', 'NIK002', 2, 2, '2024-06-01', '2025-06-01');
```
