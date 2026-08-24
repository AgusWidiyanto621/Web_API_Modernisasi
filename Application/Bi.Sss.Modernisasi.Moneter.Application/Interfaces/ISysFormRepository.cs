using Bi.Sss.Modernisasi.Library.Model.Dtos.Tikmi.Response.EtlRataRata6Bulan;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Tikmi.Response.MatrixData;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Tikmi.Response.MIndikator;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Tikmi.Response.SysForm;
using Bi.Sss.Modernisasi.Library.Model.Messages.Request;
using Bi.Sss.Modernisasi.Library.Model.Messages.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bi.Sss.Modernisasi.Moneter.Application.Interfaces
{
    public interface ISysFormRepository
    {
        /// <summary>Lookup template by SYS_FORM_TEMPLATE.ID (direct, preferred).</summary>
        Task<FormTemplateDto?> GetTemplateByTemplateIdAsync(Guid sysFormTemplateId);

        /// <summary>Paged data by SYS_FORM_TEMPLATE.ID (direct, preferred).</summary>
        Task<PagedResponse<Dictionary<string, string>>> GetPagedFormDataByTemplateIdAsync(Guid sysFormTemplateId, PagedRequestDynamicPObject request);

        /// <summary>Legacy: lookup template via indikator join. Use GetTemplateByTemplateIdAsync when possible.</summary>
        Task<FormTemplateDto?> GetTemplateByIndicatorIdAsync(Guid indicatorId);

        /// <summary>Legacy: paged data via indikator join. Use GetPagedFormDataByTemplateIdAsync when possible.</summary>
        Task<PagedResponse<Dictionary<string, string>>> GetPagedFormDataAsync(Guid indicatorId, PagedRequestDynamicPObject request);

        /// <summary>Ambil data indikator (KODE_INDIKATOR + INDIKATOR) dari M_INDIKATOR berdasarkan SYS_FORM_TEMPLATE.ID.</summary>
        Task<MIndikatorDto?> GetIndikatorByTemplateIdAsync(Guid sysFormTemplateId);

        /// <summary>Daftar SEMUA indikator matrix (M_INDIKATOR yg punya SYS_FORM_TEMPLATE): KODE + NAMA.
        /// Agar baris indikator matrix selalu muncul walau belum ada nilai.</summary>
        Task<List<MIndikatorDto>> GetAllMatrixIndikatorAsync();

        /// <summary>Cari SYS_FORM_TEMPLATE berdasarkan nama (LIKE). Digunakan untuk resolusi templateId dari sidebar tanpa query param.</summary>
        Task<Guid?> GetTemplateIdByNamaAsync(string nama);

        /// <summary>Daftar indikator aktif (STATUS_AKTIF=1) dalam satu GROUP_DATA + SYS_FORM_TEMPLATE.ID-nya.
        /// Untuk dropdown indikator di halaman group Data ETL.</summary>
        Task<List<IndikatorByGroupDto>> GetIndikatorByGroupAsync(int groupData);

        /// <summary>Daftar tab (REL_INDIKATOR_SYS_FORM_TEMPLATE) untuk satu indikator: TAB_INDEX, TAB_NAME, templateId.
        /// Jumlah tab dinamis (0/1/2/3...). Untuk komponen EtlDataView &amp; Desain.</summary>
        Task<List<MenuFormTabDto>> GetEtlTabsByIndikatorAsync(Guid indikatorId);

        // ── Desain template (Konfigurasi Laporan > Desain) ──────────────────

        /// <summary>Tambah tab baru: buat SYS_FORM_TEMPLATE (default periode_data+sandi_bank) + REL_INDIKATOR. Return templateId baru.</summary>
        Task<Guid?> AddTabAsync(Guid indikatorId, string tabName, string createdBy);

        /// <summary>Ubah nama tab (REL_INDIKATOR + SYS_FORM_TEMPLATE.NAMA).</summary>
        Task<bool> RenameTabAsync(Guid templateId, string tabName, string modifiedBy);

        /// <summary>Hapus tab: SYS_FORM_DATA + REL (indikator &amp; menu) + SYS_FORM_TEMPLATE.</summary>
        Task<bool> DeleteTabAsync(Guid templateId);

        /// <summary>Simpan kolom (rebuild TEMPLATE_JSON attributes) untuk satu template.</summary>
        Task<bool> SaveTemplateColumnsAsync(Guid templateId, List<TemplateColumnDto> columns, string modifiedBy);

        /// <summary>Ambil daftar tab (TAB_INDEX, TAB_NAME, ID_SYS_FORM_TEMPLATE) dari REL_MENU_SYS_FORM_TEMPLATE berdasarkan ID_MENU.</summary>
        Task<List<MenuFormTabDto>> GetTabsByMenuIdAsync(Guid menuId);

        /// <summary>Debug: raw query tanpa filter ketat + exception info.</summary>
        Task<object> GetTabsDebugAsync(Guid menuId);

        /// <summary>Hitung rata-rata 6 bulan dari INDIKATORKOMPONENVALUE join M_INDIKATOR + M_BANK dengan filter periode, bank, dan kode indikator.</summary>
        Task<PagedResponse<RataRata6BulanQueryDto>> GetRataRata6BulanAsync(PagedRequestDynamicPObject request);

        /// <summary>Insert (append) baris hasil upload Excel ke SYS_FORM_DATA untuk satu SYS_FORM_TEMPLATE.ID.
        /// Setiap row: key = nama atribut template, value = nilai. PERIODE &amp; SANDI_BANK diambil dari key periode/sandi.
        /// Mengembalikan jumlah baris yang berhasil di-insert.</summary>
        Task<int> InsertFormDataAsync(Guid sysFormTemplateId, List<Dictionary<string, string>> rows, string createdBy);

        /// <summary>Matrix data: per bank, agregasi SUM(VALUE) per KODE_INDIKATOR dari INDIKATORKOMPONENVALUE
        /// (join M_INDIKATOR + M_BANK), dengan filter periode (range) dan sandi_bank.</summary>
        Task<PagedResponse<MatrixDataQueryDto>> GetMatrixDataAsync(PagedRequestDynamicPObject request);
    }
}
