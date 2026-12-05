# QA navigasi empat lantai

Jalankan PattigatorTests untuk lima skenario lintas lantai pada mode lift dan tangga, satu rute dalam lantai, jangkauan tujuan, dan perubahan posisi. Periksa di HP bahwa denah tiap lantai menunjukkan segmen yang benar. Pada empat lokasi pemasangan, uji identitas marker, arah panah setelah kalibrasi, kehilangan tracking, dan kedatangan. Catat perangkat dan hasil survei setiap konektor sebelum penggunaan lapangan.

## Arsip prototipe empat marker

Gunakan scene Pattigator dan data simulasi. Catat versi APK, model HP, versi Android, kondisi cahaya, hasil aktual dan bukti setiap uji. Kolom kosong berarti pengujian perangkat masih terbuka.

| ID laporan | Uji pada perangkat | Hasil yang diharapkan | Hasil aktual / bukti |
|---|---|---|---|
| T-01 | Setujui izin kamera | Kamera aktif dan siap membaca poster | |
| T-02 | Pindai Tangga utara | Nama titik sesuai poster | |
| T-03 | Tunjukkan gambar lain | Posisi baru tidak ditetapkan dan petunjuk pindai tersedia | |
| T-04 | Cari dan pilih Ruang 3.2 | Jalur melalui Simpang koridor, panah dan jarak muncul | |
| T-05 | Ganti tujuan ke Ruang 3.1 | Rute dan arah dihitung dari posisi terakhir | |
| T-06 | Tolak izin kamera | Muncul penjelasan, percobaan ulang, dan akses ke pengaturan Android | |
| T-07 | Ketuk label atau tombol informasi | Nama ruang, lantai, arah dan jarak tiap langkah tampil | |
| T-08 | Ikuti panah dan pindai simpang | Titik berikutnya dan jarak tersisa diperbarui | |
| T-09 | Pindai titik lain di sepanjang rute | Arah dihitung dari titik yang baru dikenali | |
| T-10 | Pindai tanpa memilih tujuan | Aplikasi meminta pilihan ruang | |
| T-11 | Pindai marker ruang tujuan | Tanda tiba muncul dan pengguna bisa mengganti tujuan | |
| T-12 | Buka Bantuan saat kehilangan arah | Petunjuk mengarahkan pengguna ke poster terdekat | |
| T-13 | Tutup atau keluarkan poster dari bingkai | Objek AR tersembunyi dan muncul pesan pindai kembali | |
| T-14 | Dari Tangga utara pilih Ruang 3.2 | Dijkstra memilih 25 m melalui simpang dibanding jalur langsung 36 m | |

Uji marker pada beberapa jarak, sudut, tingkat cahaya, dan kondisi terhalang. Catat keberhasilan deteksi, waktu sampai dikenali dan kestabilan arah. Ulangi setelah aplikasi kembali dari latar belakang. Uji izin lokasi perkiraan secara terpisah dari izin kamera.

Untuk uji kebergunaan menurut laporan, gunakan data dan poster yang sudah disurvei di gedung. Tetapkan ambang SUS sebelum pengujian. Catat jumlah peserta yang berhasil tiba, waktu tempuh, kesulitan yang diamati, dan skor SUS. Hasil latihan manual hanya menguji alur antarmuka.

## Verifikasi pengembangan

Enam tes Pattigator mencakup keberadaan gambar, masukan marker, rute berbobot, hilang dan pindai ulang, perubahan tujuan, kedatangan, dan graf terputus. Pada pemeriksaan lokal, enam tes navigasi dan sembilan tes logika lama lulus melalui Mono/NUnit. Build Unity berhenti pada validasi lisensi Editor (kode 198), sebelum proses pembuatan APK.

## Arsip QA eksperimen deteksi bidang
## A. Logic offline

- [ ] Semua test `LogicTests` lulus di Test Runner mode EditMode.
- [ ] Pinch tidak menghasilkan `NaN` atau lonjakan saat dua jari berdekatan.
- [ ] Skala dibatasi minimum `0.3x` dan maksimum `3x`.
- [ ] Twist hanya diterapkan pada sumbu Y oleh controller B.
- [ ] State UI berubah sesuai transisi pada kontrak integrasi.
- [ ] Reset memanggil listener penghapusan objek.

## B. Uji APK bersama anggota A/B

| ID | Skenario | Hasil yang diharapkan | Status | Bukti |
|---|---|---|---|---|
| T-01 | Buka aplikasi dan beri izin kamera | Kamera AR tampil tanpa crash | ☐ | |
| T-02 | Scan lantai dengan gerakan perlahan | Plane/grid muncul maksimal sekitar 10 detik | ☐ | |
| T-03 | Scan permukaan meja | Plane meja terdeteksi | ☐ | |
| T-04 | Tap di tengah plane | Objek muncul tepat pada titik tap | ☐ | |
| T-05 | Lihat dari sudut rendah | Objek tidak melayang atau menembus plane | ☐ | |
| T-06 | Berjalan mengelilingi objek 30 detik | Posisi relatif stabil, drift minimal | ☐ | |
| T-07 | Tap area tanpa plane | Tidak ada objek baru dan tidak crash | ☐ | |
| T-08 | Tutup kamera sementara lalu buka kembali | Tracking pulih tanpa loncatan besar | ☐ | |
| T-09 | Drag objek | Objek mengikuti plane dengan halus | ☐ | |
| T-10 | Rotate dan scale | Arah rotasi benar, skala tetap dalam batas | ☐ | |
| T-11 | Tekan Reset | Objek terhapus dan dapat ditempatkan ulang | ☐ | |
| T-12 | Gunakan selama lima menit | Tidak crash, performa tetap memadai | ☐ | |

Catat perangkat, versi APK, kondisi cahaya, jenis permukaan, dan tanggal
pengujian bersama setiap hasil.

## C. Bukti deliverable

- [ ] Screenshot plane detection dengan grid terlihat jelas.
- [ ] Screenshot object placement dari sudut rendah.
- [ ] Video demo berdurasi 1--2 menit.
- [ ] README menjelaskan cara membuka project dan pembagian tugas.
- [ ] Sumber dan lisensi setiap asset pihak ketiga tercatat.
- [ ] APK final dapat dipasang pada perangkat uji.
- [ ] Project bersih dari `Library/`, `Temp/`, `Logs/`, `Builds/`, dan
      `UserSettings/`.

## D. Tabel asset

| Asset | Sumber/URL | Lisensi | Bukti/ catatan |
|---|---|---|---|
| | | | |
