using System.Text.Json.Serialization;

namespace GenerativeAI.Types;

/// <summary>
/// Request-level prefix caching controls.
/// </summary>
/// <seealso href="https://ai.google.dev/api/generate-content#RequestCacheControl">See Official API Documentation</seealso>
public class RequestCacheControl
{
    /// <summary>
    /// Required. Request-level prefix caching mode. Omitting <c>cacheControl</c> applies the project or platform default.
    /// </summary>
    [JsonPropertyName("mode")]
    public RequestCacheControlMode? Mode { get; set; }
}

/// <summary>
/// Request-level prefix caching mode.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<RequestCacheControlMode>))]
public enum RequestCacheControlMode
{
    /// <summary>
    /// Unspecified caching mode. Set <see cref="RequestCacheControl.Mode"/> explicitly when <c>cacheControl</c> is provided on the request.
    /// </summary>
    MODE_UNSPECIFIED = 0,

    /// <summary>
    /// Disables all cache writes for this request while still allowing cached-read lookups.
    /// </summary>
    OFF = 1
}
