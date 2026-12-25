using System.Net;
using System.Net.Sockets;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace GeoGuide.Cms.Web;

/// <summary>Limits how often one visitor can call the parts of the server that anyone can reach.</summary>
public static class RequestLimits
{
    /// <summary>Forms that check or create a password. Slows down guessing, and hashing is costly on a small server.</summary>
    public const string Account = "account";

    /// <summary>Listens sent by the app. The app keeps refused ones and sends them later.</summary>
    public const string Listens = "listens";

    /// <summary>No page uploads files. An action that needs more can use [RequestSizeLimit].</summary>
    public const long MaxBodyBytes = 1024 * 1024;

    public static void Configure(RateLimiterOptions options)
    {
        options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

        // People at one place can share an address, so the limits leave room for a group.
        options.AddPolicy(Account, context => HttpMethods.IsPost(context.Request.Method)
            ? RateLimitPartition.GetFixedWindowLimiter(ClientOf(context), _ => new()
            {
                PermitLimit = 20,
                Window = TimeSpan.FromMinutes(5)
            })
            : RateLimitPartition.GetNoLimiter(string.Empty));

        options.AddPolicy(Listens, context => RateLimitPartition.GetTokenBucketLimiter(ClientOf(context), _ => new()
        {
            TokenLimit = 120,
            TokensPerPeriod = 10,
            ReplenishmentPeriod = TimeSpan.FromSeconds(10)
        }));
    }

    private static string ClientOf(HttpContext context)
    {
        // Render is behind Cloudflare, which puts the visitor's address here. The connection only shows a proxy.
        if (!IPAddress.TryParse(context.Request.Headers["CF-Connecting-IP"], out var address))
        {
            address = context.Connection.RemoteIpAddress;
        }

        if (address is null)
        {
            return "unknown";
        }

        if (address.IsIPv4MappedToIPv6)
        {
            address = address.MapToIPv4();
        }

        // One IPv6 customer owns a whole /64 network.
        return address.AddressFamily == AddressFamily.InterNetworkV6
            ? Convert.ToHexString(address.GetAddressBytes().AsSpan(0, 8))
            : address.ToString();
    }
}
