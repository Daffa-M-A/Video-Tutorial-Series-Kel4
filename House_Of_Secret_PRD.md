# Project Requirement Document (PRD): House Of Secret

**Versi Dokumen:** 1.0  
**Referensi Utama:** [House_Of_Secret_GDD.md](file:///c:/Ginza/Github/Video-Tutorial-Series-Kel4/House_Of_Secret_GDD.md)  
**Target Milestone:** Vertical Slice / Playable Prototype (5–7 Menit Gameplay)  
**Engine & Platform:** Unity 2D (6000.x / LTS) — PC (Windows / macOS)  
**Resolusi Standar:** 1920 × 1080 px (16:9)  

---

## 1. Tujuan Proyek (Project Objectives)

### 1.1 Tujuan Produk & Pengalaman Pemain
- Membangun **Vertical Slice** yang dapat dimainkan penuh (*playable prototype*) untuk game *Detective / Murder Mystery Visual Novel* berjudul **House Of Secret** dengan atmosfer *Painterly Gothic Noir Mystery*.
- Memvalidasi daya tarik inti (*core pillars*) game:
  1. **Dual-Protagonist Twist:** Memilih Johan atau Nora di awal mengubah siapa yang selamat, siapa yang tewas, serta sudut pandang dan kemampuan investigasi.
  2. **Mirror Mechanic:** Memeriksa pantulan cermin untuk mengungkap petunjuk yang tidak tampak di dunia nyata.
  3. **Tactical Interrogation:** Sistem *Composure Gauge* dan batas 6 giliran yang memberi tekanan waktu dan konsekuensi nyata pada pilihan dialog.
- Menyajikan alur utuh berdurasi 5–7 menit dari Prolog hingga 2 Ending (*True Ending* dan *Bad Ending*).

### 1.2 Tujuan Teknis
- Mengimplementasikan **VN & Dialogue Engine bergaya Ren'Py di atas Unity 2D** yang mendukung perintah berbasis *scene*, *show/hide character* beserta ekspresi dan posisi, dialog bernama, serta *menu* pilihan bercabang.
- Menyusun arsitektur kode C# yang modular dan *data-driven* agar Vertical Slice dapat diperluas menjadi Full Game (3–4 jam, 5 lokasi, 6 tersangka, 4 ending) tanpa merombak sistem inti.

### 1.3 Kriteria Keberhasilan (Acceptance Criteria)
- Pemain dapat menyelesaikan seluruh *Core Gameplay Loop* tanpa *soft-lock* atau error runtime.
- Sistem VN bergaya Ren'Py mampu mengeksekusi `scene`, `show`, `hide`, pergantian ekspresi, dialog bernama, dan percabangan `menu` dengan mulus dan sinkron dengan variabel gameplay (*Composure*, *Clues*, *Turns*, *Route*).
- Kedua kondisi ending (*True Ending* dan *Bad Ending*) dapat dicapai sesuai syarat logika yang ditetapkan.

---

## 2. Ruang Lingkup (Project Scope)

### 2.1 In-Scope (Vertical Slice)
| Area | Cakupan Vertical Slice |
|---|---|
| **Rute Karakter** | Layar pemilihan Johan & Nora; 1 rute penuh (Johan Vale) + variasi dialog dan fitur *Deduction* dasar untuk rute Nora Vale. |
| **Lokasi / Scene** | 1 ruangan utama: **Ballroom Cermin** dalam 2 versi (`BG_Ballroom_Real` dan `BG_Ballroom_Mirror`). |
| **Tersangka Interogasi** | 1 tersangka: **Madame Elise Voss** (4 ekspresi lengkap). |
| **Bukti (Clues)** | 3 kartu bukti: `Clue_MirrorAngle`, `Clue_LedgerPage`, dan `Clue_BalconyKey`. |
| **Struktur Babak** | Babak 1 (Prolog Silver Gala), Babak 2A (Investigasi TKP + Mirror Mode), Babak 2B (Interogasi 6 Giliran), Babak 3 (Konfrontasi Akhir / Deduction UI). |
| **Ending** | 2 ending: **True Ending ("Mirror Truth")** dan **Bad Ending ("Silence in the Glass")**. |
| **Sistem VN** | Engine VN bergaya Ren'Py di Unity (`scene`, `show`, `hide`, ekspresi, dialog bernama, `menu` bercabang, efek kamera/audio, backlog). |

### 2.2 Out-of-Scope (Ditunda untuk Full Game)
- 4 lokasi tambahan (*East Wing, Greenhouse, Cellar, Servants' Quarters*).
- 5 tersangka tambahan (*Dr. Anton Reyes, Celeste Marlowe, Inspektur Harlan Cross, Bram, Sosok Bertopeng Perak*).
- Kampanye penuh rute Nora Vale dan 4 ending versi Full Game (*Justice, Revenge, Silence, Cross-Route True Ending*).
- Fitur *voice acting* penuh dan sistem *multi-slot save/load* lintas bab.

---

## 3. Daftar Fitur & Kebutuhan Fungsional (Functional Requirements)

| ID | Nama Fitur | Deskripsi Kebutuhan | Prioritas |
|---|---|---|---|
| **FR-01** | **Character Select Screen** | Menampilkan 2 panel (Johan di kiri, Nora di kanan) lengkap dengan sprite, nama, kemampuan khusus, dan kelemahan. Hover menampilkan highlight *Candle Amber* (`#D99B52`), klik mengunci rute ke `GameStateManager` dan memuat scene Ballroom. | Must Have |
| **FR-02** | **Ren'Py-Style VN Engine** | Menjalankan urutan perintah naratif: pergantian latar (`scene`), tampil/sembunyi karakter dengan ekspresi & posisi (`show`/`hide`), dialog bernama dengan efek *typewriter* (0.03s/karakter), dan percabangan `menu`. | Must Have |
| **FR-03** | **Investigasi TKP & Hotspot** | Pada Babak 2A, pemain dapat mengklik objek interaktif (*hotspot*) di Ballroom untuk memeriksa TKP dan membuka bukti ke *Case Board*. | Must Have |
| **FR-04** | **Mirror Mode Mechanic** | Pemain dapat menekan tombol `M` atau mengklik ikon cermin untuk beralih antara Mode Nyata (`BG_Ballroom_Real`) dan Mode Pantulan (`BG_Ballroom_Mirror`) dengan efek *cross-fade*. Hotspot khusus pantulan hanya aktif saat Mirror Mode menyala. | Must Have |
| **FR-05** | **Interogasi: Composure & Turn Limit** | Tersangka memiliki *Composure Gauge* (0–100, awal 100) dan batas 6 giliran. Pilihan taktik (`[Logika]`, `[Empati]`, `[Desak]`) mengubah nilai Composure dan memicu perubahan ekspresi serta efek visual. | Must Have |
| **FR-06** | **Kemampuan Khusus Rute** | Rute **Johan (*Charm*)**: setiap opsi berlabel `[Empati]` mendapat bonus `-5` Composure tambahan. Rute **Nora (*Deduction*)**: satu pernyataan kontradiktif tersangka otomatis ditandai secara visual di panel Backlog. | Must Have |
| **FR-07** | **Checkpoint Slip (Clue ke-3)** | Jika `composureScore <= 50` pada giliran ke-4 atau ke-5, skrip otomatis memicu pengakuan tidak sengaja Madame Voss dan membuka bukti `Clue_BalconyKey`. | Must Have |
| **FR-08** | **Case Board & Deduction Panel** | Panel *modal overlay* (`Tab` / ikon tas kerja) menampilkan maksimal 3 Kartu Bukti. Pada Babak 3 (saat Turn 6 selesai), panel terbuka otomatis agar pemain memilih 1 bukti dan menekan **"Ajukan Tuduhan"**. | Must Have |
| **FR-09** | **Backlog / History Panel** | Panel *scroll* vertikal (`H` / Scroll Up) yang mencatat seluruh riwayat nama pembicara dan teks dialog untuk memeriksa ulang alibi dan kontradiksi. | Must Have |
| **FR-10** | **Evaluator Ending** | Mengevaluasi `composureScore` dan `submittedClueID` di akhir Babak 3 untuk memutar skrip **True Ending** atau **Bad Ending**. | Must Have |
| **FR-11** | **Audio & Juice Presentation** | Mendukung BGM looping, SFX *one-shot* (tembakan, kaca pecah, clue unlock, typewriter), *camera shake* saat tembakan/kaca pecah, serta *micro-shake* pada sprite saat Composure turun drastis (`<= -25`). | Must Have |

---

## 4. Arsitektur Sistem & Mekanik Gameplay

### 4.1 Core Gameplay Loop
```
Character Select (Johan / Nora)
  → Babak 1: Prolog Silver Gala (VN Sequence + Tembakan)
  → Babak 2A: Investigate Scene & Mirror Check → Collect Clues
  → Babak 2B: Interrogate Madame Voss (6 Turns, Tactics, Break Composure)
  → Babak 3: Confront with Evidence (Deduction UI)
  → Verdict (True Ending / Bad Ending)
```

### 4.2 Variabel State Inti (`GameStateManager`)
| Variabel | Tipe | Default | Fungsi |
|---|---|---|---|
| `selectedRoute` | `PlayerRoute` (`None`, `Johan`, `Nora`) | `None` | Menyimpan karakter yang dipilih pemain; memengaruhi teks dialog dan kemampuan khusus. |
| `composureScore` | `int` (clamp 0–100) | `100` | Tingkat ketenangan Madame Voss. Warna *Slider* berubah dari *Silver Mirror* (`#5C6F7E`) ke *Crimson Velvet* (`#5A1420`) saat `<= 30`. |
| `remainingTurns` | `int` | `6` | Sisa giliran interogasi; berkurang 1 tiap akhir giliran. Mencapai `0` memicu Babak 3. |
| `collectedClues` | `List<string>` | `[]` | Daftar ID bukti yang ditemukan (`Clue_MirrorAngle`, `Clue_LedgerPage`, `Clue_BalconyKey`). |
| `isMirrorMode` | `bool` | `false` | Status aktif/tidaknya tampilan Mode Pantulan saat investigasi. |
| `isSlipUnlocked` | `bool` | `false` | Aktif jika `composureScore <= 50` pada giliran 4–5 untuk membuka `Clue_BalconyKey`. |
| `submittedClueID` | `string` | `""` | ID bukti yang dipilih pemain saat Konfrontasi Akhir. |

### 4.3 Aturan Mekanik Interogasi
- **Opsi Tepat (Menekan kontradiksi alibi):** `-25` Composure → memicu ekspresi `shocked` atau `suspicious` + *micro-shake* sprite.
- **Opsi Netral (Menggali kronologi):** `-10` Composure → menambah informasi kesaksian ke Backlog.
- **Opsi Keliru (Menuduh tanpa dasar):** `+10` Composure → memicu ekspresi `smirk`.
- **Bonus Rute:**
  - Johan (*Charm*): `-5` Composure ekstra pada pilihan bertipe `[Empati]`.
  - Nora (*Deduction*): Menandai 1 baris kontradiksi di Backlog dengan sorotan khusus.

### 4.4 Skema Kontrol (Unity Input System)
| Input | Aksi |
|---|---|
| Klik Kiri / `Space` / `Enter` | Melanjutkan baris dialog berikutnya atau *skip* animasi *typewriter*. |
| Klik Kiri pada Hotspot | Menginspeksi objek petunjuk pada Babak 2A. |
| `M` / Klik Ikon Cermin | Beralih antara Mode Nyata dan Mode Pantulan (*Mirror Mode*). |
| `1`, `2`, `3` / Klik Kiri | Memilih opsi pada `menu` dialog atau memilih kartu bukti di panel deduksi. |
| Scroll Wheel Up / `H` | Membuka atau menutup panel Backlog. |
| `Tab` / Ikon Tas Kerja | Membuka atau menutup panel Case Board. |

---

## 5. Sistem Dialog, Ekspresi Karakter & VN Bergaya Ren'Py

Untuk memenuhi kebutuhan alur kerja kreatif dan teknis yang menyerupai **Ren'Py Engine** di dalam Unity 2D, sistem VN dibangun berbasis **Command Sequence / Script Runner** yang memisahkan *narasi & arahan panggung* dari *logika UI*.

### 5.1 Konsep Utama & Registrasi Aset (Definitions)
Sebelum skrip dijalankan, setiap entitas visual didaftarkan dalam *Registry / Database* (`VNCharacterDatabaseSO` & `VNBackgroundDatabaseSO`):
1. **Karakter (`CharacterDef`):**
   - `characterID`: alias singkat seperti `johan`, `nora`, `voss`, `narrator`.
   - `displayName`: nama yang tampil di *Dialogue Box* (contoh: `"Madame Elise Voss"`).
   - `nameColor`: warna teks nama (mis. *Gilded Ivory* `#EAE2D3` atau *Candle Amber* `#D99B52`).
   - `expressions`: kamus (*dictionary*) pasangan `expressionKey` → `Sprite` (contoh: `neutral`, `suspicious`, `shocked`, `smirk`, `dying`).
2. **Background (`BackgroundDef`):**
   - `bgID`: `ballroom_real`, `ballroom_mirror`, `black`.
   - `sprite`: aset background 2048 × 1152 px.
3. **Slot Posisi Panggung (`StagePosition`):**
   - Preset posisi standar pada layar 1920 × 1080: `left`, `center`, `right`, serta dukungan `far_left` / `far_right` bila diperlukan.

### 5.2 Spesifikasi Perintah VN (Ren'Py-Like Commands)
Engine VN harus mendukung perintah-perintah berikut secara berurutan di dalam setiap `label` / blok skrip:

| Perintah | Sintaks / Parameter | Perilaku Sistem di Unity |
|---|---|---|
| **`scene`** | `scene <bgID> [with <transition>]` | Mengganti gambar pada layer `InteriorBG` (mis. `ballroom_real`, `black`), **otomatis menyembunyikan seluruh karakter aktif di panggung** (sesuai perilaku standar Ren'Py), dan menjalankan transisi (`fade`, `dissolve`, `none`). |
| **`show`** | `show <charID> <expression> [at <pos>] [with <transition>]` | Menampilkan karakter pada layer `Character` di posisi `pos` (default `center`). Jika `charID` **sudah tampil** di panggung, sistem tidak membuat instance baru melainkan melakukan **cross-fade ekspresi (0.15s)** dan/atau animasi perpindahan posisi. |
| **`hide`** | `hide <charID> [with <transition>]` | Menghapus/menghilangkan karakter `charID` dari panggung dengan transisi keluar (`dissolve`, `fadeout`). |
| **Dialog Bernama** | `<charID> "<teks>"` (atau `"<teks>"` untuk narator) | Menampilkan `displayName` pada *Dialogue Box* (disembunyikan jika narator), mengetikkan `<teks>` dengan *typewriter* (0.03s/karakter), menunggu input lanjut, lalu mengirim baris ke `BacklogManager`. Mendukung flag `isContradiction` (untuk *Deduction* Nora) dan variasi teks per rute (`routeOnly` / `noraVariantText`). |
| **`menu` (Pilihan Bercabang)** | `menu:` diikuti daftar opsi `{ label, tacticTag, condition, composureDelta, isEmpathy, unlockClueID, jumpTarget }` | Menahan alur dialog dan memunculkan tombol secara dinamis di `ChoiceContainer` (`VerticalLayoutGroup`). Opsi dapat menyertakan syarat bukti (`requiredClueID`). Saat pemain memilih, sistem memperbarui state (`composureScore`, *Charm* bonus, bukti baru) lalu melompat ke `jumpTarget`. |
| **`label` & `jump`** | `label <labelID>` / `jump <labelID>` | Menandai titik awal segmen cerita dan mengalihkan eksekusi skrip ke label tertentu (termasuk percabangan berbasis kondisi `if composureScore <= 30`). |
| **Efek & Integrasi Gameplay** | `play bgm/sfx <id>`, `shake camera`, `shake char <charID>`, `end_turn`, `start_investigation`, `open_deduction` | Memicu `AudioManager`, `CameraShakeEffect`, pengurangan giliran (`remainingTurns--`), atau menyerahkan kontrol sementara ke mode Investigasi / Deduction Panel sebelum kembali ke alur VN. |

### 5.3 Contoh Alur Skrip Bergaya Ren'Py (Referensi Implementasi)
Berikut contoh representasi skrip untuk Prolog dan potongan Interogasi Madame Voss yang menggambarkan cara kerja sistem:

```renpy
label prologue_start:
    scene ballroom_real with fade
    play bgm BGM_Prologue_PianoBox

    if route == Johan:
        show nora neutral at center with dissolve
        nora "Ada sesuatu yang harus kukatakan padamu setelah toast..."
    else:
        show johan neutral at center with dissolve
        johan "Ada sesuatu yang harus kukatakan padamu setelah toast..."

    play sfx SFX_Gunshot
    shake camera
    play sfx SFX_GlassShatter

    if route == Johan:
        show nora dying at center with flash
        nora "Jangan percaya… bayanganmu."
    else:
        show johan dying at center with flash
        johan "Bukan aku… targetnya."

    hide nora with fade
    hide johan with fade
    scene black with fade
    jump act2_investigation

label turn4_voss_alibi:
    scene ballroom_real
    show voss neutral at center with dissolve
    voss "Sepanjang malam aku berada di ruang kerjaku. Tidak ada alasan bagiku mendekati balkon timur." # contradiction=true

    menu:
        "[Logika] Tanyakan arah tembakan dari balkon timur" if has_clue("Clue_MirrorAngle"):
            add_composure -25
            show voss shocked at center with shake
            voss "Itu—dari balkon timur aku bahkan tidak bisa melihat siapa pun dengan jelas!"
            jump check_voss_slip

        "[Empati] Singgung beban menjaga nama besar Silver Palace" (empathy=true):
            add_composure -10 # + (-5) otomatis jika route == Johan
            show voss suspicious at center
            voss "Kau tidak tahu apa yang harus kukorbankan demi tempat ini."
            end_turn
            jump turn5_start

        "[Desak] Tuduh Voss menembak langsung di depan tamu":
            add_composure +10
            show voss smirk at center
            voss "Tuduhan yang gegabah. Semua tamu melihatku tidak berada di tengah ballroom."
            end_turn
            jump turn5_start
```

### 5.4 Integrasi dengan Arsitektur Unity (`ScriptableObject` / Parser)
Agar fleksibel untuk tim Unity:
- **Opsi Data Utama:** Mengembangkan `DialogueNodeSO` menjadi **`VNScriptSO` / `VNBlockSO`** yang berisi daftar polimorfik (`[SerializeReference] List<VNCommand>`) untuk `SceneCommand`, `ShowCharacterCommand`, `HideCharacterCommand`, `SayCommand`, `MenuCommand`, `BranchConditionCommand`, dan `GameplayEventCommand`.
- **Opsional (Text-to-Asset Importer):** Menyediakan parser sederhana dari file teks `.vn` / `.txt` (berformat seperti contoh di atas) menjadi struktur `VNCommand` agar penulis cerita dapat menulis dialog seperti di Ren'Py tanpa harus mengisi puluhan asset `ScriptableObject` secara manual.

---

## 6. Spesifikasi Karakter & Aset Visual

### 6.1 Karakter Vertical Slice

#### 1. Johan Vale (Protagonis Rute Utama / Korban di Rute Nora)
- **Peran:** Adik laki-laki, pewaris keluarga Vale.
- **Kepribadian:** Impulsif, karismatik, emosional.
- **Kemampuan Khusus (*Charm*):** Membuat NPC lebih terbuka; memberi bonus `-5` Composure pada setiap pilihan `[Empati]`.
- **Kelemahan:** Mudah terprovokasi, rawan keceplosan.
- **Nada Cerita:** Duka mentah dan dorongan balas dendam.
- **Sprite Wajib:** `Johan_Neutral`, `Johan_Dying`.

#### 2. Nora Vale (Protagonis Rute Alternatif / Korban di Rute Johan)
- **Peran:** Kakak perempuan, pilar keluarga Vale.
- **Kepribadian:** Tenang, analitis, tertutup.
- **Kemampuan Khusus (*Deduction*):** Mendeteksi dan menandai otomatis 1 kontradiksi kesaksian di panel Backlog.
- **Kelemahan:** Lambat percaya, membuat sebagian NPC menutup diri.
- **Nada Cerita:** Kontrol dingin yang perlahan retak oleh rasa bersalah.
- **Sprite Wajib:** `Nora_Neutral`, `Nora_Dying`.

#### 3. Madame Elise Voss (Tersangka Utama Vertical Slice)
- **Peran:** Pemilik Silver Palace yang anggun namun diam-diam menyembunyikan kebangkrutan dan utang keluarga Vale.
- **Perilaku Interogasi:** Mempertahankan ketenangan (*Composure* 100); mudah membalikkan tuduhan tanpa bukti (`smirk`), namun goyah jika ditekan dengan bukti sudut tembakan cermin dan buku besar.
- **Sprite Wajib (4 Ekspresi):**
  - `Voss_Neutral` — Anggun, tenang, dagu terangkat.
  - `Voss_Suspicious` — Alis mengerut, mata menyipit.
  - `Voss_Shocked` — Mata melebar, napas tertahan.
  - `Voss_Smirk` — Senyum tipis penuh kendali.

### 6.2 Karakter Full Game (Referensi Ekspansi)
1. **Dr. Anton Reyes:** Dokter keluarga yang gugup, terkait tanda tangan palsu.
2. **Celeste Marlowe:** Kekasih/tunangan saudara yang tewas dengan alibi terlalu sempurna.
3. **Inspektur Harlan Cross:** Detektif tamu yang terburu-buru ingin menutup kasus.
4. **Bram:** Kepala butler selama 30 tahun yang mengetahui seluruh rahasia keluarga Vale.
5. **Sosok Bertopeng Perak:** Tamu tak diundang yang hanya tampak di dalam pantulan cermin.

### 6.3 Standar Aset Visual & Prop
- **Sprite Karakter:** `.PNG` 32-bit transparan, 1200 × 1600 px (3:4 *half-body*), Pivot Unity: *Bottom Center* `(0.5, 0)`, PPU: 100. Bahu dan dagu antar ekspresi wajib sejajar 100% agar `show` cross-fade tidak bergeser.
- **Background:** 2048 × 1152 px (16:9 dengan bleed ±6% untuk *camera shake*). Komposisi identik antara `BG_Ballroom_Real` dan `BG_Ballroom_Mirror`. Area 30% terbawah (~320 px) bersih dari detail mencolok demi keterbacaan *Dialogue Box*.
- **Clue Cards (3 Ikon, 512 × 512 px `.PNG`):**
  1. `Clue_MirrorAngle` — Retakan peluru di cermin (menunjukkan arah tembakan dari balkon timur).
  2. `Clue_LedgerPage` — Halaman buku besar robek (angka utang keluarga Vale & tanda tangan Voss).
  3. `Clue_BalconyKey` — Kunci balkon timur milik Madame Voss.

---

## 7. Ringkasan Alur Cerita, Dialog & Percabangan

| Babak | Durasi | Alur & Event Kunci | Output / State |
|---|---|---|---|
| **Babak 1: Prolog (Silver Gala)** | ±1 Menit | Pemilihan Johan/Nora → dialog singkat penuh ketegangan → lampu berkedip, tembakan, cermin pecah → kata-kata terakhir berbeda per rute (*Rute Johan:* `"Jangan percaya… bayanganmu."`; *Rute Nora:* `"Bukan aku… targetnya."`) → Title Card. | `selectedRoute` terkunci. |
| **Babak 2A: Investigasi TKP** | ±1 Menit | Pemain memeriksa hotspot di Ballroom & menggunakan Mirror Mode. Memeriksa cermin pecah (Mirror Mode) membuka `Clue_MirrorAngle`; memeriksa saku jas saudara membuka `Clue_LedgerPage`. | 2 Clue awal masuk ke `collectedClues`. |
| **Babak 2B: Interogasi Madame Voss** | ±2–3 Menit | 6 giliran dialog bercabang (`menu`). Jika `composureScore <= 50` pada giliran 4–5, Voss keceplosan soal balkon timur dan otomatis membuka `Clue_BalconyKey`. | `composureScore`, `isSlipUnlocked`, `Clue_BalconyKey`. |
| **Babak 3: Konfrontasi & Ending** | ±1–2 Menit | Turn 6 berakhir, Deduction UI terbuka otomatis. Pemain memilih 1 bukti dan menekan **"Ajukan Tuduhan"**. | Evaluasi Ending. |

### Kondisi Percabangan Ending
- **True Ending — "Mirror Truth":** `composureScore <= 30` **DAN** bukti yang diajukan adalah `Clue_BalconyKey` (atau `Clue_MirrorAngle` bila bukti ke-3 belum terbuka). Voss mengaku menembak pantulan di cermin untuk membunuh **pemain**, sementara saudara yang tewas mengorbankan diri.
- **Bad Ending — "Silence in the Glass":** `composureScore > 30` **ATAU** pemain mengajukan bukti yang keliru (`Clue_LedgerPage`). Voss memutarbalikkan tuduhan dan menawarkan kesepakatan diam; kebenaran terkubur saat fajar tiba.

---

## 8. Persyaratan Non-Fungsional & Teknis (Non-Functional Requirements)

### 8.1 UI, Canvas & Visual Style
- **Estetika:** *Painterly Gothic Noir Mystery (Semi-Realistic Anime Illustration)* dengan pencahayaan chiaroscuro.
- **Color Palette Wajib:**
  - *Abyssal Black* (`#121418`) — Bayangan terdalam & dasar panel Dialogue Box (opasitas 85–90%).
  - *Crimson Velvet* (`#5A1420`) — Aksen bahaya, latar tombol pilihan, Composure Gauge kritis (`<= 30`).
  - *Candle Amber* (`#D99B52`) — Bingkai UI, highlight hover, indikator giliran aktif.
  - *Gilded Ivory* (`#EAE2D3`) — Warna teks dialog utama (`TextMeshPro`) dan ikon petunjuk.
  - *Silver Mirror* (`#5C6F7E`) — Aksen kabut/cermin dan Composure Gauge tenang.
- **Unity Canvas:** Reference Resolution 1920 × 1080, Render Mode *Screen Space - Camera*, Canvas Scaler *Scale With Screen Size* (Match 0.5).
- **Sorting Layers (Urutan Render):** `ParallaxBG` → `InteriorBG` → `Character` → `ForegroundVFX` → `UI`.

### 8.2 Standar Audio
- **BGM:** Format `.OGG` (Vorbis), Load Type *Streaming*, normalisasi Peak Amplitude `-12 dB` (`BGM_Prologue_PianoBox`, `BGM_InterrogationLoop`).
- **SFX:** Format `.WAV` (16-bit, 44.1 kHz), Load Type *Decompress On Load*, normalisasi Peak Amplitude `-6 dB` (`SFX_Gunshot`, `SFX_GlassShatter`, `SFX_ClueUnlock`, `SFX_Typewriter`).

### 8.3 Struktur Proyek & Modul Skrip Unity
Seluruh aset dan kode ditempatkan di bawah `Assets/_Project/` dengan pemisahan tanggung jawab:
- `Core/`: `GameStateManager.cs`, `SceneTransitioner.cs`
- `VN/` *(Ren'Py-Style Engine)*: `VNScriptRunner.cs`, `VNCommand.cs`, `VNCharacterDatabaseSO.cs`, `VNStageController.cs` (`scene`/`show`/`hide`), `DialogueManager.cs`, `ChoiceHandler.cs`, `BacklogManager.cs`
- `Data/`: `ClueDataSO.cs`, `VNScriptSO.cs`
- `Presentation/`: `CharacterExpressionController.cs`, `MirrorModeController.cs`, `CameraShakeEffect.cs`, `AudioManager.cs`
- `UI/`: `CharacterSelectUI.cs`, `HUDController.cs`, `DeductionPanelUI.cs`
