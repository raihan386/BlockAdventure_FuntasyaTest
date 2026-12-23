# Block Adventure — Unity Programmer Technical Test (Funtasya Academy)

Implementasi game puzzle balok 9×9 (_Block Adventure_) menggunakan **Unity 6 (`6000.6.4f1`)** dengan **Universal Render Pipeline (URP 2D)**, dilengkapi fitur lengkap, sistem **Game Feel (Juice)**, serta **URP 2D Post-Processing**.

## Fitur Utama

- **Core Gameplay 9×9 Grid:** Drag & drop balok dengan validasi penempatan real-time, snap-back saat posisi tidak valid, penghancuran baris horizontal, kolom vertikal, serta kotak 3×3 (pola papan Woodoku).
- **Dynamic Color Progression & Color Bonus (+50):** Sistem _ScriptableObject_ (`SquareTextureData`) yang mengganti warna balok berdasarkan threshold skor dan memberikan bonus +50 poin saat seluruh balok warna lama dibersihkan.
- **Multi-Line Congratulation Feedback:** Animasi teks ucapan acak (_Awesome, Cool, Superb, You Rock_, dll.) saat menghancurkan ≥2 garis/kotak sekaligus.
- **Persistent Best Score & Progress Bar:** Penyimpanan skor tertinggi secara persisten via `BinaryDataStream` lengkap dengan progress bar real-time.
- **Request New Shapes & Animated Settings Menu:** Tombol ganti 3 balok (jatah 3x) serta panel Settings beranimasi di Main Menu dengan tombol Mute/Unmute persisten (`PlayerPrefs`).

## Implementasi Game Feel (Juice)

- **Procedural Audio & Combo Pitch Escalation (`SoundManager`):** Efek suara (_pick up, place, invalid, line clear, color bonus, game over, UI click_) dengan eskalasi pitch otomatis saat kombo beruntun.
- **Tactile Placement & Clear Feedback (`GameFeelManager` & `GridSquare`):**
  - Animasi _pop-bounce_ pada setiap balok yang mendarat di papan.
  - _Procedural UI Particle Burst_ berwarna sesuai balok yang hancur.
  - _Camera Micro-Shake_ bertingkat (taruh balok < 1 baris < multi-line combo < color bonus).
  - _Score Punch Scale_ pada kotak skor dan animasi _pop-in_ pada popup Game Over (dilengkapi tampilan skor akhir).

## Lighting & Post-Processing (URP 2D)

- **Global Volume (`MainMenu` & `Game`):** Penerapan **Bloom**, **Neutral Tonemapping**, **Color Adjustments** (contrast & saturation), dan **Vignette** pada `Screen Space - Camera` Canvas.
- **Dynamic Bloom Pulse:** Intensitas Bloom otomatis melonjak sesaat saat baris/combo/bonus terpecahkan lalu kembali halus ke nilai dasar.

## Cara Menjalankan Proyek

1. Buka proyek menggunakan **Unity 6 (`6000.6.4f1`)** atau versi Unity 6 URP 2D yang kompatibel.
2. Buka `Assets/Scenes/MainMenu.unity` lalu tekan **Play** (atau jalankan file build Windows yang disertakan).
