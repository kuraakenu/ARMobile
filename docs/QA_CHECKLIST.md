# Checklist QA dan Dokumentasi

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
