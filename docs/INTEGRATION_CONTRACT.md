# Kontrak Integrasi Logic dan AR

Dokumen ini adalah kontrak minimal antara anggota C (logic/UI) dan anggota B
(placement/gesture). Tujuannya mempercepat integrasi dan menghindari konflik
scene.

## Aturan folder

Anggota C memiliki `Assets/Scripts/Logic/` dan `Assets/Tests/Editor/`.
Anggota B tidak perlu mengubah file logic; cukup memanggil API di bawah.
Scene dan prefab hanya diedit satu orang dalam satu waktu.

## API `GestureMath`

```csharp
float factor = GestureMath.PinchFactor(previousA, previousB, currentA, currentB);
float degrees = GestureMath.TwistAngle(previousA, previousB, currentA, currentB);
float scale = GestureMath.ClampScale(candidate, minimum, maximum);
```

- `PinchFactor` menghasilkan `> 1` saat jari menjauh dan `< 1` saat mendekat.
- Bila jarak jari sebelumnya kurang dari satu pixel Unity, faktor yang dihasilkan
  adalah `1` agar tidak terjadi pembagian dengan nol atau lonjakan skala.
- `TwistAngle` menghasilkan derajat bertanda dari vektor jari sebelumnya ke
  vektor saat ini. B dapat membalik tanda ketika menerapkan rotasi jika arah
  UX ternyata terbalik.
- `ClampScale` melempar `ArgumentException` jika minimum lebih besar dari
  maksimum. Nilai yang digunakan disarankan `0.3f` sampai `3f`.

## API `PlacementState`

```csharp
placementUI.SetState(PlacementState.Scanning);
placementUI.SetState(PlacementState.ReadyToPlace);
placementUI.SetState(PlacementState.Placed);
placementUI.SetState(PlacementState.Editing);
```

Transisi yang disarankan:

| Peristiwa | State |
|---|---|
| Belum ada plane aktif | `Scanning` |
| Minimal satu plane aktif | `ReadyToPlace` |
| Objek berhasil dibuat | `Placed` |
| Objek dipilih untuk gestur | `Editing` |

`PlacementLogic.HintFor(state)` dapat digunakan untuk UI selain TMP.

## API `ARUIController`

1. Tambahkan `ARUIController` ke GameObject UI.
2. Isi field `Hint Text` dengan komponen `TMP_Text`.
3. Hubungkan tombol Reset ke `ARUIController.RequestReset()`.
4. Tambahkan listener pada event `On Reset Requested` untuk menghancurkan
   objek yang sedang ditempatkan dan mengosongkan referensi `spawned`.
5. Setelah reset, controller mengatur UI ke `ReadyToPlace`. Jika scene masih
   perlu scanning ulang, B/A dapat memanggil `SetState(Scanning)`.

Controller ini sengaja tidak memiliki referensi ke `ARRaycastManager`,
`ARPlaneManager`, `Transform`, atau prefab agar dapat diintegrasikan tanpa
mengubah logic placement.

## Contoh pemakaian di controller B

```csharp
private void OnPlaneChanged(int activePlaneCount)
{
    placementUI.SetState(
        activePlaneCount > 0
            ? PlacementState.ReadyToPlace
            : PlacementState.Scanning);
}

private void OnObjectPlaced()
{
    placementUI.SetState(PlacementState.Placed);
}

private void OnObjectSelected()
{
    placementUI.SetState(PlacementState.Editing);
}
```

## Batas kontrak

- `GestureMath` tidak mengubah `Transform`.
- `ARUIController` tidak membuat atau menghapus objek.
- Anggota B tetap bertanggung jawab atas raycast, collider, prefab, input,
  dan penerapan hasil kalkulasi ke objek.
- Anggota A tetap bertanggung jawab atas konfigurasi XR, plane visual, build,
  dan validasi perangkat.
