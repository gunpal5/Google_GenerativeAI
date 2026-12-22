using System.Text.Json.Serialization;
using GenerativeAI.Types.Converters;

namespace GenerativeAI.Types;

/// <summary>Request-level prefix caching controls of an interaction. python-genai: <c>RequestCacheControl</c>.</summary>
public sealed class InteractionCacheControl
{
    /// <summary>
    /// Required. The prefix caching mode (see <see cref="InteractionCacheControlModes"/>).
    /// </summary>
    [JsonPropertyName("mode")]
    public string? Mode { get; set; }
}

/// <summary>Audio processing configuration of an interaction. python-genai: <c>AudioConfig</c>.</summary>
public sealed class InteractionAudioConfig
{
    /// <summary>The input audio stream(s). Defaults to a single 16 kHz PCM stream.</summary>
    [JsonPropertyName("input_stream")]
    public InteractionAudioInput? InputStream { get; set; }

    /// <summary>The voice activity detection mode (see <see cref="InteractionVadModes"/>).</summary>
    [JsonPropertyName("vad_mode")]
    public string? VadMode { get; set; }

    /// <summary>
    /// Sensitivity of start-of-speech detection (see <see cref="InteractionSpeechSensitivities"/>). The API rejects it
    /// in manual VAD mode.
    /// </summary>
    [JsonPropertyName("start_of_speech_sensitivity")]
    public string? StartOfSpeechSensitivity { get; set; }

    /// <summary>
    /// Sensitivity of end-of-speech detection (see <see cref="InteractionSpeechSensitivities"/>). Not used in manual
    /// VAD mode.
    /// </summary>
    [JsonPropertyName("end_of_speech_sensitivity")]
    public string? EndOfSpeechSensitivity { get; set; }

    /// <summary>
    /// Audio kept before the detected start of speech, in milliseconds, so leading speech isn't clipped. Not used in
    /// manual VAD mode.
    /// </summary>
    [JsonPropertyName("prefix_padding_ms")]
    public int? PrefixPaddingMs { get; set; }

    /// <summary>
    /// Silence required before the end of speech is committed, in milliseconds. Not used in manual VAD mode.
    /// </summary>
    [JsonPropertyName("silence_duration_ms")]
    public int? SilenceDurationMs { get; set; }

    /// <summary>Automatic standby during idle periods of a live interaction.</summary>
    [JsonPropertyName("standby_config")]
    public InteractionStandbyConfig? StandbyConfig { get; set; }
}

/// <summary>Definition of an input audio stream. python-genai: <c>AudioStream</c>.</summary>
public sealed class InteractionAudioStreamConfig
{
    /// <summary>The audio format (e.g. <c>audio/pcm</c>, <c>audio/l16</c>).</summary>
    [JsonPropertyName("mime_type")]
    public string? MimeType { get; set; }
}

/// <summary>
/// The <c>input_stream</c> of an <see cref="InteractionAudioConfig"/>: a string, one stream or a list of streams.
/// </summary>
[JsonConverter(typeof(InteractionAudioInputConverter))]
public sealed class InteractionAudioInput
{
    /// <summary>Creates the string form.</summary>
    /// <param name="value">The value.</param>
    public InteractionAudioInput(string value)
    {
        Value = value;
    }

    /// <summary>Creates the single-stream form.</summary>
    /// <param name="stream">The stream.</param>
    public InteractionAudioInput(InteractionAudioStreamConfig stream)
    {
        Stream = stream;
    }

    /// <summary>Creates the multi-stream form.</summary>
    /// <param name="streams">The streams.</param>
    public InteractionAudioInput(IEnumerable<InteractionAudioStreamConfig> streams)
    {
        Streams = streams?.ToList() ?? throw new ArgumentNullException(nameof(streams));
    }

    /// <summary>The value, when given as a string.</summary>
    public string? Value { get; }

    /// <summary>The stream, when given as an object.</summary>
    public InteractionAudioStreamConfig? Stream { get; }

    /// <summary>The streams, when given as a list.</summary>
    public IReadOnlyList<InteractionAudioStreamConfig>? Streams { get; }

    /// <summary>Converts a string.</summary>
    /// <param name="value">The value.</param>
    public static implicit operator InteractionAudioInput(string value) => new(value);

    /// <summary>Converts a single stream.</summary>
    /// <param name="stream">The stream.</param>
    public static implicit operator InteractionAudioInput(InteractionAudioStreamConfig stream) => new(stream);

    /// <summary>Creates the string form.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The input stream.</returns>
    public static InteractionAudioInput FromString(string value) => new(value);

    /// <summary>Creates the single-stream form.</summary>
    /// <param name="stream">The stream.</param>
    /// <returns>The input stream.</returns>
    public static InteractionAudioInput FromInteractionAudioStreamConfig(InteractionAudioStreamConfig stream) => new(stream);
}

/// <summary>
/// Automatic standby during idle periods of a live interaction. python-genai: <c>StandbyConfig</c>.
/// </summary>
public sealed class InteractionStandbyConfig
{
    /// <summary>Required. Seconds of inactivity before the interaction enters standby, from 5 to 60.</summary>
    [JsonPropertyName("idle_timeout_seconds")]
    public int? IdleTimeoutSeconds { get; set; }
}

/// <summary>Model proactivity in live interactions. python-genai: <c>ProactivityConfig</c>.</summary>
public sealed class InteractionProactivityConfig
{
    /// <summary>When enabled, the model can decline to respond to the last prompt.</summary>
    [JsonPropertyName("proactive_audio")]
    public bool? ProactiveAudio { get; set; }

    /// <summary>When enabled, the model can respond to video input on its own initiative.</summary>
    [JsonPropertyName("proactive_video")]
    public bool? ProactiveVideo { get; set; }
}

/// <summary>Known values of <see cref="InteractionCacheControl.Mode"/>.</summary>
public static class InteractionCacheControlModes
{
    /// <summary>Turns off prefix caching for the request.</summary>
    public const string Off = "off";
}

/// <summary>Known values of <see cref="InteractionAudioConfig.VadMode"/>.</summary>
public static class InteractionVadModes
{
    /// <summary>The server detects speech.</summary>
    public const string Auto = "auto";

    /// <summary>
    /// The client marks speech with <see cref="InteractionInputAudioActivityStartEvent"/> and
    /// <see cref="InteractionInputAudioActivityEndEvent"/>.
    /// </summary>
    public const string Manual = "manual";
}

/// <summary>Known speech detection sensitivities of <see cref="InteractionAudioConfig"/>.</summary>
public static class InteractionSpeechSensitivities
{
    /// <summary>High sensitivity.</summary>
    public const string High = "high";

    /// <summary>Low sensitivity.</summary>
    public const string Low = "low";
}

/// <summary>Known values of the <c>input_mode</c> of a model interaction.</summary>
public static class InteractionInputModes
{
    /// <summary><c>immediate</c>.</summary>
    public const string Immediate = "immediate";

    /// <summary><c>silent</c>.</summary>
    public const string Silent = "silent";
}

/// <summary>Known values of <see cref="InteractionInputEvent.Mode"/>.</summary>
public static class InteractionInputDeliveryModes
{
    /// <summary><c>queue</c>.</summary>
    public const string Queue = "queue";

    /// <summary><c>immediate</c>.</summary>
    public const string Immediate = "immediate";

    /// <summary><c>silent</c>.</summary>
    public const string Silent = "silent";
}

/// <summary>Known values of <see cref="InteractionTranscriptStartEvent.Source"/>.</summary>
public static class InteractionTranscriptSources
{
    /// <summary>The user is speaking.</summary>
    public const string User = "user";

    /// <summary>The model is speaking.</summary>
    public const string Model = "model";
}

/// <summary>Known values of <see cref="InteractionTranscriptDeltaEvent.TranscriptionType"/>.</summary>
public static class InteractionTranscriptionTypes
{
    /// <summary>A committed fragment.</summary>
    public const string Final = "final";

    /// <summary>An uncommitted hypothesis that may still change.</summary>
    public const string Interim = "interim";
}

/// <summary>
/// Known values of <see cref="InteractionMediaActiveEvent.Reason"/> and <see cref="InteractionMediaStandbyEvent.Reason"/>.
/// </summary>
public static class InteractionMediaStateReasons
{
    /// <summary>Active: speech was detected.</summary>
    public const string SpeechDetected = "speech_detected";

    /// <summary>Active: the client sent input.</summary>
    public const string ClientInput = "client_input";

    /// <summary>Active: the server produced output.</summary>
    public const string ServerOutput = "server_output";

    /// <summary>Standby: the idle timeout elapsed.</summary>
    public const string IdleTimeout = "idle_timeout";
}
