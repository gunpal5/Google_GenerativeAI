using System.Text.Json;
using System.Text.Json.Nodes;
using GenerativeAI.Types;
using Shouldly;

namespace GenerativeAI.Tests.Converters;

/// <summary>
/// Wire-format tests for fields added to match google-genai v3.8.0 and the Gemini API discovery revision 20261209.
/// </summary>
public class ApiFieldUpdates_Dec2026_Tests
{
    private static T Deserialize<T>(string json) =>
        JsonSerializer.Deserialize<T>(json, DefaultSerializerOptions.Options)!;

    private static JsonNode Serialize<T>(T value) =>
        JsonNode.Parse(JsonSerializer.Serialize(value, DefaultSerializerOptions.Options))!;

    [Fact]
    public void GenerateContentRequest_WithImageEditingAndCacheControl_Serializes()
    {
        var request = new GenerateContentRequest
        {
            Contents =
            [
                new Content
                {
                    Role = Roles.User,
                    Parts =
                    [
                        new Part
                        {
                            InlineData = new Blob { MimeType = "image/png", Data = "AAAA" },
                            ImageMetadata = new ImageMetadata { ReferenceType = ImageReferenceType.BASE_IMAGE }
                        },
                        new Part
                        {
                            InlineData = new Blob { MimeType = "image/png", Data = "BBBB" },
                            ImageMetadata = new ImageMetadata { ReferenceType = ImageReferenceType.MASK }
                        },
                        new Part { Text = "Replace the masked area with a window." }
                    ]
                }
            ],
            GenerationConfig = new GenerationConfig
            {
                ImageConfig = new ImageConfig { Background = Background.TRANSPARENT, Task = ImageTask.SVG_LAYERING }
            },
            CacheControl = new RequestCacheControl { Mode = RequestCacheControlMode.OFF }
        };

        var json = Serialize(request);

        var parts = json["contents"]![0]!["parts"]!;
        parts[0]!["imageMetadata"]!["referenceType"]!.GetValue<string>().ShouldBe("BASE_IMAGE");
        parts[1]!["imageMetadata"]!["referenceType"]!.GetValue<string>().ShouldBe("MASK");
        var imageConfig = json["generationConfig"]!["imageConfig"]!;
        imageConfig["background"]!.GetValue<string>().ShouldBe("TRANSPARENT");
        imageConfig["task"]!.GetValue<string>().ShouldBe("SVG_LAYERING");
        json["cacheControl"]!["mode"]!.GetValue<string>().ShouldBe("OFF");
    }

    [Fact]
    public void ImageConfig_NewEnums_Deserialize()
    {
        var config = Deserialize<ImageConfig>("""{"background": "OPAQUE", "task": "UPSCALE", "imageSize": "4K"}""");

        config.Background.ShouldBe(Background.OPAQUE);
        config.Task.ShouldBe(ImageTask.UPSCALE);
    }

    [Fact]
    public void LiveRealtimeInput_MediaResolution_Serializes()
    {
        var input = new LiveClientRealtimeInput
        {
            Video = new Blob { MimeType = "image/jpeg", Data = "AAAA" },
            MediaResolution = new PartMediaResolution { Level = PartMediaResolutionLevel.MEDIA_RESOLUTION_LOW }
        };

        Serialize(input)["mediaResolution"]!["level"]!.GetValue<string>().ShouldBe("MEDIA_RESOLUTION_LOW");
    }

    [Fact]
    public void LiveMusicServerMessage_Warning_Deserializes()
    {
        var message = Deserialize<LiveMusicServerMessage>("""{"warning": "Prompt weights were normalized."}""");

        message.Warning.ShouldBe("Prompt weights were normalized.");
    }
}
