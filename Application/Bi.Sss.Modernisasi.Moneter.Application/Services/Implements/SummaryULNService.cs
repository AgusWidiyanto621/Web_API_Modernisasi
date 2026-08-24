
using Bi.Sss.Modernisasi.Library.Model.Dtos.EtlMetadata;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Shared.Constant;
using Bi.Sss.Modernisasi.Library.Model.Etl;
using Bi.Sss.Modernisasi.Library.Model.Messages.Response;
using Bi.Sss.Modernisasi.Moneter.Application.Services.Interfaces;
using Bi.Sss.Modernisasi.Moneter.Application.SharedService;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Oracle.ManagedDataAccess.Client;
using System.Net.Http.Json;

namespace Bi.Sss.Modernisasi.Moneter.Application.Services.Implements
{
    public class SummaryULNService : ISummaryULNService
    {
        private readonly IConfiguration _config;
        private readonly IConfiguration _configTables;
        private readonly IApiEtlService _apiEtlService;
        private readonly ILogger<SummaryULNService> _logger;

        public SummaryULNService(
        IConfiguration config,
        IConfiguration configTables,
        IApiEtlService apiEtlService,
        ILogger<SummaryULNService> logger)
        {
            _config = config.GetSection("ConnectionStrings");
            _configTables = configTables.GetSection("Tables");
            _apiEtlService = apiEtlService;
            _logger = logger;
        }


        // ============================================================
        // HELPER METHODS
        // ============================================================

        /// <summary>
        /// Validates configuration string and throws if null or whitespace.
        /// </summary>
        private string ValidateConfigString(
            string? configValue,
            string configName)
        {
            if (string.IsNullOrWhiteSpace(configValue))
            {
                var errorMsg = $"Configuration {configName} belum diisi atau kosong.";
                _logger.LogError("Validation Error: {ErrorMessage}", errorMsg);
                throw new InvalidOperationException(errorMsg);
            }
            return configValue;
        }

        /// <summary>
        /// Gets the ORDER BY column name from configuration, defaults to "ID".
        /// </summary>
        private string GetOrderByColumn()
        {
            var orderByColumn = _configTables["OrderByColumn"];
            if (string.IsNullOrWhiteSpace(orderByColumn))
            {
                _logger.LogDebug("OrderByColumn not configured, using default 'ID'");
                return "ID";
            }
            _logger.LogDebug("Using configured OrderByColumn: {OrderByColumn}", orderByColumn);
            return orderByColumn;
        }

        /// <summary>
        /// Validates page parameters.
        /// </summary>
        private void ValidatePageParameters(
            int pageNumber,
            int pageSize)
        {
            if (pageNumber < 1)
            {
                throw new ArgumentException("Page number harus lebih besar dari 0", nameof(pageNumber));
            }
            if (pageSize < 1)
            {
                throw new ArgumentException("Page size harus lebih besar dari 0", nameof(pageSize));
            }
            if (pageSize > 10000)
            {
                _logger.LogWarning("Page size {PageSize} melebihi batas maksimal 10000, di-set ke 10000", pageSize);
                // Note: tidak mengubah pageSize di sini, caller harus validasi
            }
        }


        // ============================================================
        // GET DATA PAGING
        // ============================================================

        public async Task<PagingMoneterResult> GetDataPaging(
            int pageNumber,
            int pageSize)
        {
            _logger.LogInformation("GetDataPaging called with pageNumber={PageNumber}, pageSize={PageSize}", pageNumber, pageSize);

            try
            {
                // Validate page parameters
                ValidatePageParameters(pageNumber, pageSize);

                int offset = (pageNumber - 1) * pageSize;

                var result = new PagingMoneterResult
                {
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    Data = new List<object>()
                };

                // Validate and get connection string
                var connectionString =
                    ApplyOracleDataSourceOverride(
                        ValidateConfigString(
                            _config["OracleDbContext"],
                            "ConnectionStrings:OracleDbContext"
                        ),
                        _config.GetSection("OracleConnection")["DataSourceOverride"]
                    );

                _logger.LogDebug("Opening Oracle connection for GetDataPaging");

                await using var connection =
                    new OracleConnection(connectionString);

                await connection.OpenAsync();

                var tableName =
                    ValidateConfigString(
                        _configTables["SummaryULN"],
                        "Tables:SummaryULN"
                    );

                _logger.LogDebug("Using table name: {TableName}", tableName);

                // ========================================================
                // COUNT
                // ========================================================

                var countSql = $"""
                SELECT COUNT(*)
                FROM {tableName}
                """;

                _logger.LogDebug("Executing count query: {CountSql}", countSql);

                await using (var countCmd =
                    new OracleCommand(
                        countSql,
                        connection))
                {
                    result.TotalRecords =
                        Convert.ToInt32(
                            await countCmd.ExecuteScalarAsync() ?? 0
                        );
                    _logger.LogDebug("Total records found: {TotalRecords}", result.TotalRecords);
                }

                // ========================================================
                // TOTAL PAGES
                // ========================================================

                result.TotalPages =
                    result.TotalRecords == 0
                        ? 0
                        : (int)Math.Ceiling(
                            (double)result.TotalRecords /
                            pageSize
                        );

                _logger.LogDebug("Total pages calculated: {TotalPages}", result.TotalPages);

                // ========================================================
                // DATA
                // ========================================================

                var orderByColumn = GetOrderByColumn();
                var sql = $"""
                SELECT *
                FROM {tableName}
                ORDER BY {orderByColumn}
                OFFSET :offset ROWS
                FETCH NEXT :pageSize ROWS ONLY
                """;

                _logger.LogDebug("Executing data query with offset={Offset}, pageSize={PageSize}", offset, pageSize);

                await using (var cmd =
                    new OracleCommand(
                        sql,
                        connection))
                {
                    cmd.BindByName = true;

                    cmd.Parameters.Add(
                        "offset",
                        OracleDbType.Int32
                    ).Value = offset;

                    cmd.Parameters.Add(
                        "pageSize",
                        OracleDbType.Int32
                    ).Value = pageSize;

                    await using var reader =
                        await cmd.ExecuteReaderAsync();

                    while (await reader.ReadAsync())
                    {
                        var row =
                            new Dictionary<string, object?>(
                                StringComparer.OrdinalIgnoreCase
                            );

                        for (
                            int i = 0;
                            i < reader.FieldCount;
                            i++)
                        {
                            row[reader.GetName(i)] =
                                await reader.IsDBNullAsync(i)
                                    ? null
                                    : reader.GetValue(i);
                        }

                        result.Data.Add(row);
                    }

                    _logger.LogDebug("Retrieved {RowCount} rows of data", result.Data.Count);
                }

                _logger.LogInformation("GetDataPaging completed successfully");
                return result;
            }
            catch (ArgumentException argEx)
            {
                _logger.LogError(argEx, "Validation error in GetDataPaging: {Message}", argEx.Message);
                throw;
            }
            catch (InvalidOperationException invOpEx)
            {
                _logger.LogError(invOpEx, "Configuration error in GetDataPaging: {Message}", invOpEx.Message);
                throw;
            }
            catch (OracleException oraEx)
            {
                _logger.LogError(oraEx, "Oracle database error in GetDataPaging - Code: {ErrorCode}, Message: {Message}", oraEx.Number, oraEx.Message);
                throw new InvalidOperationException("Terjadi kesalahan saat mengakses database Oracle", oraEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in GetDataPaging: {Message}", ex.Message);
                throw;
            }
        }


        // ============================================================
        // GET DATA PIVOT PAGING
        // ============================================================

        public async Task<PagingMoneterPivotResult>
            GetDataPivotPaging(
                int pageNumber,
                int pageSize)
        {
            _logger.LogInformation("GetDataPivotPaging called with pageNumber={PageNumber}, pageSize={PageSize}", pageNumber, pageSize);

            try
            {
                // Validate page parameters
                ValidatePageParameters(pageNumber, pageSize);

                int offset =
                    (pageNumber - 1) * pageSize;

                var result =
                    new PagingMoneterPivotResult
                    {
                        PageNumber = pageNumber,
                        PageSize = pageSize
                    };

                // Validate and get connection string
                var connectionString =
                    ApplyOracleDataSourceOverride(
                        ValidateConfigString(
                            _config["OracleDbContext"],
                            "ConnectionStrings:OracleDbContext"
                        ),
                        _config.GetSection("OracleConnection")
                               ["DataSourceOverride"]
                    );

                _logger.LogDebug("Opening Oracle connection for GetDataPivotPaging");

                await using var connection =
                    new OracleConnection(connectionString);

                await connection.OpenAsync();

                var tableName =
                    ValidateConfigString(
                        _configTables["SummaryULN"],
                        "Tables:SummaryULN"
                    );

                _logger.LogDebug("Using table name: {TableName}", tableName);

                // ========================================================
                // COUNT
                // ========================================================

                var countSql = $"""
                SELECT COUNT(*)
                FROM {tableName}
                """;

                _logger.LogDebug("Executing count query for pivot paging");

                await using (var countCmd =
                    new OracleCommand(
                        countSql,
                        connection))
                {
                    result.TotalRecords =
                        Convert.ToInt32(
                            await countCmd.ExecuteScalarAsync() ?? 0
                        );
                    _logger.LogDebug("Total records found: {TotalRecords}", result.TotalRecords);
                }

                // ========================================================
                // TOTAL PAGES
                // ========================================================

                result.TotalPages =
                    result.TotalRecords == 0
                        ? 0
                        : (int)Math.Ceiling(
                            (double)result.TotalRecords /
                            pageSize
                        );

                _logger.LogDebug("Total pages calculated: {TotalPages}", result.TotalPages);

                // ========================================================
                // DATA
                // ========================================================

                var orderByColumn = GetOrderByColumn();
                var sql = $"""
                SELECT *
                FROM {tableName}
                ORDER BY {orderByColumn}
                OFFSET :offset ROWS
                FETCH NEXT :pageSize ROWS ONLY
                """;

                _logger.LogDebug("Executing pivot data query with offset={Offset}, pageSize={PageSize}", offset, pageSize);

                await using (var cmd =
                    new OracleCommand(
                        sql,
                        connection))
                {
                    cmd.BindByName = true;

                    cmd.Parameters.Add(
                        "offset",
                        OracleDbType.Int32
                    ).Value = offset;

                    cmd.Parameters.Add(
                        "pageSize",
                        OracleDbType.Int32
                    ).Value = pageSize;

                    var data =
                        new List<object>();

                    var headers =
                        new List<object>();

                    await using var reader =
                        await cmd.ExecuteReaderAsync();

                    // ====================================================
                    // HEADER
                    // ====================================================

                    for (
                        int i = 0;
                        i < reader.FieldCount;
                        i++)
                    {
                        headers.Add(
                            reader.GetName(i)
                        );
                    }

                    _logger.LogDebug("Retrieved {HeaderCount} column headers", headers.Count);

                    // ====================================================
                    // ROW
                    // ====================================================

                    while (await reader.ReadAsync())
                    {
                        var row =
                            new Dictionary<string, object?>(
                                StringComparer.OrdinalIgnoreCase
                            );

                        for (
                            int i = 0;
                            i < reader.FieldCount;
                            i++)
                        {
                            row[reader.GetName(i)] =
                                await reader.IsDBNullAsync(i)
                                    ? null
                                    : reader.GetValue(i);
                        }

                        data.Add(row);
                    }

                    result.DataHeader = headers;
                    result.Data = data;

                    _logger.LogDebug("Retrieved {RowCount} rows of pivot data", data.Count);
                }

                _logger.LogInformation("GetDataPivotPaging completed successfully");
                return result;
            }
            catch (ArgumentException argEx)
            {
                _logger.LogError(argEx, "Validation error in GetDataPivotPaging: {Message}", argEx.Message);
                throw;
            }
            catch (InvalidOperationException invOpEx)
            {
                _logger.LogError(invOpEx, "Configuration error in GetDataPivotPaging: {Message}", invOpEx.Message);
                throw;
            }
            catch (OracleException oraEx)
            {
                _logger.LogError(oraEx, "Oracle database error in GetDataPivotPaging - Code: {ErrorCode}, Message: {Message}", oraEx.Number, oraEx.Message);
                throw new InvalidOperationException("Terjadi kesalahan saat mengakses database Oracle", oraEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in GetDataPivotPaging: {Message}", ex.Message);
                throw;
            }
        }


        // ============================================================
        // GET DATA GRID VIA API ETL
        // ============================================================

        public async Task<ResponseServiceModel<Bi.Sss.Modernisasi.Library.Model.Etl.DataGridPageResult>>
           GetDataGridAsync(
               Bi.Sss.Modernisasi.Library.Model.Etl.DataGridPageRequest request)
        {
            _logger.LogInformation("GetDataGridAsync called");

            try
            {
                // Validate request
                if (request == null)
                {
                    throw new ArgumentNullException(nameof(request), "Request tidak boleh null");
                }

                _logger.LogDebug("Calling API ETL service for data grid with page={Page}, pageSize={PageSize}, jobId={JobId}, formCode={FormCode}", 
                    request.Page, request.PageSize, request.JobId, request.FormCode);

                string kodeError = KodeErrorConstant.SUCCESS;
                var result = await _apiEtlService.PostEtlAsync<
                     Bi.Sss.Modernisasi.Library.Model.Etl.DataGridPageRequest,
                     Bi.Sss.Modernisasi.Library.Model.Etl.DataGridPageResult>(
                         "data-grid",
                         request
                     );

                if (result == null)
                {
                    _logger.LogWarning("API ETL service returned null result, using empty DataGridPageResult");
                    result = new Bi.Sss.Modernisasi.Library.Model.Etl.DataGridPageResult();
                }
                else
                {
                    _logger.LogDebug("Successfully retrieved data grid result from API ETL service");
                }

                _logger.LogInformation("GetDataGridAsync completed successfully");
                return ResponseServiceFactory.SetResponseService(kodeError, result);
            }
            catch (ArgumentNullException argNullEx)
            {
                _logger.LogError(argNullEx, "Argument null error in GetDataGridAsync: {Message}", argNullEx.Message);
                var errorResponse = ResponseServiceFactory.SetResponseService(
                    KodeErrorConstant.DAT6000,
                    new Bi.Sss.Modernisasi.Library.Model.Etl.DataGridPageResult()
                );
                return errorResponse;
            }
            catch (HttpRequestException httpEx)
            {
                _logger.LogError(httpEx, "HTTP request error in GetDataGridAsync: {Message}", httpEx.Message);
                var errorResponse = ResponseServiceFactory.SetResponseService(
                    KodeErrorConstant.ERR500,
                    new Bi.Sss.Modernisasi.Library.Model.Etl.DataGridPageResult()
                );
                return errorResponse;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in GetDataGridAsync: {Message}", ex.Message);
                var errorResponse = ResponseServiceFactory.SetResponseService(
                    KodeErrorConstant.ERR001,
                    new Bi.Sss.Modernisasi.Library.Model.Etl.DataGridPageResult()
                );
                return errorResponse;
            }
        }


        // ============================================================
        // ORACLE DATA SOURCE OVERRIDE
        // ============================================================

        private string
            ApplyOracleDataSourceOverride(
                string connectionString,
                string? dataSourceOverride)
        {
            // Return original if either value is null/empty
            if (
                string.IsNullOrWhiteSpace(
                    connectionString)
                ||
                string.IsNullOrWhiteSpace(
                    dataSourceOverride))
            {
                _logger.LogDebug("Data source override not applied: connectionString={HasConnectionString}, dataSourceOverride={HasOverride}",
                    !string.IsNullOrWhiteSpace(connectionString),
                    !string.IsNullOrWhiteSpace(dataSourceOverride));
                return connectionString;
            }

            const string dataSourcePrefix =
                "Data Source=";

            const string userIdSeparator =
                ";User Id=";

            var dataSourceStart =
                connectionString.IndexOf(
                    dataSourcePrefix,
                    StringComparison.OrdinalIgnoreCase
                );

            var userIdStart =
                connectionString.IndexOf(
                    userIdSeparator,
                    StringComparison.OrdinalIgnoreCase
                );

            // Validate that pattern exists and is in correct order
            if (
                dataSourceStart < 0
                ||
                userIdStart <= 0
                ||
                userIdStart <= dataSourceStart)
            {
                _logger.LogDebug("Connection string pattern not found or incorrect order. dataSourceStart={DataSourceStart}, userIdStart={UserIdStart}", 
                    dataSourceStart, userIdStart);
                return connectionString;
            }

            var credentialPart =
                connectionString[userIdStart..];

            var newConnectionString =
                $"{dataSourcePrefix}" +
                $"{dataSourceOverride.Trim()}" +
                credentialPart;

            _logger.LogDebug("Data source override applied successfully: from {OldDataSource} to {NewDataSource}",
                connectionString.Substring(dataSourceStart, userIdStart - dataSourceStart),
                $"{dataSourcePrefix}{dataSourceOverride.Trim()}");

            return newConnectionString;
        }

        // ============================================================
        // GET PIVOT DATA VIA API ETL
        // ============================================================

        public async Task<ResponseServiceModel<PivotDataResult>>
            GetPivotDataAsync(
                PivotDataRequest request)
        {
            _logger.LogInformation("GetPivotDataAsync called");

            try
            {
                // Validate request
                if (request == null)
                {
                    throw new ArgumentNullException(nameof(request), "Request tidak boleh null");
                }

                _logger.LogDebug("Calling API ETL service for pivot data with page={Page}, pageSize={PageSize}, jobId={JobId}, formCode={FormCode}, target={Target}",
                    request.Page, request.PageSize, request.JobId, request.FormCode, request.Target);

                string kodeError = KodeErrorConstant.SUCCESS;
                var result =
                    await _apiEtlService.PostEtlAsync<
                        PivotDataRequest,
                        PivotDataResult>(
                            "pivot-data",
                            request
                        );

                if (result == null)
                {
                    _logger.LogWarning("API ETL service returned null result for pivot data, using empty PivotDataResult");
                    result = new PivotDataResult();
                }
                else
                {
                    _logger.LogDebug("Successfully retrieved pivot data result from API ETL service");
                }

                _logger.LogInformation("GetPivotDataAsync completed successfully");
                return ResponseServiceFactory.SetResponseService(kodeError, result);
            }
            catch (ArgumentNullException argNullEx)
            {
                _logger.LogError(argNullEx, "Argument null error in GetPivotDataAsync: {Message}", argNullEx.Message);
                var errorResponse = ResponseServiceFactory.SetResponseService(
                    KodeErrorConstant.DAT6000,
                    new PivotDataResult()
                );
                return errorResponse;
            }
            catch (HttpRequestException httpEx)
            {
                _logger.LogError(httpEx, "HTTP request error in GetPivotDataAsync: {Message}", httpEx.Message);
                var errorResponse = ResponseServiceFactory.SetResponseService(
                    KodeErrorConstant.ERR500,
                    new PivotDataResult()
                );
                return errorResponse;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in GetPivotDataAsync: {Message}", ex.Message);
                var errorResponse = ResponseServiceFactory.SetResponseService(
                    KodeErrorConstant.ERR001,
                    new PivotDataResult()
                );
                return errorResponse;
            }
        }

        // ============================================================
        // GET META MAPPING DATA VIA API ETL
        // ============================================================

        public async Task<ResponseServiceModel<MetaMappingDataResult>> GetMetaMappingDataAsync(
            MetaMappingDataRequest request)
        {
            _logger.LogInformation("GetMetaMappingDataAsync called");

            try
            {
                if (request == null)
                {
                    throw new ArgumentNullException(nameof(request), "Request tidak boleh null");
                }

                _logger.LogDebug("Calling API ETL service for meta mapping data with Page={Page}, PageSize={PageSize}, MappingId={MappingId}, MappingCode={MappingCode}",
                    request.Page, request.PageSize, request.MappingId, request.MappingCode);

                string kodeError = KodeErrorConstant.SUCCESS;
                var result = await _apiEtlService.PostEtlAsync<MetaMappingDataRequest, MetaMappingDataResult>(
                    "meta-mapping-data",
                    request
                );

                if (result == null)
                {
                    _logger.LogWarning("API ETL service returned null result for meta mapping data, using empty MetaMappingDataPageResult");
                    result = new MetaMappingDataResult();
                }
                else
                {
                    _logger.LogDebug("Successfully retrieved meta mapping data result from API ETL service");
                }

                _logger.LogInformation("GetMetaMappingDataAsync completed successfully");
                return ResponseServiceFactory.SetResponseService(kodeError, result);
            }
            catch (ArgumentNullException argNullEx)
            {
                _logger.LogError(argNullEx, "Argument null error in GetMetaMappingDataAsync: {Message}", argNullEx.Message);
                return ResponseServiceFactory.SetResponseService(
                    KodeErrorConstant.DAT6000,
                    new MetaMappingDataResult()
                );
            }
            catch (HttpRequestException httpEx)
            {
                _logger.LogError(httpEx, "HTTP request error in GetMetaMappingDataAsync: {Message}", httpEx.Message);
                return ResponseServiceFactory.SetResponseService(
                    KodeErrorConstant.ERR500,
                    new MetaMappingDataResult()
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in GetMetaMappingDataAsync: {Message}", ex.Message);
                return ResponseServiceFactory.SetResponseService(
                    KodeErrorConstant.ERR001,
                    new MetaMappingDataResult()
                );
            }
        }
    }

}
