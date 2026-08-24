-- ============================================================
-- docs/sql/2026-08-06__add_pemeriksaan_komitmen_dokumen_path.sql
--
-- Tambah kolom DOKUMEN_PATH ke M_PEMERIKSAAN_KOMITMEN — menyimpan path fisik
-- file dokumen yang di-upload lewat field "Upload Dokumen" pada form Input
-- Pemeriksaan dan Komitmen (disimpan di disk lokal microservice, folder
-- Uploads/pemeriksaan-komitmen/{yyyy-MM-dd}/{timestamp}_{namafile}, mengikuti
-- pola yang sudah dipakai fitur Tikmi KKS/Kertas Kerja). DOKUMEN_NAMA (sudah
-- ada) tetap dipakai sebagai nama tampilan; DOKUMEN_PATH baru ini path fisik
-- untuk baca ulang isinya saat di-download.
--
-- Repo ini tidak punya tooling migrasi EF/DDL otomatis — jalankan file ini
-- MANUAL oleh DBA/operator (dev/test dulu, baru produksi). Cek dulu kolom
-- belum ada:
--   SELECT column_name FROM user_tab_columns WHERE table_name = 'M_PEMERIKSAAN_KOMITMEN' AND column_name = 'DOKUMEN_PATH';
-- ============================================================

ALTER TABLE "M_PEMERIKSAAN_KOMITMEN" ADD "DOKUMEN_PATH" NVARCHAR2(1000)
/
