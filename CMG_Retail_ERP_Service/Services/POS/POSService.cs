using System.Net.Http.Headers;
using System.Net.Http.Json;
using CMG_Retail_ERP_Service.Enums;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Services.POS.Dto;
using Hangfire;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

namespace CMG_Retail_ERP_Service.Services.POS;

public class POSService(IConfiguration config, IBackgroundJobClient sync, IHttpClientFactory httpFactory, ITelegramService log, RetailErpContext ctx) : IPOSService
{
    const string LOGIN = "api/tokens";
    const string CREATE_ITEM = "api/v1/erp/add-single-item";
    const string CREATE_MULTI_ITEMS = "api/v1/erp/add-multiple-items";
    const string UPDATE_ITEM = "api/v1/erp/update-single-item";
    const string UPDATE_MULTI_ITEMS = "api/v1/erp/update-multiple-items";
    const string UPDATE_ITEMS_STATUS = "api/v1/erp/update-items-status";
    const string CREATE_ITEM_BATCH = "api/v1/erp/add-single-item-batch";
    const string CREATE_MULTI_ITEM_BATCHES = "api/v1/erp/add-multiple-items-batches";
    const string UPDATE_ITEM_BATCH = "api/v1/erp/update-single-item-batch";
    const string UPDATE_MULTI_ITEM_BATCHES = "api/v1/erp/update-multiple-items-batches";
    const string FILTER_ITEMS = "api/v1/erp/filter-items";
    const string FILTER_ITEM_BATCHES = "api/v1/erp/filter-item-batches";
    private readonly string? _username = config.GetSection("POS:Username").Value;
    private readonly string? _pwd = config.GetSection("POS:Password").Value;
    private readonly IConfiguration _config = config;
    private readonly IBackgroundJobClient _sync = sync;
    private readonly ITelegramService _log = log;
    public async Task<POSItemSyncDto?> CreateItem(POSItemSyncDto dto, string url, string tenant)
    {
        if (string.IsNullOrEmpty(url)) throw new Exception("Invalid POS URL!");
        string token = await Login(url, tenant);
        //using HttpClient http = new() { BaseAddress = new Uri(url) };
        var http = httpFactory.CreateClient("POS");
        http.BaseAddress = new Uri(url);
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        http.DefaultRequestHeaders.Add("Tenant", tenant);
        JsonContent content = JsonContent.Create(dto);
        using HttpResponseMessage res = await http.PostAsync(CREATE_ITEM, content);
        string resContent = await res.Content.ReadAsStringAsync();
        if (!res.IsSuccessStatusCode) throw new Exception($"Failed to add new item to POS with status {res.StatusCode}" + resContent);
        POSItemSyncDto data = JsonConvert.DeserializeObject<POSItemSyncDto>(resContent)!;
        var itemStore = await ctx.ItemStoreMaps.Include(m => m.Store).Include(m => m.Item).FirstOrDefaultAsync(m => m.Item.ItemCode == dto.SkuCode && m.Store.StoreCode == tenant && !m.IsSyncPos);
        if (itemStore is null) return data;
        itemStore.IsSyncPos = true;
        await ctx.SaveChangesAsync();
        return data;
    }

    public async Task<POSItemBatchSyncDto?> CreateItemBatch(POSItemBatchSyncDto dto, string url, string tenant)
    {
        if (string.IsNullOrEmpty(url)) throw new Exception("Invalid POS URL!");
        string token = await Login(url, tenant);
        //using HttpClient http = new() { BaseAddress = new Uri(url) };
        var http = httpFactory.CreateClient("POS");
        http.BaseAddress = new Uri(url);
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        http.DefaultRequestHeaders.Add("Tenant", tenant);
        JsonContent content = JsonContent.Create(dto);
        using HttpResponseMessage res = await http.PostAsync(CREATE_ITEM_BATCH, content);
        if (!res.IsSuccessStatusCode) throw new Exception($"Failed to add new item batch to POS with status {res.StatusCode}");
        string resContent = await res.Content.ReadAsStringAsync();
        POSItemBatchSyncDto data = JsonConvert.DeserializeObject<POSItemBatchSyncDto>(resContent)!;
        return data;
    }

    public async Task<POSMultipleDataCreationResponseDto?> CreateMultipleItemBatches(POSMultipleDataRequestDto<POSItemBatchSyncDto> dto, string url, string tenant)
    {
        if (string.IsNullOrEmpty(url)) throw new Exception("Invalid POS URL!");
        string token = await Login(url, tenant);
        //using HttpClient http = new() { BaseAddress = new Uri(url) };
        var http = httpFactory.CreateClient("POS");
        http.BaseAddress = new Uri(url);
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        http.DefaultRequestHeaders.Add("Tenant", tenant);
        JsonContent content = JsonContent.Create(dto);
        using HttpResponseMessage res = await http.PostAsync(CREATE_MULTI_ITEM_BATCHES, content);
        if (!res.IsSuccessStatusCode) throw new Exception($"Failed to add new multiple item batches to POS with status {res.StatusCode}");
        string resContent = await res.Content.ReadAsStringAsync();
        POSMultipleDataCreationResponseDto data = JsonConvert.DeserializeObject<POSMultipleDataCreationResponseDto>(resContent)!;
        return data;
    }

    public async Task<POSMultipleDataCreationResponseDto?> CreateMultipleItems(POSMultipleDataRequestDto<POSItemSyncDto> dto, string url, string tenant)
    {
        if (string.IsNullOrEmpty(url)) throw new Exception("Invalid POS URL!");
        string token = await Login(url, tenant);
        //using HttpClient http = new() { BaseAddress = new Uri(url) };
        var http = httpFactory.CreateClient("POS");
        http.BaseAddress = new Uri(url);
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        http.DefaultRequestHeaders.Add("Tenant", tenant);
        JsonContent content = JsonContent.Create(dto);
        using HttpResponseMessage res = await http.PostAsync(CREATE_MULTI_ITEMS, content);
        if (!res.IsSuccessStatusCode) throw new Exception($"Failed to add new multiple items to POS with status {res.StatusCode}");
        string resContent = await res.Content.ReadAsStringAsync();
        POSMultipleDataCreationResponseDto data = JsonConvert.DeserializeObject<POSMultipleDataCreationResponseDto>(resContent)!;
        var codes = dto.Data.Select(d => d.SkuCode).ToArray();
        var itemStores = await ctx.ItemStoreMaps.Include(m => m.Store).Include(m => m.Item).Where(m => codes.Contains(m.Item.ItemCode) && m.Store.StoreCode == tenant && !m.IsSyncPos).ToArrayAsync();
        if (itemStores.Length < 1) return data;
        for (int i = 0; i < itemStores.Length; i++) itemStores[i].IsSyncPos = true;
        await ctx.SaveChangesAsync();
        return data;
    }

    public async Task<POSFilterResponseDto<POSItemBatchSyncDto>?> FilterItemBatches(POSITemBatchesFilterRequestDto dto, string url, string tenant)
    {
        if (string.IsNullOrEmpty(url)) throw new Exception("Invalid POS URL!");
        string token = await Login(url, tenant);
        //using HttpClient http = new() { BaseAddress = new Uri(url) };
        var http = httpFactory.CreateClient("POS");
        http.BaseAddress = new Uri(url);
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        http.DefaultRequestHeaders.Add("Tenant", tenant);
        JsonContent content = JsonContent.Create(dto);
        using HttpResponseMessage res = await http.PostAsync(FILTER_ITEM_BATCHES, content);
        if (!res.IsSuccessStatusCode) throw new Exception($"Failed to filter item batches from POS with status {res.StatusCode}");
        string resContent = await res.Content.ReadAsStringAsync();
        POSFilterResponseDto<POSItemBatchSyncDto> data = JsonConvert.DeserializeObject<POSFilterResponseDto<POSItemBatchSyncDto>>(resContent)!;
        return data;
    }

    public async Task<POSFilterResponseDto<POSItemSyncDto>?> FilterItems(POSItemsFilterRequestDto dto, string url, string tenant)
    {
        if (string.IsNullOrEmpty(url)) throw new Exception("Invalid POS URL!");
        string token = await Login(url, tenant);
        //using HttpClient http = new() { BaseAddress = new Uri(url) };
        var http = httpFactory.CreateClient("POS");
        http.BaseAddress = new Uri(url);
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        http.DefaultRequestHeaders.Add("Tenant", tenant);
        JsonContent content = JsonContent.Create(dto);
        using HttpResponseMessage res = await http.PostAsync(FILTER_ITEMS, content);
        if (!res.IsSuccessStatusCode) throw new Exception($"Failed to filter items from POS with status {res.StatusCode}");
        string resContent = await res.Content.ReadAsStringAsync();
        POSFilterResponseDto<POSItemSyncDto> data = JsonConvert.DeserializeObject<POSFilterResponseDto<POSItemSyncDto>>(resContent)!;
        return data;
    }

    public async Task<string> Login(string url, string tenant)
    {
        if (string.IsNullOrEmpty(_username) || string.IsNullOrEmpty(_pwd)) throw new Exception("Invalid POS settings!");
        if (string.IsNullOrEmpty(url)) throw new Exception("Invalid POS URL!");
        //using HttpClient http = new() { BaseAddress = new Uri(url) };
        var http = httpFactory.CreateClient("POS");
        http.BaseAddress = new Uri(url);
        http.DefaultRequestHeaders.Add("Tenant", tenant);
        JsonContent content = JsonContent.Create(new POSLoginRequestDto
        {
            Username = _username,
            Password = _pwd
        });
        using HttpResponseMessage res = await http.PostAsync(LOGIN, content);
        if (!res.IsSuccessStatusCode) throw new Exception($"Failed to login to POS with status {res.StatusCode}");
        string resContent = await res.Content.ReadAsStringAsync();
        POSLoginResponseDto data = JsonConvert.DeserializeObject<POSLoginResponseDto>(resContent)!;
        return data.Token;
    }

    public POSItemSyncDto TestItem(POSItemSyncDto dto, string url, string tenant)
    {
        //throw new Exception("Error Test");
        Console.WriteLine($"URL: {url}");
        Console.WriteLine($"Tenant: {tenant}");
        Console.WriteLine($"Barcode: {dto.Barcode}");
        return dto;
    }

    public async Task<POSItemSyncDto?> UpdateItem(POSItemSyncDto dto, string url, string tenant)
    {
        if (string.IsNullOrEmpty(url)) throw new Exception("Invalid POS URL!");
        string token = await Login(url, tenant);
        //using HttpClient http = new() { BaseAddress = new Uri(url) };
        var http = httpFactory.CreateClient("POS");
        http.BaseAddress = new Uri(url);
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        http.DefaultRequestHeaders.Add("Tenant", tenant);
        JsonContent content = JsonContent.Create(dto);
        using HttpResponseMessage res = await http.PostAsync(UPDATE_ITEM, content);
        if (!res.IsSuccessStatusCode) throw new Exception($"Failed to update item to POS with status {res.StatusCode}");
        string resContent = await res.Content.ReadAsStringAsync();
        POSItemSyncDto data = JsonConvert.DeserializeObject<POSItemSyncDto>(resContent)!;
        var itemStore = await ctx.ItemStoreMaps.Include(m => m.Store).Include(m => m.Item).FirstOrDefaultAsync(m => m.Item.ItemCode == dto.SkuCode && m.Store.StoreCode == tenant && !m.IsSyncPos);
        if (itemStore is null) return data;
        itemStore.IsSyncPos = true;
        await ctx.SaveChangesAsync();
        return data;
    }

    public async Task<POSItemBatchSyncDto?> UpdateItemBatch(POSItemBatchSyncDto dto, string url, string tenant)
    {
        if (string.IsNullOrEmpty(url)) throw new Exception("Invalid POS URL!");
        string token = await Login(url, tenant);
        //using HttpClient http = new() { BaseAddress = new Uri(url) };
        var http = httpFactory.CreateClient("POS");
        http.BaseAddress = new Uri(url);
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        http.DefaultRequestHeaders.Add("Tenant", tenant);
        JsonContent content = JsonContent.Create(dto);
        using HttpResponseMessage res = await http.PostAsync(UPDATE_ITEM_BATCH, content);
        if (!res.IsSuccessStatusCode) throw new Exception($"Failed to update item batch to POS with status {res.StatusCode}");
        string resContent = await res.Content.ReadAsStringAsync();
        POSItemBatchSyncDto data = JsonConvert.DeserializeObject<POSItemBatchSyncDto>(resContent)!;
        return data;
    }

    public async Task<POSMultipleDataUpdateResponseDto?> UpdateMultipleItemBatches(POSMultipleDataRequestDto<POSItemBatchSyncDto> dto, string url, string tenant)
    {
        if (string.IsNullOrEmpty(url)) throw new Exception("Invalid POS URL!");
        string token = await Login(url, tenant);
        //using HttpClient http = new() { BaseAddress = new Uri(url) };
        var http = httpFactory.CreateClient("POS");
        http.BaseAddress = new Uri(url);
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        http.DefaultRequestHeaders.Add("Tenant", tenant);
        JsonContent content = JsonContent.Create(dto);
        using HttpResponseMessage res = await http.PostAsync(UPDATE_MULTI_ITEM_BATCHES, content);
        if (!res.IsSuccessStatusCode) throw new Exception($"Failed to update multiple item batches to POS with status {res.StatusCode}");
        string resContent = await res.Content.ReadAsStringAsync();
        POSMultipleDataUpdateResponseDto data = JsonConvert.DeserializeObject<POSMultipleDataUpdateResponseDto>(resContent)!;
        return data;
    }

    public async Task<POSMultipleDataUpdateResponseDto?> UpdateMultipleItems(POSMultipleDataRequestDto<POSItemSyncDto> dto, string url, string tenant)
    {
        if (string.IsNullOrEmpty(url)) throw new Exception("Invalid POS URL!");
        string token = await Login(url, tenant);
        //using HttpClient http = new() { BaseAddress = new Uri(url) };
        var http = httpFactory.CreateClient("POS");
        http.BaseAddress = new Uri(url);
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        http.DefaultRequestHeaders.Add("Tenant", tenant);
        JsonContent content = JsonContent.Create(dto);
        using HttpResponseMessage res = await http.PostAsync(UPDATE_MULTI_ITEMS, content);
        if (!res.IsSuccessStatusCode) throw new Exception($"Failed to update multiple item batches to POS with status {res.StatusCode}");
        string resContent = await res.Content.ReadAsStringAsync();
        POSMultipleDataUpdateResponseDto data = JsonConvert.DeserializeObject<POSMultipleDataUpdateResponseDto>(resContent)!;
        var codes = dto.Data.Select(d => d.SkuCode).ToArray();
        var itemStores = await ctx.ItemStoreMaps.Include(m => m.Store).Include(m => m.Item).Where(m => codes.Contains(m.Item.ItemCode) && m.Store.StoreCode == tenant && !m.IsSyncPos).ToArrayAsync();
        if (itemStores.Length < 1) return data;
        for (int i = 0; i < itemStores.Length; i++) itemStores[i].IsSyncPos = true;
        await ctx.SaveChangesAsync();
        return data;
    }

    async Task IPOSService.Sync<T>(POSSyncActions action, T data, string[]? tenants)
    {
        var originGroups = _config.GetSection("POS:ApiGroups").GetChildren().Select(c => new
        {
            enabled = c.GetValue<bool>("Enabled"),
            name = c.Key,
            url = c.GetValue<string>("Url") ?? "",
            tenants = c.GetValue<string>("Tenants")?.Split(",").Select(t => t.Trim()).ToArray() ?? [],
        }).ToArray();
        if (originGroups.Length < 1) throw new Exception("Invalid POS settings!");
        POSApiGroup[] groups = [.. originGroups.Where(c => c.enabled && c.tenants.Length > 0 && (tenants is null || tenants.Length < 1 || c.tenants.Any(tn => tenants.Any(t => t.Equals(tn, StringComparison.OrdinalIgnoreCase)))) && !string.IsNullOrEmpty(c.url)).Select(c => new POSApiGroup
            {
                Name = c.name,
                Url = c.url,
                Tenants = tenants is null || tenants.Length < 1 ? c.tenants : [.. c.tenants.Where(tn => tenants.Any(t => t.Equals(tn, StringComparison.OrdinalIgnoreCase)))],
            })];
        if (tenants is not null && tenants.Length > 0 && groups.Length < 1) throw new Exception("Invalid POS tenants!");
        foreach (var g in groups)
        {
            foreach (var tn in g.Tenants)
            {
                try
                {
                    string qName = $"{g.Name}-{tn}".ToLower();
                    Func<Task>? act = action switch
                    {
                        POSSyncActions.CreateItem => async () =>
                        {
                            POSItemSyncDto itm = (data as POSItemSyncDto)!;
                            //_sync.Enqueue(qName, () => CreateItem(itm, g.Url, tn));
                            await CreateItem(itm, g.Url, tn);
                        }
                        ,
                        POSSyncActions.Test => async () =>
                        {
                            POSItemSyncDto itm = (data as POSItemSyncDto)!;
                            //_sync.Enqueue(qName, () => TestItem(itm, g.Url, tn));
                            TestItem(itm, g.Url, tn);
                        }
                        ,
                        POSSyncActions.UpdateItem => async () =>
                        {
                            POSItemSyncDto itm = (data as POSItemSyncDto)!;
                            //_sync.Enqueue(qName, () => UpdateItem(itm, g.Url, tn));
                            await UpdateItem(itm, g.Url, tn);
                        }
                        ,
                        POSSyncActions.CreateMultiItems => async () =>
                        {
                            POSMultipleDataRequestDto<POSItemSyncDto> itms = (data as POSMultipleDataRequestDto<POSItemSyncDto>)!;
                            //_sync.Enqueue(qName, () => CreateMultipleItems(itms, g.Url, tn));
                            await CreateMultipleItems(itms, g.Url, tn);
                        }
                        ,
                        POSSyncActions.UpdateMultiItems => async () =>
                        {
                            POSMultipleDataRequestDto<POSItemSyncDto> itms = (data as POSMultipleDataRequestDto<POSItemSyncDto>)!;
                            await UpdateMultipleItems(itms, g.Url, tn);
                        }
                        ,
                        POSSyncActions.CreateItemBatch => async () =>
                        {
                            POSItemBatchSyncDto batch = (data as POSItemBatchSyncDto)!;
                            await CreateItemBatch(batch, g.Url, tn);
                        }
                        ,
                        POSSyncActions.UpdateItemBatch => async () =>
                        {
                            POSItemBatchSyncDto batch = (data as POSItemBatchSyncDto)!;
                            await UpdateItemBatch(batch, g.Url, tn);
                        }
                        ,
                        POSSyncActions.CreateMultiItemBatches => async () =>
                        {
                            POSMultipleDataRequestDto<POSItemBatchSyncDto> batches = (data as POSMultipleDataRequestDto<POSItemBatchSyncDto>)!;
                            await CreateMultipleItemBatches(batches, g.Url, tn);
                        }
                        ,
                        POSSyncActions.UpdateMultiItemBatches => async () =>
                        {
                            POSMultipleDataRequestDto<POSItemBatchSyncDto> batches = (data as POSMultipleDataRequestDto<POSItemBatchSyncDto>)!;
                            await UpdateMultipleItemBatches(batches, g.Url, tn);
                        }
                        ,
                        POSSyncActions.FilterItems => async () =>
                        {
                            POSItemsFilterRequestDto dto = (data as POSItemsFilterRequestDto)!;
                            await FilterItems(dto, g.Url, tn);
                        }
                        ,
                        POSSyncActions.FilterItemBatches => async () =>
                        {
                            POSITemBatchesFilterRequestDto dto = (data as POSITemBatchesFilterRequestDto)!;
                            await FilterItemBatches(dto, g.Url, tn);
                        }
                        ,
                        POSSyncActions.UpdateItemsStatus => async () =>
                        {
                            (string sku, string status)[] dto = (data as (string sku, string status)[])!;
                            await UpdateItemsStatus(dto, g.Url, tn);
                        }
                        ,
                        _ => null
                    };
                    if (act is not null) await act.Invoke();
                }
                catch (Exception e)
                {
                    await WriteError(e);
                }
            }
        }
    }

    public async Task Sync(POSSyncActions action, string[]? tenants = null)
    {
        var originGroups = _config.GetSection("POS:ApiGroups").GetChildren().Select(c => new
        {
            enabled = c.GetValue<bool>("Enabled"),
            name = c.Key,
            url = c.GetValue<string>("Url") ?? "",
            tenants = c.GetValue<string>("Tenants")?.Split(",").Select(t => t.Trim()).ToArray() ?? [],
        }).ToArray();
        if (originGroups.Length < 1) throw new Exception("Invalid POS settings!");
        POSApiGroup[] groups = [.. originGroups.Where(c => c.enabled && c.tenants.Length > 0 && (tenants is null || tenants.Length < 1 || c.tenants.Any(tn => tenants.Any(t => t.Equals(tn, StringComparison.OrdinalIgnoreCase)))) && !string.IsNullOrEmpty(c.url)).Select(c => new POSApiGroup
        {
            Name = c.name,
            Url = c.url,
            Tenants = tenants is null || tenants.Length < 1 ? c.tenants : [.. c.tenants.Where(tn => tenants.Any(t => t.Equals(tn, StringComparison.OrdinalIgnoreCase)))],
        })];
        if (tenants is not null && tenants.Length > 0 && groups.Length < 1) throw new Exception("Invalid POS tenants!");
        foreach (var g in groups)
        {
            foreach (var tn in g.Tenants)
            {
                try
                {
                    Func<Task>? act = action switch
                    {
                        //POSSyncActions.Login => () => _sync.Enqueue($"{g.Name}-{tn}".ToLower(), () => Login(g.Url, tn)),
                        POSSyncActions.Login => async () => await Login(g.Url, tn),
                        _ => null
                    };
                    if (act is not null) await act.Invoke();
                }
                catch (Exception e)
                {
                    await WriteError(e);
                }
            }
        }
    }

    public async Task<POSMultipleDataUpdateResponseDto?> UpdateItemsStatus((string sku, string status)[] input, string url, string tenant)
    {
        if (string.IsNullOrEmpty(url)) throw new Exception("Invalid POS URL!");
        string token = await Login(url, tenant);
        var http = httpFactory.CreateClient("POS");
        http.BaseAddress = new Uri(url);
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        http.DefaultRequestHeaders.Add("Tenant", tenant);
        var requestData = input.Select(d => new { d.sku, d.status }).ToArray();
        JsonContent content = JsonContent.Create(requestData);
        using HttpResponseMessage res = await http.PostAsync(UPDATE_ITEMS_STATUS, content);
        if (!res.IsSuccessStatusCode) throw new Exception($"Failed to update multiple item batches to POS with status {res.StatusCode}");
        string resContent = await res.Content.ReadAsStringAsync();
        POSMultipleDataUpdateResponseDto data = JsonConvert.DeserializeObject<POSMultipleDataUpdateResponseDto>(resContent)!;
        var codes = input.Select(d => d.sku).ToArray();
        var itemStores = await ctx.ItemStoreMaps.Include(m => m.Store).Include(m => m.Item).Where(m => codes.Contains(m.Item.ItemCode) && m.Store.StoreCode == tenant && !m.IsSyncPos).ToArrayAsync();
        if (itemStores.Length < 1) return data;
        for (int i = 0; i < itemStores.Length; i++) itemStores[i].IsSyncPos = true;
        await ctx.SaveChangesAsync();
        return data;
    }

    public async Task WriteError(Exception e)
    {
        if (_log is not null) await _log.SendMessageAsync($"Faild to add jobs to sync with exception: {e.Message}");
        string logDir = Path.Combine(AppContext.BaseDirectory, "logs");
        if (!Directory.Exists(logDir)) Directory.CreateDirectory(logDir);
        string logPath = Path.Combine(logDir, $"pos_sync_errors_{DateTime.Now:yyyyMMdd}.log");
        List<string> logLines = [];
        logLines.Add($"\n-----------------------------");
        if (!string.IsNullOrEmpty(e.StackTrace)) logLines.Add($"- location: {e.Source}");
        if (!string.IsNullOrEmpty(e.Message)) logLines.Add($"- message: {e.Message}");
        if (!string.IsNullOrEmpty(e.StackTrace)) logLines.Add($"- details: {e.StackTrace}");
        if (!string.IsNullOrEmpty(e.InnerException?.Source)) logLines.Add($"- inner location: {e.InnerException.Source}");
        if (!string.IsNullOrEmpty(e.InnerException?.Message)) logLines.Add($"- inner message: {e.InnerException.Message}");
        if (!string.IsNullOrEmpty(e.InnerException?.StackTrace)) logLines.Add($"- inner details: {e.InnerException.StackTrace}");
        if (logLines.Count <= 1) logLines.Add("no error details");
        logLines.Add("----------------------------\n");
        File.WriteAllLines(logPath, logLines);
    }
}
