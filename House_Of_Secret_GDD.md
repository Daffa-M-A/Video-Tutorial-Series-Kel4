# Game Design Document (GDD) & Production Bible: House Of Secret

**Versi Dokumen:** 1.0 (Vertical Slice / Prototype)
**Target Durasi Bermain:** 5 – 7 Menit (Vertical Slice), Full Game: 3 – 4 Jam
**Engine & Target Platform:** Unity 2D (6000.x / LTS) — PC (Windows/macOS)
**Resolusi Standar:** 1920 × 1080 px (16:9)
**Estimasi Waktu Produksi:** 2 Minggu (Solo / Tim Kecil dengan AI-Assisted Pipeline)

---

## 1. High Concept & Ideation

### 1.1 Identitas Game
- **Judul Game:** House Of Secret
- **Sub-Genre:** Detective / Murder Mystery Visual Novel
- **Inspirasi & Atmosfer:** Terinspirasi dari estetika Silver Palace — hotel-istana tua nan megah di pulau berkabut, dengan Ballroom Cermin, rahasia bangsawan selama satu abad, dan intrik keluarga.

### 1.2 Premis Cerita
Silver Palace adalah hotel-istana tua di pulau yang diselimuti kabut, terkenal dengan Ballroom Cermin dan seabad rahasia kaum bangsawan. Johan dan Nora Vale, dua bersaudara pewaris terakhir keluarga Vale, kembali untuk Silver Gala tahunan. Beberapa menit setelah toast pembuka, sebuah tembakan menggema di Ballroom Cermin dan salah satu saudara roboh di pelukan saudaranya. Lampu padam, badai memutus jalur feri, dan sang pembunuh masih berada di dalam Palace.

Pemain memulai game dengan **memilih karakter**: **Johan** (adik laki-laki) atau **Nora** (kakak perempuan). Saudara yang tidak dipilih akan **tewas tertembak tepat di depan pemain** pada adegan pembuka. Tugas pemain: menemukan pembunuhnya sebelum badai reda saat fajar.

### 1.3 Pilihan Karakter

| | **Johan Vale (adik)** | **Nora Vale (kakak)** |
|---|---|---|
| **Peran** | Pemain memainkan Johan, Nora tewas | Pemain memainkan Nora, Johan tewas |
| **Kepribadian** | Impulsif, karismatik, emosional | Tenang, analitis, tertutup |
| **Kemampuan Khusus** | *Charm*: membuat NPC lebih terbuka saat dialog | *Deduction*: mendeteksi kontradiksi dalam kesaksian |
| **Kelemahan** | Mudah terprovokasi, bisa keceplosan | Lambat percaya, sebagian NPC menutup diri |
| **Nada Cerita** | Duka mentah, haus balas dendam | Kontrol dingin yang retak oleh rasa bersalah |

**Twist pada pilihan:** saudara yang meninggal tidak pernah sama di kedua rute. Johan di rute Nora adalah adik ceroboh dengan rahasia tersembunyi. Nora di rute Johan adalah pilar keluarga yang diam-diam merencanakan sesuatu. Setiap rute membuka sisi berbeda dari korban, sehingga pembunuhan yang sama menceritakan dua kisah berbeda.

### 1.4 Core Gameplay Loop & Mekanik Utama
**Core Loop:** Investigate Scene & Mirror Check → Collect Clues → Interrogate (Choose Dialogue Tactic) → Break Composure → Confront with Evidence → Verdict.

**Mekanik Utama:**
1. **Composure & Turn Limit System** (interogasi): tersangka memiliki *Composure Gauge* (0–100). Pemain memiliki batas **6 Giliran Percakapan** sebelum tersangka bisa meninggalkan ruangan. Setiap pilihan dialog adalah taktik ([Logika], [Empati], [Desak]) yang menaikkan atau menurunkan Composure berdasarkan kesesuaian konteks dan bukti.
2. **Mirror Mechanic** (fitur khas): pemain dapat memeriksa pantulan cermin untuk menemukan detail yang tidak terlihat di dunia nyata (sosok di latar, pintu tersembunyi, benda yang berubah). Tembakan pada adegan pembuka ditembakkan ke **pantulan**, sehingga pertanyaan intinya: *siapa target sebenarnya?*
3. **Kemampuan Rute:** Johan memiliki *Charm* (setiap pilihan [Empati] mendapat bonus -5 Composure tambahan). Nora memiliki *Deduction* (satu kontradiksi tersangka ditandai otomatis di Backlog).
4. **Time Pressure:** badai berakhir saat fajar. Cerita berlangsung dalam satu malam yang dibagi menjadi bab per jam.

### 1.5 Cakupan: Full Game vs Vertical Slice

| | **Full Game** | **Vertical Slice (dokumen ini)** |
|---|---|---|
| Rute | Johan & Nora | Satu rute penuh (Johan), rute Nora hanya layar pemilihan + variasi dialog |
| Lokasi | 5 ruangan (Ballroom, East Wing, Greenhouse, Cellar, Servants' Quarters) | 1 ruangan (Ballroom Cermin) |
| Tersangka | 6 tersangka | 1 tersangka interogasi (Madame Elise Voss) |
| Ending | 4 ending | 2 ending (True & Bad) |

---

## 2. Player Controls & UI Interaction

### 2.1 Skema Kontrol (Unity Input System)

| Input / Tombol | Aksi dalam Game |
|---|---|
| Klik Kiri / Space / Enter | Melanjutkan baris dialog berikutnya atau mempercepat animasi ketikan (skip typewriter). |
| Klik Kiri (Scene Hotspot) | Menginspeksi objek petunjuk pada Babak 2 (Investigasi TKP). |
| Tombol M / Klik Ikon Cermin | Beralih antara **Mode Nyata** dan **Mode Pantulan** (Mirror Mode) pada scene. |
| Tombol 1, 2, 3 / Klik Kiri | Memilih opsi taktik dialog atau memilih kartu bukti di panel deduksi. |
| Scroll Wheel Up / Tombol H | Membuka/menutup panel Backlog (riwayat percakapan). |
| Tombol Tab / Ikon Tas Kerja | Membuka/menutup panel Case Board (papan koleksi petunjuk). |

### 2.2 Arsitektur UI di Unity Canvas
- **Character Select Screen:** dua panel besar berdampingan (Johan kiri, Nora kanan) berisi sprite, nama, kemampuan khusus, dan kelemahan. Hover memunculkan highlight Gaslight Amber, klik mengunci pilihan.
- **Dialogue Box Panel (Bottom):** panel semi-transparan bertema kayu gelap dan bingkai perak antik. Memuat `TextMeshProUGUI` untuk Nama Pembicara, Isi Dialog (efek typewriter 0.03s/karakter), dan ikon indikator lanjut.
- **Interrogation HUD (Top):**
  - **Composure Gauge (Kiri Atas):** komponen Unity `Slider` (0–100). Berubah gradasi warna dari biru perak (#5C6F7E) menjadi merah darah saat `composureScore <= 30`.
  - **Turn Counter (Kanan Atas):** menampilkan sisa giliran (Sisa Waktu: 6 Giliran).
  - **Mirror Toggle (Kanan Bawah, di atas Dialogue Box):** ikon cermin perak, menyala saat Mirror Mode aktif.
- **Choice Container (Center):** menggunakan `VerticalLayoutGroup` untuk memunculkan 3 tombol taktik dialog secara dinamis.
- **Case Board / Deduction UI (Modal Overlay):** panel pop-up berisi maksimal 3 Kartu Bukti (Clue Cards). Pada Babak 3, pemain mengklik 1 kartu bukti dan menekan tombol "Ajukan Tuduhan".
- **Backlog / History Panel (Modal Overlay):** `ScrollRect` vertikal untuk membaca ulang pernyataan tersangka guna mendeteksi kontradiksi.

---

## 3. Struktur Alur Cerita & Branching

### Babak 1: Prolog — Silver Gala (±1 Menit)
**Situasi:** Ballroom Cermin dipenuhi cermin perak dan lampu kristal.
1. Pemain memilih Johan atau Nora di Character Select Screen.
2. Pemain berbincang singkat dengan saudaranya: percakapan hangat namun tegang yang membangun ikatan.
3. Sang saudara hampir mengatakan hal penting: *"Ada sesuatu yang harus kukatakan padamu setelah toast..."*
4. Lampu berkedip, tembakan menggema, cermin pecah, dan sang saudara roboh di pelukan pemain.
5. **Kata-kata terakhir** (berbeda per rute) menjadi petunjuk sentral:
   - Rute Johan (Nora yang tewas): *"Jangan percaya… bayanganmu."*
   - Rute Nora (Johan yang tewas): *"Bukan aku… targetnya."*
6. Blackout, Title Card "House Of Secret".

### Babak 2: Investigasi & Interogasi (±3–4 Menit)
**Bagian A — Investigasi TKP (Ballroom).** Pemain mengklik hotspot, dan dapat beralih ke Mirror Mode:
- **Cermin Pecah (Mirror Mode):** retakan peluru tertancap di **pantulan** dan arah tembakan berasal dari balkon timur, bukan dari kerumunan tamu → membuka bukti `Clue_MirrorAngle`.
- **Saku Jas Saudara:** selembar halaman buku besar yang robek, memuat angka utang keluarga Vale dan tanda tangan Madame Voss → membuka bukti `Clue_LedgerPage`.

**Bagian B — Interogasi Madame Elise Voss.** Berlangsung selama 6 Giliran (Turns). Nilai awal `composureScore = 100`.

Dampak pilihan taktis:
- **Opsi Tepat (Menekan kontradiksi alibi):** -25 Composure, memicu ekspresi Terkejut/Curiga.
- **Opsi Netral (Menggali kronologi):** -10 Composure, menambah informasi baru ke Backlog.
- **Opsi Keliru (Menuduh tanpa dasar):** +10 Composure, memicu ekspresi Tersenyum (Smirk).
- **Bonus Rute:** Johan mendapat -5 Composure tambahan pada opsi [Empati]. Nora mendapat satu kontradiksi yang ditandai otomatis di Backlog.

**Checkpoint Mekanik:** jika `composureScore <= 50` pada giliran ke-4 atau ke-5, Voss keceplosan bahwa ia "tidak bisa melihat siapa pun dari balkon timur dengan jelas", padahal ia mengaku sepanjang malam berada di ruang kerjanya. Ini otomatis membuka bukti ke-3 (`Clue_BalconyKey`: kunci balkon timur yang hanya dimiliki Voss).

### Babak 3: Konfrontasi Akhir & Ending (±1–2 Menit)
**Situasi:** Lonceng Palace berdentang tanda fajar mendekat dan feri hampir tiba (Turn 6 selesai). Panel Deduction UI terbuka otomatis agar pemain menyajikan **1 Bukti Utama**.

**Kondisi Percabangan Ending:**

**True Ending: "Mirror Truth"**
- *Syarat:* `composureScore <= 30` DAN pemain menyajikan `Clue_BalconyKey` (atau `Clue_MirrorAngle` jika bukti ke-3 belum terbuka).
- *Hasil:* Pertahanan mental Voss runtuh. Ia mengaku menembak dari balkon timur ke arah pantulan di cermin. Target aslinya adalah **pemain**, saudara yang selamat, sebagai pewaris yang akan membongkar utang Palace. Saudara yang tewas ternyata mendorong pemain dan mengorbankan dirinya. Voss diborgol saat feri bersandar.

**Bad Ending: "Silence in the Glass"**
- *Syarat:* `composureScore > 30` ATAU pemain memilih bukti yang keliru (`Clue_LedgerPage`).
- *Hasil:* Voss memutarbalikkan tuduhan dengan nama besar Palace dan menawarkan "kesepakatan diam" demi nama keluarga. Fajar tiba, feri berlabuh, dan kebenaran terkubur di balik cermin pecah.

**Ending Tambahan (Full Game):**
- **Justice Ending:** pemain membongkar pembunuh dengan bukti kuat.
- **Revenge Ending:** pemain menghabisi atau menghukum orang yang salah karena duka.
- **Silence Ending:** pemain menerima suap demi nama keluarga.
- **True Ending:** terbuka setelah menamatkan kedua rute. Pemain mengetahui tembakan ditujukan pada saudara yang selamat, dan saudara yang tewas gugur demi menyelamatkannya.

### Daftar Tersangka (Full Game)
1. **Madame Elise Voss:** pemilik Palace yang anggun, menyembunyikan kebangkrutan. *(Tersangka utama Vertical Slice)*
2. **Dr. Anton Reyes:** dokter keluarga yang gugup, punya masa lalu dengan tanda tangan palsu.
3. **Celeste Marlowe:** kekasih/tunangan saudara yang tewas, alibi terlalu sempurna.
4. **Inspektur Harlan Cross:** detektif tamu yang membantu, tetapi terlalu ingin cepat menutup kasus.
5. **Bram:** kepala butler yang melayani keluarga Vale selama 30 tahun dan tahu di mana semua rahasia terkubur.
6. **Sosok Bertopeng Perak:** tamu tak diundang yang hanya terlihat di cermin.

### Perbedaan Rute (Full Game)
- **Rute Johan:** emosional, berfokus pada hubungan. Ia membongkar kehidupan rahasia korban dan pelaku terungkap lewat pengkhianatan pribadi.
- **Rute Nora:** logis, berfokus pada bukti. Ia membongkar konspirasi keuangan dan hukum di balik warisan Vale.
- Kedua rute berbagi pembunuhan yang sama dengan kebenaran berbeda: identitas pelaku bisa berbeda, atau motifnya berbeda tergantung saudara yang dimainkan.

---

## 4. Art Direction & Visual Style Guide

### 4.1 Gaya Estetika Utama
**Painterly Gothic Noir Mystery (Semi-Realistic Anime Illustration)**
- **Rendering:** perpaduan line art tipis yang tajam dengan pewarnaan painterly bertekstur halus. Hindari cel-shading datar atau gaya chibi.
- **Pencahayaan:** chiaroscuro dramatis. Cahaya hangat keemasan dari lilin dan lampu kristal dikontraskan dengan cahaya dingin keperakan dari kabut dan pantulan cermin.
- **Motif Visual:** pantulan, kaca pecah, cahaya lilin, kabut.
- **Tekstur Material:** cermin perak berbingkai antik, beludru merah tua, kayu gelap berpelitur, dan lantai marmer.

### 4.2 Color Palette

| Nama Warna | Kode Hex | Fungsi dalam Game |
|---|---|---|
| Abyssal Black | `#121418` | Bayangan terdalam, jas karakter, dan dasar panel Dialogue Box (opasitas 85–90%). |
| Crimson Velvet | `#5A1420` | Tirai ballroom, aksen darah/bahaya, latar tombol pilihan dialog, dan gauge Composure saat kritis. |
| Candle Amber | `#D99B52` | Cahaya lilin dan lampu kristal, bingkai (border) UI Canvas, dan indikator giliran aktif. |
| Gilded Ivory | `#EAE2D3` | Warna utama teks dialog (TextMeshPro), sorotan kulit/mata karakter, dan ikon petunjuk. |
| Silver Mirror | `#5C6F7E` | Kabut di luar jendela, pantulan cermin perak, dan warna dasar Composure Gauge saat tenang. |

### 4.3 Spesifikasi Aset 2D Minimalis

**Character Sprite** (Format `.PNG` 32-bit transparan, 1200 × 1600 px, rasio 3:4 half-body, Pivot Unity: Bottom Center (X: 0.5, Y: 0), PPU: 100):
- **Madame Elise Voss — 4 ekspresi wajib** (pose bahu & pencahayaan identik):
  - `Voss_Neutral` (anggun, tenang, dagu terangkat).
  - `Voss_Suspicious` (alis mengerut, mata menyipit).
  - `Voss_Shocked` (mata melebar, napas tertahan).
  - `Voss_Smirk` (senyum tipis penuh kendali).
- **Johan_Neutral** dan **Nora_Neutral**: untuk Character Select Screen dan dialog.
- **Johan_Dying** dan **Nora_Dying**: sprite saudara yang tertembak (adegan Prolog).

**Background Environment** (2048 × 1152 px, rasio 16:9 dengan bleed margin ±6% untuk efek camera shake):
- `BG_Ballroom_Real` dan `BG_Ballroom_Mirror` (versi Mirror Mode dengan detail tersembunyi: sosok di balkon, pintu rahasia).
- **Komposisi UI-Safe:** 30% area bawah layar (~320 px terbawah) bersih dari detail mencolok agar Dialogue Box terbaca. Hotspot diletakkan pada zona tengah-bawah (30%–45% tinggi layar).

**Prop & Clue Cards** (3 ikon, 512 × 512 px `.PNG`): Retakan Peluru di Cermin, Halaman Buku Besar Robek, Kunci Balkon Timur.

### 4.4 Base Style Prompt (Untuk AI Image Generator)
Sematkan blok prompt berikut di akhir setiap deskripsi subjek saat men-generate aset visual:

```
semi-realistic anime visual novel illustration, gothic noir mystery aesthetic, painterly digital brushwork with crisp fine linework, dramatic chiaroscuro lighting, warm amber candlelight rim light contrasted with cool silver-blue mirror reflections and foggy shadows, rich textures of silver mirrors, shattered glass, dark velvet, and polished marble, muted dark moody color palette with deep crimson accents, high detail, masterpiece quality, consistent art style --no 3d render, photorealistic, modern clothing, bright neon colors, flat cel-shading, chibi, watermark, text
```

- **Prefix Character Sprite:** `solo character portrait, waist-up bust shot, isolated on solid plain white background, centered composition, symmetrical posture, [deskripsi karakter & ekspresi],` + [Base Style Prompt]
- **Prefix Background:** `empty interior background art, no humans, wide angle perspective, uncluttered lower third composition for UI space, [deskripsi Ballroom Cermin Silver Palace: cermin perak raksasa, lampu kristal, balkon timur],` + [Base Style Prompt]

---

## 5. Spesifikasi Teknis Scene Unity 2D

### 5.1 Pengaturan Canvas & Sorting Layers
- **Reference Resolution:** 1920 × 1080
- **Canvas Render Mode:** Screen Space - Camera (terhubung ke Main Camera agar camera shake saat tembakan/kaca pecah selaras dengan elemen UI).
- **Canvas Scaler:** Scale With Screen Size | Screen Match Mode: Match Width or Height | Match: 0.5.
- **Sorting Layers Hierarchy:**
  1. `ParallaxBG` (kabut bergerak di balik jendela ballroom).
  2. `InteriorBG` (latar Ballroom Cermin, versi Nyata atau Pantulan).
  3. `Character` (sprite Voss dan saudara).
  4. `ForegroundVFX` (partikel debu cahaya lilin, serpihan kaca).
  5. `UI` (seluruh elemen Canvas).

### 5.2 Struktur Folder Proyek Unity
```
Assets/
└── _Project/
    ├── Art/
    │   ├── Backgrounds/        # BG_Ballroom_Real.png, BG_Ballroom_Mirror.png, Parallax_Fog.png
    │   ├── Characters/         # Voss_Neutral.png, Voss_Suspicious.png, Johan_Neutral.png, Nora_Neutral.png, dll.
    │   └── UI/                 # Frame_SilverAntique.png, CharacterSelect/, ClueCards/
    ├── Audio/
    │   ├── BGM/                # BGM_InterrogationLoop.ogg, BGM_Prologue_PianoBox.ogg
    │   └── SFX/                # SFX_Gunshot.wav, SFX_GlassShatter.wav, SFX_ClueUnlock.wav, SFX_Typewriter.wav
    ├── Data/
    │   ├── Clues/              # Clue_MirrorAngle.asset, Clue_LedgerPage.asset, Clue_BalconyKey.asset
    │   └── DialogueNodes/      # Prologue_*.asset, Turn1_Intro.asset ... Turn6_Confrontation.asset
    ├── Prefabs/                # ChoiceButton_Prefab.prefab, ClueCard_Prefab.prefab, MirrorHotspot_Prefab.prefab
    ├── Scenes/                 # MainMenu.unity, CharacterSelect.unity, Ballroom_Main.unity
    └── Scripts/
        ├── Core/               # GameStateManager.cs, SceneTransitioner.cs
        ├── Data/               # DialogueNodeSO.cs, ClueDataSO.cs
        ├── Dialogue/           # DialogueManager.cs, ChoiceHandler.cs, BacklogManager.cs
        ├── Presentation/       # CharacterExpressionController.cs, CameraShakeEffect.cs, AudioManager.cs, MirrorModeController.cs
        └── UI/                 # HUDController.cs, DeductionPanelUI.cs, CharacterSelectUI.cs
```

### 5.3 Struktur Data Dialog (DialogueNodeSO.cs)
```csharp
using System.Collections.Generic;
using UnityEngine;

public enum PlayerRoute { None, Johan, Nora }

[CreateAssetMenu(fileName = "NewDialogueNode", menuName = "HouseOfSecret/DialogueNode")]
public class DialogueNodeSO : ScriptableObject
{
    public string nodeID;
    public string speakerName;
    public Sprite characterExpression;
    [TextArea(3, 6)]
    public string dialogueText;

    [Header("Route Variant (opsional)")]
    public PlayerRoute routeOnly = PlayerRoute.None; // None = tampil di kedua rute
    [TextArea(3, 6)]
    public string noraVariantText;                   // Teks alternatif jika rute Nora

    public bool isEndOfTurn;
    public DialogueNodeSO defaultNextNode;
    public List<DialogueChoice> choices;
}

[System.Serializable]
public class DialogueChoice
{
    public string choiceLabel;     // Contoh: "[Logika] Tanyakan soal kunci balkon timur"
    public int composureDelta;     // Contoh: -25, -10, atau +10
    public bool isEmpathy;         // Jika true dan rute Johan: bonus -5 (Charm)
    public string requiredClueID;  // Kosongkan jika tidak memerlukan bukti prasyarat
    public string unlockClueID;    // Diisi jika opsi ini membuka bukti baru
    public DialogueNodeSO nextNode;
}
```

### 5.4 Variabel State & Daftar Skrip Inti

**Variabel State (`GameStateManager.cs`):**
- `selectedRoute` (PlayerRoute, default None): rute yang dipilih di Character Select (Johan / Nora).
- `composureScore` (int, default 100): skor ketenangan tersangka (0–100). Wajib `<= 30` untuk True Ending.
- `remainingTurns` (int, default 6): berkurang 1 setiap selesai satu siklus interogasi, memicu Babak 3 saat mencapai 0.
- `collectedClues` (List<string>): menyimpan ID bukti yang ditemukan (`Clue_MirrorAngle`, `Clue_LedgerPage`, `Clue_BalconyKey`).
- `isMirrorMode` (bool, default false): status tampilan Mirror Mode saat investigasi.
- `isSlipUnlocked` (bool, default false): aktif jika `composureScore <= 50` untuk membuka pengakuan tidak sengaja Voss.
- `submittedClueID` (string): menyimpan ID bukti yang diajukan pada Konfrontasi Akhir.

**Tanggung Jawab Skrip C# Inti:**
- `GameStateManager.cs`: singleton penyimpan status permainan dan evaluator syarat True Ending vs Bad Ending.
- `CharacterSelectUI.cs`: menyimpan rute terpilih ke `GameStateManager` dan memuat scene Ballroom.
- `DialogueManager.cs`: membaca `DialogueNodeSO` (memilih teks sesuai rute), menjalankan coroutine efek typewriter, dan mengirim riwayat teks ke `BacklogManager.cs`.
- `ChoiceHandler.cs`: instantiation tombol pilihan ke `VerticalLayoutGroup` dan menerapkan `composureDelta` (termasuk bonus Charm Johan).
- `MirrorModeController.cs`: menukar `BG_Ballroom_Real` dan `BG_Ballroom_Mirror` dengan cross-fade, serta mengaktifkan hotspot khusus pantulan.
- `CharacterExpressionController.cs`: mengganti sprite ekspresi dengan cross-fade (0.15s) dan memicu micro-shake saat `composureDelta <= -25`.
- `DeductionPanelUI.cs`: menampilkan kartu bukti terkumpul dan mengunci pilihan bukti final di Babak 3.
- `CameraShakeEffect.cs`: guncangan kamera saat tembakan dan kaca pecah di Prolog.
- `AudioManager.cs`: saluran terpisah untuk looping BGM/ambient dan `PlayOneShot` SFX.

---

## 6. AI Production Pipeline & SOP Kurasi

### 6.1 Pemetaan Tools AI & Software Pendukung

| Pilar Produksi | AI Tool Utama | Software Post-Process | Output |
|---|---|---|---|
| Narrative & Dialogues | Gemini 4 Hydrogen | Google Sheets / Notion | Branching dialogue tree 6 giliran, dua varian rute, & validasi logika deduksi. |
| Visual Assets | Midjourney v6 / Flux.1 (IP-Adapter) | Krita / Photoshop | Background Ballroom (Nyata & Pantulan) & sprite karakter konsisten (`--cref`). |
| Audio & Atmosphere | Suno / Udio (BGM) & ElevenLabs SFX | Audacity | BGM piano lambat + music-box terdistorsi, SFX tembakan, kaca pecah, & klik UI. |
| Code & Scripting | Gemini 4 Hydrogen | Visual Studio / VS Code | Skrip modular C# berbasis ScriptableObject & debugging. |

### 6.2 Standard Operating Procedure (SOP) Kurasi Manual

**Kurasi Aset Visual:**
1. **Alignment:** tumpuk ekspresi sprite karakter sebagai layer di Photoshop/Krita pada kanvas 1200 × 1600 px agar bahu dan dagu sejajar 100%.
2. **Konsistensi Pasangan Background:** pastikan `BG_Ballroom_Real` dan `BG_Ballroom_Mirror` memiliki komposisi identik (hanya detail pantulan yang berbeda) agar cross-fade Mirror Mode mulus.
3. **Background Removal:** hapus latar putih sprite dan bersihkan tepi (Defringe / Remove White Matte) sebelum ekspor ke `.PNG` 32-bit.
4. **Unity Import:** Texture Type: Sprite (2D and UI), Compression: Normal Quality (Max Size: 2048), Pivot karakter: Bottom Center.

**Kurasi Aset Audio:**
1. **Trimming & Loudness:** potong silence di awal/akhir audio di Audacity. Normalisasikan Peak Amplitude BGM ke -12 dB dan SFX ke -6 dB.
2. **Unity Import:** simpan BGM/ambient sebagai `.OGG` (Vorbis) dengan Load Type: Streaming. Simpan SFX pendek sebagai `.WAV` (16-bit, 44.1 kHz) dengan Load Type: Decompress On Load.
