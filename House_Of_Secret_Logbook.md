# Logbook Pengembangan & Sesi Prompting: House Of Secret (Vertical Slice)

**Nama Proyek:** House Of Secret (Detective / Murder Mystery Visual Novel)  
**Engine & Versi:** Unity 2D `6000.3.10f1` (URP 2D, New Input System, TextMeshPro)  
**Periode Sesi:** 15 – 16 Desember 2026  
**Workspace:** `c:\Ginza\Github\Video-Tutorial-Series-Kel4`  
**Dokumen Terkait:**
- [House_Of_Secret_GDD.md](file:///c:/Ginza/Github/Video-Tutorial-Series-Kel4/House_Of_Secret_GDD.md)
- [House_Of_Secret_PRD.md](file:///c:/Ginza/Github/Video-Tutorial-Series-Kel4/House_Of_Secret_PRD.md)

---

## 1. Ringkasan Eksekutif

Sesi ini mencakup alur kerja penuh *AI-Assisted Game Development* mulai dari penerjemahan **Game Design Document (GDD)** menjadi **Project Requirement Document (PRD)**, penyusunan **Implementation Plan** bertahap, implementasi **VN Engine bergaya Ren'Py (`.vn`) di atas Unity 2D**, generasi seluruh naskah dialog 3 babak, pengujian mandiri per fase, *debugging* langsung di Unity Editor, hingga penggantian aset placeholder dengan aset ilustrasi karakter dan UI final.

---

## 2. Kronologi Sesi Prompting & Game Generation

| No | Waktu (WIB) | Tahap / Topik | Ringkasan Prompt Pengguna | Tindakan & Output yang Dihasilkan | Status / Hasil Verifikasi |
|---|---|---|---|---|---|
| **1** | 15 Des 2026, 23:28 | **Analisis GDD → PRD** | Mengubah `House_Of_Secret_GDD.md` menjadi PRD lengkap (tujuan, ruang lingkup, fitur, sistem, dialog, karakter) dengan sistem VN bergaya Ren'Py (`scene`, `show`/`hide` ekspresi, dialog bernama, `menu` bercabang). | Membaca seluruh GDD (311 baris) dan menyusun [House_Of_Secret_PRD.md](file:///c:/Ginza/Github/Video-Tutorial-Series-Kel4/House_Of_Secret_PRD.md) mencakup FR-01 s.d. FR-11, arsitektur state, spesifikasi perintah VN bergaya Ren'Py, karakter, dan standar teknis. | Selesai & terdokumentasi. |
| **2** | 15 Des 2026, 23:31 | **Perencanaan Implementasi (v1)** | Meminta *Implementation Plan Artifact* dari PRD dengan pengujian mandiri di tiap fase, tanpa mulai menulis kode sebelum *Proceed*. | Memeriksa struktur proyek Unity (`Video Tutorial Series Kel4/`) dan menyusun artifact `implementation_plan.md` berisi 6 fase terstruktur + checklist uji mandiri per fase. | Menunggu review pengguna. |
| **3** | 15 Des 2026, 23:38 | **Revisi Plan & Penguncian Keputusan** | Review pengguna pada plan: (1) skrip VN murni **file `.vn` saja**, (2) gunakan **aset placeholder sederhana** dahulu, (3) tambah fase khusus generasi keseluruhan dialog game sebelum mulai coding. | Memperbarui `implementation_plan.md` menjadi **7 fase** (menambahkan **Fase 6 khusus** untuk generasi & validasi otomatis 4 file `.vn` sebelum integrasi E2E di Fase 7). | Disetujui (*Approved / Proceed*). |
| **4** | 15 Des 2026, 23:40 | **Eksekusi Fase 1: Fondasi, Placeholder & State** | Persetujuan *Proceed* untuk memulai implementasi. | Membuat folder `Assets/_Project/`, 5 *Sorting Layers* di `TagManager.asset`, 14 gambar placeholder PNG, Assembly Definitions (`Runtime`, `Editor`, `EditModeTests`), `GameStateLogic.cs`, `GameStateManager.cs`, `GameInputHandler.cs`, `ClueDataSO.cs`, dan `GameStateTests.cs`. | **Lulus:** 5/5 unit test (`Composure`, *Charm* `-5`, anti-duplikasi clue, *Checkpoint Slip*, evaluator Ending). |
| **5** | 15 Des 2026, 23:42 | **Eksekusi Fase 2: Ren'Py-Style `.vn` Engine** | Lanjutan eksekusi plan Fase 2. | Membuat `VNFileImporter.cs` (`ScriptedImporter` untuk `.vn`), `VNCharacterDatabaseSO.cs`, `VNBackgroundDatabaseSO.cs`, `VNCommand.cs`, `RenpyScriptParser.cs`, `CharacterExpressionController.cs`, `VNStageController.cs`, `DialogueManager.cs`, `ChoiceHandler.cs`, `BacklogManager.cs`, `VNScriptRunner.cs`, `test_sandbox.vn`, dan `RenpyParserTests.cs`. | **Lulus:** Parser & validator terhadap `test_sandbox.vn` + negative test jump error lolos 100%. |
| **6** | 15 Des 2026, 23:45 | **Eksekusi Fase 3–5: Select Screen, Investigasi, Mirror Mode, HUD, Deduction & Audio** | Lanjutan eksekusi plan Fase 3, 4, dan 5. | Membuat `CharacterSelectUI.cs`, `SceneTransitioner.cs`, `MirrorModeController.cs`, `InvestigationHotspot.cs`, `InvestigationManager.cs`, `CaseBoardUI.cs`, `HUDController.cs`, `DeductionPanelUI.cs`, `CameraShakeEffect.cs`, dan `AudioManager.cs`. | **Lulus:** Kompilasi Runtime assembly 0 error. |
| **7** | 15 Des 2026, 23:48 | **Eksekusi Fase 6: Generasi Keseluruhan Dialog `.vn`** | Lanjutan eksekusi plan Fase 6 (naskah penuh 3 babak). | Menulis 4 file naskah lengkap: `01_prologue.vn`, `02_investigation.vn`, `03_interrogation_voss.vn` (6 giliran + *Checkpoint Slip*), `04_endings.vn` (True & Bad Ending), serta tool editor `VNScriptValidator.cs`. | **Lulus:** 0 syntax/ref error (`14 label`, `6 menu`, `6 empati`, `2 kontradiksi`, `4 slip check`). |
| **8** | 15 Des 2026, 23:50 | **Eksekusi Fase 7: Integrasi Scene & Simulasi E2E** | Lanjutan eksekusi plan Fase 7. | Membuat `BallroomSceneOrchestrator.cs` dan one-click builder `HouseOfSecretProjectBuilder.cs` (membuat database, 3 `ClueDataSO`, `CharacterSelect.unity`, `Ballroom_Main.unity`, `VN_SandboxTest.unity`, dan Build Settings). | **Lulus:** Simulasi E2E 4/4 skenario (True Ending Johan, Bad Ending Composure Tinggi, Bad Ending Bukti Salah, Rute Nora + *Deduction*) & kompilasi 0 error. |
| **9** | 15 Des 2026, 23:53 | **Debugging #1: Compile Error `CS0234`** | Melaporkan error `UnityEngine.InputSystem` tidak ditemukan di `HouseOfSecretProjectBuilder.cs`. | Menambahkan `"Unity.InputSystem"` ke `references` di `HouseOfSecret.Editor.asmdef`. | Teratasi; kompilasi Editor bersih. |
| **10** | 15 Des 2026, 23:56 | **Debugging #2: Input Dialog Tidak Merespons** | Melaporkan klik kiri, `Space`, dan `Enter` tidak melanjutkan dialog. | Menambahkan `[DefaultExecutionOrder(-100)]` & `EnsureInstance()` pada `GameInputHandler`, memperbaiki subscription di semua listener, menambahkan re-bind runtime & deteksi klik kiri di `DialogueManager`, serta binding runtime tombol utilitas di `BallroomSceneOrchestrator`. | Teratasi; dialog & tombol utilitas merespons di Play Mode. |
| **11** | 15 Des 2026, 23:59 | **Debugging #3: `MissingComponentException` (`CanvasGroup`)** | Melaporkan error `MissingComponentException` pada `Char_voss` saat `show voss` dijalankan. | Mengganti operator `??` pada `GetComponent<T>()` (yang melewati pengecekan *fake null* Unity) dengan pengecekan `== null` eksplisit di `CharacterExpressionController.cs` dan `CharacterSelectUI.cs`. | Teratasi; sprite karakter tampil & cross-fade normal. |
| **12** | 16 Des 2026, 07:26 | **Integrasi Aset Final Karakter & UI** | Meminta penggantian aset placeholder dengan aset baru di `Art/Characters` dan `Art/UI`. | Mengganti 8 sprite karakter & 3 ikon clue *in-place* (menjaga `.meta` GUID), memotong 2 sprite sheet UI menjadi 5 aset terpisah (`UI_DialogueBox`, `UI_ChoiceButton`, `UI_Icon_Mirror`, `UI_Icon_CaseBoard`, `UI_Icon_Backlog`), serta memperbarui warna teks kontras gelap & wiring di `HouseOfSecretProjectBuilder.cs`, `ChoiceHandler.cs`, dan `MirrorModeController.cs`. | **Lulus:** Kompilasi C# 0 error; aset siap diterapkan via menu Setup. |
| **13** | 16 Des 2026, 07:32 | **Penyusunan Logbook** | Meminta pembuatan logbook untuk keseluruhan sesi prompting dan game generation. | Menyusun dokumen ini (`House_Of_Secret_Logbook.md`). | Selesai. |

---

## 3. Log Masalah & Penyelesaian (Bug / Issue Resolution Log)

| ID | Gejala / Error | Akar Masalah | Solusi yang Diterapkan | File Terkait |
|---|---|---|---|---|
| **BUG-01** | `error CS0234: The type or namespace name 'InputSystem' does not exist in the namespace 'UnityEngine'` | `HouseOfSecret.Editor.asmdef` belum mereferensikan assembly `Unity.InputSystem` yang dipakai `InputSystemUIInputModule`. | Menambahkan `"Unity.InputSystem"` pada daftar `references`. | [HouseOfSecret.Editor.asmdef](file:///c:/Ginza/Github/Video-Tutorial-Series-Kel4/Video%20Tutorial%20Series%20Kel4/Assets/_Project/Scripts/Editor/HouseOfSecret.Editor.asmdef) |
| **BUG-02** | `Left Click`, `Space`, dan `Enter` tidak melanjutkan dialog saat Play Mode. | (1) `OnEnable()` pada komponen UI berjalan sebelum `GameInputHandler.Awake()` sehingga `Instance` masih `null`. (2) Listener `onClick` yang ditambahkan di Edit Mode tidak ikut terserialisasi ke scene. | Menambahkan `[DefaultExecutionOrder(-100)]` + `EnsureInstance()`, re-bind `onClick` di `Start()`, dan membaca `Mouse.current.leftButton.wasPressedThisFrame` di `DialogueManager`. | [GameInputHandler.cs](file:///c:/Ginza/Github/Video-Tutorial-Series-Kel4/Video%20Tutorial%20Series%20Kel4/Assets/_Project/Scripts/Core/GameInputHandler.cs), [DialogueManager.cs](file:///c:/Ginza/Github/Video-Tutorial-Series-Kel4/Video%20Tutorial%20Series%20Kel4/Assets/_Project/Scripts/VN/DialogueManager.cs), [BallroomSceneOrchestrator.cs](file:///c:/Ginza/Github/Video-Tutorial-Series-Kel4/Video%20Tutorial%20Series%20Kel4/Assets/_Project/Scripts/Core/BallroomSceneOrchestrator.cs) |
| **BUG-03** | `MissingComponentException: There is no 'CanvasGroup' attached to "Char_voss"` | Operator C# `??` (`GetComponent<CanvasGroup>() ?? AddComponent<CanvasGroup>()`) tidak memanggil operator `== null` milik `UnityEngine.Object` sehingga objek *fake null* dianggap tidak null. | Mengganti seluruh `??` pada komponen Unity dengan pengecekan `if (comp == null)` eksplisit. | [CharacterExpressionController.cs](file:///c:/Ginza/Github/Video-Tutorial-Series-Kel4/Video%20Tutorial%20Series%20Kel4/Assets/_Project/Scripts/Presentation/CharacterExpressionController.cs), [CharacterSelectUI.cs](file:///c:/Ginza/Github/Video-Tutorial-Series-Kel4/Video%20Tutorial%20Series%20Kel4/Assets/_Project/Scripts/UI/CharacterSelectUI.cs) |

---

## 4. Inventaris Output Proyek

### 4.1 Dokumen Desain & Perencanaan
- [House_Of_Secret_GDD.md](file:///c:/Ginza/Github/Video-Tutorial-Series-Kel4/House_Of_Secret_GDD.md) — Game Design Document sumber.
- [House_Of_Secret_PRD.md](file:///c:/Ginza/Github/Video-Tutorial-Series-Kel4/House_Of_Secret_PRD.md) — Project Requirement Document (termasuk spesifikasi VN bergaya Ren'Py).
- [House_Of_Secret_Logbook.md](file:///c:/Ginza/Github/Video-Tutorial-Series-Kel4/House_Of_Secret_Logbook.md) — Logbook sesi prompting & pengembangan.

### 4.2 Naskah Dialog VN (`.vn` Bergaya Ren'Py)
Lokasi: `Video Tutorial Series Kel4/Assets/_Project/Data/VNScripts/`
- [01_prologue.vn](file:///c:/Ginza/Github/Video-Tutorial-Series-Kel4/Video%20Tutorial%20Series%20Kel4/Assets/_Project/Data/VNScripts/01_prologue.vn) — Babak 1: Prolog Silver Gala (cabang rute Johan & Nora).
- [02_investigation.vn](file:///c:/Ginza/Github/Video-Tutorial-Series-Kel4/Video%20Tutorial%20Series%20Kel4/Assets/_Project/Data/VNScripts/02_investigation.vn) — Babak 2A: Investigasi TKP & Mirror Mode.
- [03_interrogation_voss.vn](file:///c:/Ginza/Github/Video-Tutorial-Series-Kel4/Video%20Tutorial%20Series%20Kel4/Assets/_Project/Data/VNScripts/03_interrogation_voss.vn) — Babak 2B: 6 Giliran Interogasi Madame Elise Voss + *Checkpoint Slip*.
- [04_endings.vn](file:///c:/Ginza/Github/Video-Tutorial-Series-Kel4/Video%20Tutorial%20Series%20Kel4/Assets/_Project/Data/VNScripts/04_endings.vn) — Babak 3: True Ending (*Mirror Truth*) & Bad Ending (*Silence in the Glass*).
- [test_sandbox.vn](file:///c:/Ginza/Github/Video-Tutorial-Series-Kel4/Video%20Tutorial%20Series%20Kel4/Assets/_Project/Data/VNScripts/test_sandbox.vn) — Skrip uji sandbox untuk Fase 2.

### 4.3 Modul Kode C# (`Assets/_Project/Scripts/`)
- **Core (6 file):** `HouseOfSecretEnums.cs`, `GameStateLogic.cs`, `GameStateManager.cs`, `GameInputHandler.cs`, `SceneTransitioner.cs`, `BallroomSceneOrchestrator.cs`, `InvestigationHotspot.cs`, `InvestigationManager.cs`.
- **VN Engine (6 file):** `VNCommand.cs`, `RenpyScriptParser.cs`, `VNScriptRunner.cs`, `VNStageController.cs`, `DialogueManager.cs`, `ChoiceHandler.cs`, `BacklogManager.cs`.
- **Data (3 file):** `ClueDataSO.cs`, `VNCharacterDatabaseSO.cs`, `VNBackgroundDatabaseSO.cs`.
- **Presentation (4 file):** `CharacterExpressionController.cs`, `MirrorModeController.cs`, `CameraShakeEffect.cs`, `AudioManager.cs`.
- **UI (4 file):** `CharacterSelectUI.cs`, `CaseBoardUI.cs`, `HUDController.cs`, `DeductionPanelUI.cs`.
- **Editor & Tests (5 file):** `VNFileImporter.cs`, `VNScriptValidator.cs`, `HouseOfSecretProjectBuilder.cs`, `GameStateTests.cs`, `RenpyParserTests.cs`.

### 4.4 Aset Visual (`Assets/_Project/Art/`)
- **Characters (Final Terpasang):** `Johan_Neutral.png`, `Johan_Dying.png`, `Nora_Neutral.png`, `Nora_Dying.png`, `Voss_Neutral.png`, `Voss_Suspicious.png`, `Voss_Shocked.png`, `Voss_Smirk.png`.
- **UI & Clues (Final Terpasang):** `Clue_MirrorAngle.png`, `Clue_LedgerPage.png`, `Clue_BalconyKey.png`, `UI_DialogueBox.png`, `UI_ChoiceButton.png`, `UI_Icon_Mirror.png`, `UI_Icon_CaseBoard.png`, `UI_Icon_Backlog.png`.
- **Backgrounds (Placeholder Aktif):** `BG_Ballroom_Real.png`, `BG_Ballroom_Mirror.png`, `BG_Black.png`.

---

## 5. Status Akhir & Rekomendasi Langkah Berikutnya

- **Status Saat Ini:** Vertical Slice *House Of Secret* telah dapat dimainkan penuh dari `CharacterSelect.unity` hingga `Ballroom_Main.unity` dengan seluruh sistem inti, naskah `.vn`, sprite karakter final, dan aset UI final terintegrasi.
- **Langkah Berikutnya (Opsional untuk Poles Final):**
  1. Mengganti 2 gambar background placeholder (`BG_Ballroom_Real.png` dan `BG_Ballroom_Mirror.png`) di `Assets/_Project/Art/Backgrounds/` dengan ilustrasi Ballroom Cermin final.
  2. Memasukkan klip audio BGM (`.ogg`) dan SFX (`.wav`) ke `Assets/_Project/Audio/` lalu mendaftarkannya pada komponen `AudioManager` di `Ballroom_Main.unity`.
  3. Menyesuaikan posisi teks/padding kecil di *Scene View* Unity jika diperlukan agar proporsi bingkai `UI_DialogueBox.png` dan posisi karakter terlihat optimal di resolusi 1920 × 1080.
