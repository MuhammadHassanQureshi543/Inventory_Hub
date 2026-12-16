using System.Net.Http.Json;
using System.Text.Json;
using Shared;

namespace ClientApp.Services;

public class ProductService(HttpClient http)
{
    private static readonly TimeSpan CacheLifetime = TimeSpan.FromMinutes(5);

    private Product[]? _cache;
    private DateTime _cachedAt;

    public async Task<Product[]> GetProductsAsync(bool forceRefresh = false)
    {
        if (!forceRefresh && _cache is not null && DateTime.UtcNow - _cachedAt < CacheLifetime)
        {
            return _cache;
        }

        try
        {
            _cache = await http.GetFromJsonAsync<Product[]>("api/productlist") ?? [];
            _cachedAt = DateTime.UtcNow;
            return _cache;
        }
        catch (HttpRequestException ex)
        {
            throw new ProductServiceException("The product server could not be reached.", ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new ProductServiceException("The request timed out.", ex);
        }
        catch (JsonException ex)
        {
            throw new ProductServiceException("The server returned data in an unexpected format.", ex);
        }
    }
}

public class ProductServiceException(string message, Exception inner) : Exception(message, inner);
