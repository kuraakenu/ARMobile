# Pattigator

Prototipe Android untuk navigasi berbasis poster di Gedung Pattimura. Vuforia mengenali gambar lokal dan mengirim identitas serta pose poster. Aplikasi memakai data ruang dan graf berbobot di ponsel untuk menghitung rute terpendek dengan Dijkstra. Jaringan empat lantai mengikuti area abu-abu pada denah skematis. Setiap lantai memakai koordinat lokal dengan Barat di kanan dan Utara di bawah. Bobot Dijkstra memakai satuan gambar untuk memilih jalur; aplikasi tidak menampilkan estimasi meter.

## Menjalankan

1. Buka proyek dengan Unity **6000.6.4f1** dan modul Android Build Support. Pada komputer ini SDK Vuforia **11.4.4** sudah tersedia di folder Packages. Untuk checkout baru, pulihkan SDK dari installer resmi sebelum membuka Unity.
   ```powershell
   python tools/restore_vuforia.py "$env:USERPROFILE\Downloads\add-vuforia-package-11-4-4.unitypackage"
   ```
2. Buka **Assets/Scenes/Pattigator.unity**. Scene ini juga merupakan scene pertama di Build Profiles. Untuk mencoba alur tanpa pemindaian, tekan Play dan pilih **Latihan tanpa kamera**. Gunakan **Lokasi manual dari denah** untuk memilih lantai dan titik awal. **Denah dan rute** menampilkan segmen rute untuk lantai yang dipilih.
3. Untuk pemindaian, isi **App License Key** milik tim di **Window > Vuforia Configuration**. Untuk Play Mode gunakan webcam. Cetak [empat poster A4](docs/Poster-Pattigator.pdf) pada ukuran aktual. Lebar gambar harus 16 cm. Gambar target lama dapat dipakai kembali. Gunakan PDF berlabel lantai dan pasang satu poster di setiap bordes Tangga Selatan-Tengah.
4. Untuk APK, aktifkan profil Android lalu pilih **Pattigator > Build APK Android**. Hasilnya berada di `Builds/Pattigator.apk`. Target prototipe adalah **Android 10+ (API 29), ARM64**. Ketuk **Mulai navigasi** untuk meminta akses kamera dan lokasi perkiraan. Penentuan posisi tetap memakai marker. Jika akses lokasi ditolak, pemindaian masih dapat digunakan.
5. Jalankan **PattigatorTests** di **Window > General > Test Runner > EditMode**. Catat hasil kamera dan perangkat pada [checklist QA](docs/QA_CHECKLIST.md).

## Skenario presentasi

Pilih **Latihan tanpa kamera**, lalu tetapkan **Jalan Masuk** di Lantai Poniman sebagai lokasi manual. Cari **Lab. Jaringan** pada Pattimura 1. Buka denah kedua lantai untuk melihat jalur menuju Tangga Selatan-Tengah, titik keluar, dan koridor ke lab. Ganti pilihan ke lift untuk melihat rute alternatif. Tombol **Saya sudah di …** mencatat konfirmasi pengguna pada waypoint berikutnya. Pemindaian poster yang dikenali akan memperbarui posisi dan menghitung ulang rute.

## Penempatan dan kalibrasi marker

Pemetaan berikut adalah usulan pemasangan. Cocokkan lokasi pada berkas data dengan posisi fisik sebelum menggunakan pemindaian di gedung.

| Gambar target | Titik pemasangan pada denah |
|---|---|
| tangga | Tangga Selatan-Tengah, Lantai Poniman |
| simpang | Tangga Selatan-Tengah, Pattimura 1 |
| r31 | Tangga Selatan-Tengah, Pattimura 2 |
| r32 | Tangga Selatan-Tengah, Pattimura 3 |

Pasang poster tegak. Pada waypoint bermarker, isi `normalBearing` dengan azimut arah normal keluar dari muka poster, dalam derajat searah jarum jam dari utara gedung (Utara 0, Timur 90). Cocokkan arah panah dengan belokan nyata sebelum menyetel `bearingCalibrated` ke `true` untuk marker itu. Saat belum dikalibrasi, gunakan denah dan instruksi mata angin. Titik pada panah adalah simbol arah. Pergerakan antara dua scan perlu dikonfirmasi manual.

Posisi pintu diwakili akses koridor terdekat. Sebelum penggunaan lapangan, verifikasi pintu dan ketiga tangga serta kedua lift untuk setiap pasangan lantai bersebelahan. Bobot skematis tidak menjamin waktu atau jarak tempuh terpendek di gedung.

## Data dan aset

- [Data navigasi](Assets/Resources/Pattigator/gedung.json) memisahkan lantai, tujuan, waypoint, sisi koridor, dan konektor vertikal. Empat gambar referensi ada di `Assets/Resources/Pattigator/Plans/`.
- Keempat gambar target dan kedua model FBX panah serta pin dibuat untuk prototipe ini. PDF cetak memakai gambar yang sama dengan input Vuforia. Vuforia mendaftarkan gambar lokal sebagai Instant Image Targets saat kamera aktif.
- [Dokumentasi Instant Image Targets](https://developer.vuforia.com/library/vuforia-engine/images-and-objects/image-targets/instant-image-targets/) dan [dukungan platform Vuforia](https://developer.vuforia.com/library/vuforia-engine/platform-support/supported-versions/) menjelaskan integrasi dan persyaratan perangkat.
- Scene SampleScene dan kontrak placement merupakan arsip eksperimen deteksi bidang sebelumnya. Build Pattigator menggunakan scene navigasi.
