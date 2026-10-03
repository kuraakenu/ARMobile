# AR Mobile

Aplikasi Augmented Reality berbasis Unity untuk mendeteksi bidang datar dan
menempatkan objek 3D pada bidang tersebut.

## Status pengerjaan

Project menggunakan Unity `6000.6.4f1`, AR Foundation `6.5.0`, dan Google ARCore
XR Plugin `6.5.0`. Fondasi scene dan asset template AR sudah tersedia di
`Assets/Scenes/SampleScene.unity`.

Implementasi anggota C yang sudah disiapkan:

- `Assets/Scripts/Logic/GestureMath.cs`: perhitungan pinch, twist, dan clamp skala.
- `Assets/Scripts/Logic/PlacementState.cs`: state machine ringan dan teks petunjuk.
- `Assets/Scripts/Logic/ARUIController.cs`: controller teks petunjuk dan event Reset.
- `Assets/Tests/Editor/LogicTests.cs`: test edit-mode untuk logic murni.

Implementasi AR Foundation seperti raycast plane dan pembacaan sentuhan tetap
menjadi tanggung jawab anggota B. Kontrak integrasinya ada di
`docs/INTEGRATION_CONTRACT.md`.

## Cara membuka project

1. Buka project melalui Unity Hub.
2. Gunakan editor version yang tercatat di `ProjectSettings/ProjectVersion.txt`.
3. Buka scene `Assets/Scenes/SampleScene.unity`.
4. Jangan mengubah scene dan prefab secara bersamaan dengan anggota lain.

## Pembagian tanggung jawab

- Anggota A: konfigurasi AR, plane detection, integrasi scene, build APK.
- Anggota B: Tap to Place, prefab placement, dan controller gesture.
- Anggota C: logic murni, UI state/reset, QA, dokumentasi, dan deliverable.

## Menjalankan test logic

Di Unity, buka **Window > General > Test Runner**, pilih **EditMode**, lalu
jalankan `LogicTests`. Test ini tidak memerlukan kamera, ARCore, atau APK.

## Asset dan lisensi

Sebelum pengumpulan, isi tabel sumber dan lisensi asset di
`docs/QA_CHECKLIST.md`. Jangan memasukkan asset pihak ketiga tanpa sumber dan
lisensi yang dapat diverifikasi.
