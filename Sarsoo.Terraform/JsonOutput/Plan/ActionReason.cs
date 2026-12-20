using System.Collections.Frozen;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Sarsoo.Terraform.JsonOutput.Plan;

[JsonConverter(typeof(ActionReasonJsonConverter))]
public enum ActionReason
{
    [JsonStringEnumMemberName("replace_because_tainted")]
    Tainted,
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
    [JsonStringEnumMemberName("delete_because_no_move_target")]
    DeleteNoMoveTarget,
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
/// Converts <see cref="ActionReason"/> to and from Terraform's enum strings. Terraform treats reason
/// codes as display hints only and may add new values at any time, so unrecognized strings map to
/// <see cref="ActionReason.Unknown"/> instead of failing deserialization. Uses explicit static
/// mappings so it is reflection-free and AOT/trim friendly.
/// </summary>
public sealed class ActionReasonJsonConverter : JsonConverter<ActionReason>
{
    // Reading is case-insensitive, matching the default JsonStringEnumConverter behaviour.
    private static readonly FrozenDictionary<string, ActionReason> ReadNames =
        new Dictionary<string, ActionReason>(StringComparer.OrdinalIgnoreCase)
        {
            ["replace_because_tainted"] = ActionReason.Tainted,
            ["replace_because_cannot_update"] = ActionReason.ReplaceCannotUpdate,
            ["replace_by_request"] = ActionReason.ReplaceRequest,
            ["replace_by_triggers"] = ActionReason.ReplaceByTriggers,
            ["delete_because_no_resource_config"] = ActionReason.DeleteMissingConfig,
            ["delete_because_no_module"] = ActionReason.DeleteMissingModule,
            ["delete_because_wrong_repetition"] = ActionReason.DeleteMissingRepetition,
            ["delete_because_count_index"] = ActionReason.DeleteCountIndex,
            ["delete_because_each_key"] = ActionReason.DeleteForEachKey,
            ["delete_because_no_move_target"] = ActionReason.DeleteNoMoveTarget,
            ["read_because_config_unknown"] = ActionReason.ReadConfigUnknown,
            ["read_because_dependency_pending"] = ActionReason.ReadDependencyPending,
            ["read_because_check_nested"] = ActionReason.ReadCheckNested,
        }.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

    private static readonly FrozenDictionary<ActionReason, string> WriteNames =
        new Dictionary<ActionReason, string>
        {
            [ActionReason.Tainted] = "replace_because_tainted",
            [ActionReason.ReplaceCannotUpdate] = "replace_because_cannot_update",
            [ActionReason.ReplaceRequest] = "replace_by_request",
            [ActionReason.ReplaceByTriggers] = "replace_by_triggers",
            [ActionReason.DeleteMissingConfig] = "delete_because_no_resource_config",
            [ActionReason.DeleteMissingModule] = "delete_because_no_module",
            [ActionReason.DeleteMissingRepetition] = "delete_because_wrong_repetition",
            [ActionReason.DeleteCountIndex] = "delete_because_count_index",
            [ActionReason.DeleteForEachKey] = "delete_because_each_key",
            [ActionReason.DeleteNoMoveTarget] = "delete_because_no_move_target",
            [ActionReason.ReadConfigUnknown] = "read_because_config_unknown",
            [ActionReason.ReadDependencyPending] = "read_because_dependency_pending",
            [ActionReason.ReadCheckNested] = "read_because_check_nested",
            [ActionReason.Unknown] = "unknown",
        }.ToFrozenDictionary();

    public override ActionReason Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Number && reader.TryGetInt64(out var numeric))
            return Enum.IsDefined((ActionReason)numeric) ? (ActionReason)numeric : ActionReason.Unknown;

        if (reader.TokenType != JsonTokenType.String)
            throw new JsonException($"Unexpected token {reader.TokenType} when reading {nameof(ActionReason)}.");

        var value = reader.GetString()!;
        return ReadNames.TryGetValue(value, out var reason) ? reason : ActionReason.Unknown;
    }

    public override void Write(Utf8JsonWriter writer, ActionReason value, JsonSerializerOptions options)
    {
        if (WriteNames.TryGetValue(value, out var name))
            writer.WriteStringValue(name);
        else
            writer.WriteNumberValue((int)value);
    }
}
