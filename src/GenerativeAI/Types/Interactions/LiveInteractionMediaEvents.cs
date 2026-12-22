using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace GenerativeAI.Types;

// ---------------------------------------------------------------------------------------------------------------
// Client -> server events: audio and video streams, function results and configuration updates.
// ---------------------------------------------------------------------------------------------------------------

/// <summary>
/// An audio chunk of a continuous input stream (<c>input.audio.append</c>). python-genai: <c>AudioStreamAppend</c>.
/// </summary>
public sealed class InteractionInputAudioAppendEvent : InteractionClientEvent
{
    /// <summary>Initializes a new instance of the <see cref="InteractionInputAudioAppendEvent"/> class.</summary>
    public InteractionInputAudioAppendEvent() : base(InteractionClientEventTypes.InputAudioAppend)
    {
    }

    /// <summary>Base64-encoded audio data, in the format set by <see cref="InteractionAudioConfig.InputStream"/>.</summary>
    [JsonPropertyName("data")]
    public string? Data { get; set; }

    /// <summary>Creates an event from raw audio bytes.</summary>
    /// <param name="audio">The audio bytes.</param>
    /// <returns>The event.</returns>
    public static InteractionInputAudioAppendEvent FromBytes(byte[] audio) => new() { Data = Convert.ToBase64String(audio) };
}

/// <summary>
/// Signals an optional microphone pause or mute without ending the interaction (<c>input.audio.stop</c>). Later
/// <see cref="InteractionInputAudioAppendEvent"/>s resume streaming. It does not trigger a reply in manual VAD mode; use
/// <see cref="InteractionInputAudioActivityEndEvent"/> for that. python-genai: <c>AudioStreamStop</c>.
/// </summary>
public sealed class InteractionInputAudioStopEvent : InteractionClientEvent
{
    /// <summary>Initializes a new instance of the <see cref="InteractionInputAudioStopEvent"/> class.</summary>
    public InteractionInputAudioStopEvent() : base(InteractionClientEventTypes.InputAudioStop)
    {
    }
}

/// <summary>
/// Marks the start of user speech in manual VAD mode (<c>input.audio.activity_start</c>).
/// python-genai: <c>AudioActivityStart</c>.
/// </summary>
public sealed class InteractionInputAudioActivityStartEvent : InteractionClientEvent
{
    /// <summary>Initializes a new instance of the <see cref="InteractionInputAudioActivityStartEvent"/> class.</summary>
    public InteractionInputAudioActivityStartEvent() : base(InteractionClientEventTypes.InputAudioActivityStart)
    {
    }
}

/// <summary>
/// Marks the end of user speech in manual VAD mode (<c>input.audio.activity_end</c>).
/// python-genai: <c>AudioActivityEnd</c>.
/// </summary>
public sealed class InteractionInputAudioActivityEndEvent : InteractionClientEvent
{
    /// <summary>Initializes a new instance of the <see cref="InteractionInputAudioActivityEndEvent"/> class.</summary>
    public InteractionInputAudioActivityEndEvent() : base(InteractionClientEventTypes.InputAudioActivityEnd)
    {
    }
}

/// <summary>
/// A video or image frame of a continuous input stream (<c>input.video.append</c>).
/// python-genai: <c>VideoStreamAppend</c>.
/// </summary>
public sealed class InteractionInputVideoAppendEvent : InteractionClientEvent
{
    /// <summary>Initializes a new instance of the <see cref="InteractionInputVideoAppendEvent"/> class.</summary>
    public InteractionInputVideoAppendEvent() : base(InteractionClientEventTypes.InputVideoAppend)
    {
    }

    /// <summary>Base64-encoded video or image frame data.</summary>
    [JsonPropertyName("data")]
    public string? Data { get; set; }

    /// <summary>The MIME type of the frame (e.g. <c>image/jpeg</c>).</summary>
    [JsonPropertyName("mime_type")]
    public string? MimeType { get; set; }

    /// <summary>Stream identifier (e.g. <c>camera</c>, <c>screen</c>). Optional for a single stream.</summary>
    [JsonPropertyName("stream_id")]
    public string? StreamId { get; set; }

    /// <summary>Creates an event from raw frame bytes.</summary>
    /// <param name="frame">The frame bytes.</param>
    /// <param name="mimeType">The MIME type of the frame (e.g. <c>image/jpeg</c>).</param>
    /// <param name="streamId">The stream identifier, when several streams are sent.</param>
    /// <returns>The event.</returns>
    public static InteractionInputVideoAppendEvent FromBytes(byte[] frame, string mimeType, string? streamId = null) =>
        new() { Data = Convert.ToBase64String(frame), MimeType = mimeType, StreamId = streamId };
}

/// <summary>
/// The result of a client-side function call (<c>function_result</c>), sent in answer to an
/// <see cref="InteractionFunctionCallEvent"/>. python-genai: <c>FunctionResultEvent</c>.
/// </summary>
public sealed class InteractionFunctionResultEvent : InteractionClientEvent
{
    /// <summary>Initializes a new instance of the <see cref="InteractionFunctionResultEvent"/> class.</summary>
    public InteractionFunctionResultEvent() : base(InteractionClientEventTypes.FunctionResult)
    {
    }

    /// <summary>The <see cref="InteractionFunctionCallEvent.CallId"/> being answered.</summary>
    [JsonPropertyName("call_id")]
    public string? CallId { get; set; }

    /// <summary>The name of the function that was called.</summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>The result of the call (any JSON value).</summary>
    [JsonPropertyName("result")]
    public JsonNode? Result { get; set; }

    /// <summary>Whether the call resulted in an error.</summary>
    [JsonPropertyName("is_error")]
    public bool? IsError { get; set; }
}

/// <summary>
/// Updates the configuration of an ongoing live interaction (<c>interaction.update</c>).
/// python-genai: <c>InteractionConfigUpdate</c>.
/// </summary>
public sealed class InteractionConfigUpdateEvent : InteractionClientEvent
{
    /// <summary>Initializes a new instance of the <see cref="InteractionConfigUpdateEvent"/> class.</summary>
    public InteractionConfigUpdateEvent() : base(InteractionClientEventTypes.InteractionUpdate)
    {
    }

    /// <summary>
    /// The new system instruction. It replaces the current one completely; an empty string clears it and <c>null</c>
    /// leaves it unchanged.
    /// </summary>
    [JsonPropertyName("system_instruction")]
    public string? SystemInstruction { get; set; }

    /// <summary>
    /// The new tools. They replace the current ones; an empty list clears them and <c>null</c> leaves them unchanged.
    /// </summary>
    [JsonPropertyName("tools")]
    public List<InteractionTool>? Tools { get; set; }
}

// ---------------------------------------------------------------------------------------------------------------
// Server -> client events: audio output, transcripts, function calls and session state.
// ---------------------------------------------------------------------------------------------------------------

/// <summary>
/// A call to a client-side function (<c>function_call</c>). Answer it with an
/// <see cref="InteractionFunctionResultEvent"/>. python-genai: <c>FunctionInvocation</c>.
/// </summary>
public sealed class InteractionFunctionCallEvent : InteractionSseEvent
{
    /// <summary>Initializes a new instance of the <see cref="InteractionFunctionCallEvent"/> class.</summary>
    public InteractionFunctionCallEvent() : base(InteractionEventTypes.FunctionCall)
    {
    }

    /// <summary>The ID of this call, to be repeated in the result.</summary>
    [JsonPropertyName("call_id")]
    public string? CallId { get; set; }

    /// <summary>The name of the function to call.</summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>The arguments to pass to the function.</summary>
    [JsonPropertyName("arguments")]
    public JsonObject? Arguments { get; set; }
}

/// <summary>Starts an audio output stream (<c>output.audio.start</c>). python-genai: <c>OutputAudioStreamStart</c>.</summary>
public sealed class InteractionOutputAudioStartEvent : InteractionSseEvent
{
    /// <summary>Initializes a new instance of the <see cref="InteractionOutputAudioStartEvent"/> class.</summary>
    public InteractionOutputAudioStartEvent() : base(InteractionEventTypes.OutputAudioStart)
    {
    }

    /// <summary>The audio format of the stream (e.g. <c>audio/pcm;rate=24000</c>).</summary>
    [JsonPropertyName("mime_type")]
    public string? MimeType { get; set; }

    /// <summary>Server-assigned identifier of the stream (e.g. <c>out_0</c>).</summary>
    [JsonPropertyName("stream_id")]
    public string? StreamId { get; set; }
}

/// <summary>An output audio chunk (<c>output.audio.append</c>). python-genai: <c>OutputAudioStreamAppend</c>.</summary>
public sealed class InteractionOutputAudioAppendEvent : InteractionSseEvent
{
    /// <summary>Initializes a new instance of the <see cref="InteractionOutputAudioAppendEvent"/> class.</summary>
    public InteractionOutputAudioAppendEvent() : base(InteractionEventTypes.OutputAudioAppend)
    {
    }

    /// <summary>Base64-encoded audio data.</summary>
    [JsonPropertyName("data")]
    public string? Data { get; set; }

    /// <summary>
    /// The <see cref="InteractionOutputAudioStartEvent.StreamId"/> this chunk belongs to. Omitted when only one output
    /// stream is active.
    /// </summary>
    [JsonPropertyName("stream_id")]
    public string? StreamId { get; set; }

    /// <summary>Decodes <see cref="Data"/>.</summary>
    /// <returns>The audio bytes, or <c>null</c> when the event has no data.</returns>
    public byte[]? GetDataBytes() => string.IsNullOrEmpty(Data) ? null : Convert.FromBase64String(Data);
}

/// <summary>
/// Stops an audio output stream (<c>output.audio.stop</c>). It does not mean that the turn or the interaction is
/// complete. python-genai: <c>OutputAudioStreamStop</c>.
/// </summary>
public sealed class InteractionOutputAudioStopEvent : InteractionSseEvent
{
    /// <summary>Initializes a new instance of the <see cref="InteractionOutputAudioStopEvent"/> class.</summary>
    public InteractionOutputAudioStopEvent() : base(InteractionEventTypes.OutputAudioStop)
    {
    }

    /// <summary>The <see cref="InteractionOutputAudioStartEvent.StreamId"/> of the stopped stream.</summary>
    [JsonPropertyName("stream_id")]
    public string? StreamId { get; set; }
}

/// <summary>
/// The model's output was interrupted, e.g. by user speech or an immediate input (<c>output.interrupted</c>). Stop
/// playback and discard buffered output immediately. python-genai: <c>OutputInterruptedEvent</c>.
/// </summary>
public sealed class InteractionOutputInterruptedEvent : InteractionSseEvent
{
    /// <summary>Initializes a new instance of the <see cref="InteractionOutputInterruptedEvent"/> class.</summary>
    public InteractionOutputInterruptedEvent() : base(InteractionEventTypes.OutputInterrupted)
    {
    }
}

/// <summary>
/// Starts the transcript of an utterance (<c>output.transcript.start</c>). python-genai: <c>TranscriptEventStart</c>.
/// </summary>
public sealed class InteractionTranscriptStartEvent : InteractionSseEvent
{
    /// <summary>Initializes a new instance of the <see cref="InteractionTranscriptStartEvent"/> class.</summary>
    public InteractionTranscriptStartEvent() : base(InteractionEventTypes.OutputTranscriptStart)
    {
    }

    /// <summary>Who is speaking (see <see cref="InteractionTranscriptSources"/>).</summary>
    [JsonPropertyName("source")]
    public string? Source { get; set; }

    /// <summary>The audio stream this transcript belongs to, if it has an identifier.</summary>
    [JsonPropertyName("stream_id")]
    public string? StreamId { get; set; }

    /// <summary>Server-assigned identifier of this transcript, unique across the interaction (e.g. <c>tr_0</c>).</summary>
    [JsonPropertyName("transcript_id")]
    public string? TranscriptId { get; set; }
}

/// <summary>
/// Incremental text of an open transcript (<c>output.transcript.delta</c>). python-genai: <c>TranscriptEventDelta</c>.
/// </summary>
public sealed class InteractionTranscriptDeltaEvent : InteractionSseEvent
{
    /// <summary>Initializes a new instance of the <see cref="InteractionTranscriptDeltaEvent"/> class.</summary>
    public InteractionTranscriptDeltaEvent() : base(InteractionEventTypes.OutputTranscriptDelta)
    {
    }

    /// <summary>
    /// The incremental (not cumulative) text. An empty string retracts a pending interim tail.
    /// </summary>
    [JsonPropertyName("text")]
    public string? Text { get; set; }

    /// <summary>The <see cref="InteractionTranscriptStartEvent.TranscriptId"/> this text belongs to.</summary>
    [JsonPropertyName("transcript_id")]
    public string? TranscriptId { get; set; }

    /// <summary>Whether the text is interim or final (see <see cref="InteractionTranscriptionTypes"/>).</summary>
    [JsonPropertyName("transcription_type")]
    public string? TranscriptionType { get; set; }
}

/// <summary>
/// Ends the transcript of an utterance (<c>output.transcript.stop</c>). python-genai: <c>TranscriptEventStop</c>.
/// </summary>
public sealed class InteractionTranscriptStopEvent : InteractionSseEvent
{
    /// <summary>Initializes a new instance of the <see cref="InteractionTranscriptStopEvent"/> class.</summary>
    public InteractionTranscriptStopEvent() : base(InteractionEventTypes.OutputTranscriptStop)
    {
    }

    /// <summary>The <see cref="InteractionTranscriptStartEvent.TranscriptId"/> being closed.</summary>
    [JsonPropertyName("transcript_id")]
    public string? TranscriptId { get; set; }
}

/// <summary>
/// The session resumed active inference from standby (<c>media.active</c>). python-genai: <c>MediaActiveEvent</c>.
/// </summary>
public sealed class InteractionMediaActiveEvent : InteractionSseEvent
{
    /// <summary>Initializes a new instance of the <see cref="InteractionMediaActiveEvent"/> class.</summary>
    public InteractionMediaActiveEvent() : base(InteractionEventTypes.MediaActive)
    {
    }

    /// <summary>Why the session resumed (see <see cref="InteractionMediaStateReasons"/>).</summary>
    [JsonPropertyName("reason")]
    public string? Reason { get; set; }
}

/// <summary>
/// The session entered standby (<c>media.standby</c>): inference is paused while the connection and session state stay
/// open. See <see cref="InteractionStandbyConfig"/>. python-genai: <c>MediaStandbyEvent</c>.
/// </summary>
public sealed class InteractionMediaStandbyEvent : InteractionSseEvent
{
    /// <summary>Initializes a new instance of the <see cref="InteractionMediaStandbyEvent"/> class.</summary>
    public InteractionMediaStandbyEvent() : base(InteractionEventTypes.MediaStandby)
    {
    }

    /// <summary>Why the session entered standby (see <see cref="InteractionMediaStateReasons"/>).</summary>
    [JsonPropertyName("reason")]
    public string? Reason { get; set; }
}

/// <summary>
/// The client should reconnect, e.g. because the server is restarting (<c>interaction.requires_reconnection</c>). Open
/// a new connection to the same interaction to continue. The current connection keeps working until the server closes
/// it. python-genai: <c>ReconnectionRequiredEvent</c>.
/// </summary>
public sealed class InteractionReconnectionRequiredEvent : InteractionSseEvent
{
    /// <summary>Initializes a new instance of the <see cref="InteractionReconnectionRequiredEvent"/> class.</summary>
    public InteractionReconnectionRequiredEvent() : base(InteractionEventTypes.InteractionRequiresReconnection)
    {
    }
}
