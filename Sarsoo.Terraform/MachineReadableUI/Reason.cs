using System.Collections.Frozen;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Sarsoo.Terraform.MachineReadableUI;

[JsonConverter(typeof(ReasonJsonConverter))]
public enum Reason
{
    [JsonStringEnumMemberName("tainted")]
    Tainted,
    [JsonStringEnumMemberName("requested")]
    Requested,
    [JsonStringEnumMemberName("cannot_update")]
    CannotUpdate,
    [JsonStringEnumMemberName("delete_because_no_resource_config")]
    MissingResourceConfig,
    [JsonStringEnumMemberName("delete_because_wrong_repetition")]
    WrongRepetition,
    [JsonStringEnumMemberName("delete_because_count_index")]
    CountIndex,
    [JsonStringEnumMemberName("delete_because_no_move_target")]
    NoMoveTarget,
    [JsonStringEnumMemberName("delete_because_each_key")]
    EachKey,
    [JsonStringEnumMemberName("delete_because_no_module")]
    MissingModule,
    
    // Action Reason
    [JsonStringEnumMemberName("replace_because_tainted")]
    ReplaceTainted,
    [JsonStringEnumMemberName("replace_because_cannot_update")]
    ReplaceCannotUpdate,
    [JsonStringEnumMemberName("replace_by_request")]
    ReplaceRequest,
    [JsonStringEnumMemberName("replace_by_triggers")]
    ReplaceByTriggers,
    [JsonStringEnumMemberName("delete_because_no_resource_config")]
    DeleteMissingConfig,
    [JsonStringEnumMemberName("delete_because_no_module")]
    DeleteMissingModule,
    [JsonStringEnumMemberName("delete_because_wrong_repetition")]
    DeleteMissingRepetition,
    [JsonStringEnumMemberName("delete_because_count_index")]
    DeleteCountIndex,
    [JsonStringEnumMemberName("delete_because_each_key")]
    DeleteForEachKey,
    [JsonStringEnumMemberName("read_because_config_unknown")]
    ReadConfigUnknown,
    [JsonStringEnumMemberName("read_because_dependency_pending")]
    ReadDependencyPending,
    [JsonStringEnumMemberName("read_because_check_nested")]
    ReadCheckNested,
    [JsonStringEnumMemberName("unknown")]
    Unknown,
}

/// <summary>
/// Converts <see cref="Reason"/> to and from Terraform's enum strings. Terraform treats reason codes
/// as display hints only and may add new values at any time, so unrecognized strings map to
/// <see cref="Reason.Unknown"/> instead of failing deserialization. Uses explicit static mappings so
/// it is reflection-free and AOT/trim friendly.
/// </summary>
public sealed class ReasonJsonConverter : JsonConverter<Reason>
{
    // Reading is case-insensitive, matching the default JsonStringEnumConverter behaviour.
    private static readonly FrozenDictionary<string, Reason> ReadNames =
        new Dictionary<string, Reason>(StringComparer.OrdinalIgnoreCase)
        {
            ["tainted"] = Reason.Tainted,
            ["requested"] = Reason.Requested,
            ["cannot_update"] = Reason.CannotUpdate,
            ["delete_because_no_resource_config"] = Reason.MissingResourceConfig,
            ["delete_because_wrong_repetition"] = Reason.WrongRepetition,
            ["delete_because_count_index"] = Reason.CountIndex,
            ["delete_because_no_move_target"] = Reason.NoMoveTarget,
            ["delete_because_each_key"] = Reason.EachKey,
            ["delete_because_no_module"] = Reason.MissingModule,
            ["replace_because_tainted"] = Reason.ReplaceTainted,
            ["replace_because_cannot_update"] = Reason.ReplaceCannotUpdate,
            ["replace_by_request"] = Reason.ReplaceRequest,
            ["replace_by_triggers"] = Reason.ReplaceByTriggers,
            ["read_because_config_unknown"] = Reason.ReadConfigUnknown,
            ["read_because_dependency_pending"] = Reason.ReadDependencyPending,
            ["read_because_check_nested"] = Reason.ReadCheckNested,
        }.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

    private static readonly FrozenDictionary<Reason, string> WriteNames =
        new Dictionary<Reason, string>
        {
            [Reason.Tainted] = "tainted",
            [Reason.Requested] = "requested",
            [Reason.CannotUpdate] = "cannot_update",
            [Reason.MissingResourceConfig] = "delete_because_no_resource_config",
            [Reason.WrongRepetition] = "delete_because_wrong_repetition",
            [Reason.CountIndex] = "delete_because_count_index",
            [Reason.NoMoveTarget] = "delete_because_no_move_target",
            [Reason.EachKey] = "delete_because_each_key",
            [Reason.MissingModule] = "delete_because_no_module",
            [Reason.ReplaceTainted] = "replace_because_tainted",
            [Reason.ReplaceCannotUpdate] = "replace_because_cannot_update",
            [Reason.ReplaceRequest] = "replace_by_request",
            [Reason.ReplaceByTriggers] = "replace_by_triggers",
            [Reason.DeleteMissingConfig] = "delete_because_no_resource_config",
            [Reason.DeleteMissingModule] = "delete_because_no_module",
            [Reason.DeleteMissingRepetition] = "delete_because_wrong_repetition",
            [Reason.DeleteCountIndex] = "delete_because_count_index",
            [Reason.DeleteForEachKey] = "delete_because_each_key",
            [Reason.ReadConfigUnknown] = "read_because_config_unknown",
            [Reason.ReadDependencyPending] = "read_because_dependency_pending",
            [Reason.ReadCheckNested] = "read_because_check_nested",
            [Reason.Unknown] = "unknown",
        }.ToFrozenDictionary();

    public override Reason Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Number && reader.TryGetInt64(out var numeric))
            return Enum.IsDefined((Reason)numeric) ? (Reason)numeric : Reason.Unknown;

        if (reader.TokenType != JsonTokenType.String)
            throw new JsonException($"Unexpected token {reader.TokenType} when reading {nameof(Reason)}.");

        var value = reader.GetString()!;
        return ReadNames.TryGetValue(value, out var reason) ? reason : Reason.Unknown;
    }

    public override void Write(Utf8JsonWriter writer, Reason value, JsonSerializerOptions options)
    {
        if (WriteNames.TryGetValue(value, out var name))
            writer.WriteStringValue(name);
        else
            writer.WriteNumberValue((int)value);
    }
}
