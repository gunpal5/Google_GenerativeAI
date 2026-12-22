using System.Text.Json;
using System.Text.Json.Nodes;
using GenerativeAI.Clients;
using GenerativeAI.Types;
using Shouldly;

namespace GenerativeAI.Tests.Clients;

/// <summary>
/// Serialization tests for the Interactions types added with python-genai 3.9 to 3.12 (live audio/video events,
/// transcripts, function events, standby, cache control, audio config, agent environments).
/// </summary>
public class InteractionsSerialization312_Tests
{
    private static InteractionsSerializerContext Ctx => InteractionsSerializerContext.Default;

    private static JsonNode Write<T>(T value, System.Text.Json.Serialization.Metadata.JsonTypeInfo<T> info) =>
        JsonNode.Parse(JsonSerializer.Serialize(value, info))!;

    private static void ShouldBeJson(JsonNode? actual, string expected) =>
        JsonNode.DeepEquals(actual, JsonNode.Parse(expected)).ShouldBeTrue(actual?.ToJsonString());

    [Theory]
    [InlineData(typeof(InteractionFunctionCallEvent), """{"event_type":"function_call","call_id":"c1","name":"get_weather","arguments":{"city":"Pune"}}""")]
    [InlineData(typeof(InteractionOutputAudioStartEvent), """{"event_type":"output.audio.start","mime_type":"audio/pcm;rate=24000","stream_id":"out_0"}""")]
    [InlineData(typeof(InteractionOutputAudioAppendEvent), """{"event_type":"output.audio.append","data":"AQI=","stream_id":"out_0"}""")]
    [InlineData(typeof(InteractionOutputAudioStopEvent), """{"event_type":"output.audio.stop","stream_id":"out_0"}""")]
    [InlineData(typeof(InteractionOutputInterruptedEvent), """{"event_type":"output.interrupted"}""")]
    [InlineData(typeof(InteractionTranscriptStartEvent), """{"event_type":"output.transcript.start","source":"user","stream_id":"mic","transcript_id":"tr_0"}""")]
    [InlineData(typeof(InteractionTranscriptDeltaEvent), """{"event_type":"output.transcript.delta","text":"","transcript_id":"tr_0","transcription_type":"interim"}""")]
    [InlineData(typeof(InteractionTranscriptStopEvent), """{"event_type":"output.transcript.stop","transcript_id":"tr_0"}""")]
    [InlineData(typeof(InteractionMediaActiveEvent), """{"event_type":"media.active","reason":"speech_detected"}""")]
    [InlineData(typeof(InteractionMediaStandbyEvent), """{"event_type":"media.standby","reason":"idle_timeout"}""")]
    [InlineData(typeof(InteractionReconnectionRequiredEvent), """{"event_type":"interaction.requires_reconnection"}""")]
    public void ServerEvents_RoundTrip(Type expectedType, string json)
    {
        // Through the live client's own frame parser and options, as on the wire.
        var item = InteractionWebSocketProtocol.ParseServerFrame(json).ShouldHaveSingleItem();

        item.ShouldBeOfType(expectedType);
        ShouldBeJson(Write(item, Ctx.InteractionSseEvent), json);
    }

    [Fact]
    public void OutputAudio_DecodesBytes()
    {
        new InteractionOutputAudioAppendEvent { Data = "AQI=" }.GetDataBytes().ShouldBe(new byte[] { 1, 2 });
        new InteractionOutputAudioAppendEvent().GetDataBytes().ShouldBeNull();
    }

    [Fact]
    public void ClientEvents_RoundTrip()
    {
        var events = new InteractionClientEvent[]
        {
            new CreateInteractionEvent
            {
                Model = InteractionModels.GeminiHelium,
                Input = "Hi",
                InputMode = InteractionInputModes.Silent,
                GenerationConfig = new InteractionGenerationConfig
                {
                    AudioConfig = new InteractionAudioConfig
                    {
                        InputStream = new InteractionAudioStreamConfig { MimeType = "audio/pcm" },
                        VadMode = InteractionVadModes.Auto,
                        StartOfSpeechSensitivity = InteractionSpeechSensitivities.High,
                        EndOfSpeechSensitivity = InteractionSpeechSensitivities.Low,
                        PrefixPaddingMs = 100,
                        SilenceDurationMs = 500,
                        StandbyConfig = new InteractionStandbyConfig { IdleTimeoutSeconds = 30 }
                    },
                    ProactivityConfig = new InteractionProactivityConfig { ProactiveAudio = true, ProactiveVideo = false }
                }
            },
            InteractionInputAudioAppendEvent.FromBytes(new byte[] { 1, 2 }),
            new InteractionInputAudioStopEvent(),
            new InteractionInputAudioActivityStartEvent(),
            new InteractionInputAudioActivityEndEvent(),
            InteractionInputVideoAppendEvent.FromBytes(new byte[] { 1, 2 }, "image/jpeg", "camera"),
            new InteractionFunctionResultEvent { CallId = "c1", Name = "f", Result = new JsonObject { ["temp"] = 21 }, IsError = false },
            new InteractionConfigUpdateEvent { SystemInstruction = "", Tools = new List<InteractionTool>() },
            new InteractionConfigUpdateEvent { SystemInstruction = "Be brief." },
            new InteractionInputEvent { Mode = InteractionInputDeliveryModes.Queue }
        };
        const string expected = """
            {"events":[
              {"event_type":"interaction.create","model":"gemini-helium","input":"Hi","input_mode":"silent","generation_config":{
                "audio_config":{"input_stream":{"mime_type":"audio/pcm"},"vad_mode":"auto","start_of_speech_sensitivity":"high",
                  "end_of_speech_sensitivity":"low","prefix_padding_ms":100,"silence_duration_ms":500,
                  "standby_config":{"idle_timeout_seconds":30}},
                "proactivity_config":{"proactive_audio":true,"proactive_video":false}}},
              {"event_type":"input.audio.append","data":"AQI="},
              {"event_type":"input.audio.stop"},
              {"event_type":"input.audio.activity_start"},
              {"event_type":"input.audio.activity_end"},
              {"event_type":"input.video.append","data":"AQI=","mime_type":"image/jpeg","stream_id":"camera"},
              {"event_type":"function_result","call_id":"c1","name":"f","result":{"temp":21},"is_error":false},
              {"event_type":"interaction.update","system_instruction":"","tools":[]},
              {"event_type":"interaction.update","system_instruction":"Be brief."},
              {"event_type":"input","mode":"queue"}]}
            """;

        var json = InteractionWebSocketProtocol.SerializeClientPayload(InteractionClientEventBatch.FromEvents(events));
        ShouldBeJson(JsonNode.Parse(json), expected);

        var read = JsonSerializer.Deserialize(json, Ctx.InteractionClientEventBatch)!.EventList!.Events!;
        read.Select(e => e.GetType()).ShouldBe(events.Select(e => e.GetType()));
    }

    [Theory]
    [InlineData("\"mic\"")]
    [InlineData("""{"mime_type":"audio/l16"}""")]
    [InlineData("""[{"mime_type":"audio/pcm"},{"mime_type":"audio/l16"}]""")]
    public void AudioInput_AllFormsRoundTrip(string form)
    {
        var json = $$"""{"input_stream":{{form}}}""";
        var config = JsonSerializer.Deserialize(json, Ctx.InteractionAudioConfig)!;
        config.InputStream.ShouldNotBeNull();
        ShouldBeJson(Write(config, Ctx.InteractionAudioConfig), json);
    }

    [Fact]
    public void CreateRequest_CacheControlAndInputMode_Serialize()
    {
        var request = new CreateInteractionRequest
        {
            Model = InteractionModels.Lyria4,
            CacheControl = new InteractionCacheControl { Mode = InteractionCacheControlModes.Off },
            InputMode = InteractionInputModes.Immediate
        };

        ShouldBeJson(Write(request, Ctx.CreateInteractionRequest),
            """{"model":"lyria-4","input_mode":"immediate","cache_control":{"mode":"off"}}""");
    }

    [Fact]
    public async Task CreateRequest_ModelOnlyFields_AreRejectedForAgents()
    {
        var client = new InteractionsClient(new GoogleAIPlatformAdapter("test-key"), new HttpClient(new RecordingHttpHandler()));
        var ct = TestContext.Current.CancellationToken;

        (await Should.ThrowAsync<ArgumentException>(() => client.CreateAsync(new CreateInteractionRequest
        {
            Agent = "a", Input = "x", CacheControl = new InteractionCacheControl { Mode = "off" }
        }, ct))).Message.ShouldContain("CacheControl");
        (await Should.ThrowAsync<ArgumentException>(() => client.CreateAsync(new CreateInteractionRequest
        {
            Agent = "a", Input = "x", InputMode = "silent"
        }, ct))).Message.ShouldContain("InputMode");
    }

    [Fact]
    public void Annotations_AudioTimingAndLanguageCode_RoundTrip()
    {
        const string json = """
            [{"type":"audio_timing","start_index":0,"end_index":5,"start_offset":"0s","end_offset":"1.5s","step_index":2},
             {"type":"word_info","text":"hola","language_code":"es"}]
            """;

        var annotations = JsonSerializer.Deserialize(json, Ctx.ListInteractionAnnotation)!;

        annotations[0].ShouldBeOfType<InteractionAudioTiming>().StepIndex.ShouldBe(2);
        annotations[1].ShouldBeOfType<InteractionWordInfo>().LanguageCode.ShouldBe("es");
        ShouldBeJson(Write(annotations, Ctx.ListInteractionAnnotation), json);
    }

    [Fact]
    public void Usage_LiveSeconds_RoundTrip()
    {
        const string json = """{"total_audio_seconds":10,"total_audio_video_seconds":20,"total_standby_seconds":30}""";
        var usage = JsonSerializer.Deserialize(json, Ctx.InteractionUsage)!;
        usage.TotalAudioSeconds.ShouldBe(10);
        usage.TotalAudioVideoSeconds.ShouldBe(20);
        usage.TotalStandbySeconds.ShouldBe(30);
        ShouldBeJson(Write(usage, Ctx.InteractionUsage), json);
    }

    [Fact]
    public void Agent_EnvironmentFields_RoundTrip()
    {
        var info = AgentApisSerializerContext.Default.Agent;
        ShouldBeJson(Write(new Agent { Id = "a", Environment = "env-1", Template = "video-agent@v1" }, info),
            """{"id":"a","environment":"env-1","template":"video-agent@v1"}""");

        JsonSerializer.Deserialize("""{"id":"a","environment_id":"env-2"}""", info)!.EnvironmentId.ShouldBe("env-2");
    }
}
