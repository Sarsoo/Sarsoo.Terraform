using System.Text.Json;
using Sarsoo.Terraform.JsonOutput;
using Sarsoo.Terraform.JsonOutput.Plan;
using Sarsoo.Terraform.MachineReadableUI;

namespace Sarsoo.Terraform.Test.JsonOutput;

public class PlanDeserializationTests
{
    public static IEnumerable<object[]> ValidActionArrays()
    {
        yield return new object[] { """{"actions":["no-op"]}""", new[] { ResourceAction.NoOp } };
        yield return new object[] { """{"actions":["create"]}""", new[] { ResourceAction.Create } };
        yield return new object[] { """{"actions":["read"]}""", new[] { ResourceAction.Read } };
        yield return new object[] { """{"actions":["update"]}""", new[] { ResourceAction.Update } };
        yield return new object[] { """{"actions":["delete","create"]}""", new[] { ResourceAction.Delete, ResourceAction.Create } };
        yield return new object[] { """{"actions":["create","delete"]}""", new[] { ResourceAction.Create, ResourceAction.Delete } };
        yield return new object[] { """{"actions":["delete"]}""", new[] { ResourceAction.Delete } };
    }

    [Theory]
    [MemberData(nameof(ValidActionArrays))]
    public void DeserializesTerraformActionArrays(string json, ResourceAction[] expected)
    {
        var change = JsonSerializer.Deserialize(json, JsonOutputContext.Default.ChangeRepresentation);

        Assert.NotNull(change);
        Assert.Equal(expected, change.Actions);
    }

    [Fact]
    public void DeserializesRealNoOpPlanFixture()
    {
        var plan = DeserializePlanFixture("plan-chain-verified.json");

        var change = plan.ResourceChanges.Single(x =>
            x.Address == "terraform_data.c" && x.PreviousAddress == "terraform_data.a");

        Assert.NotNull(change.Change);
        Assert.Equal(new[] { ResourceAction.NoOp }, change.Change.Actions);
    }

    [Fact]
    public void DeserializesRealActionReasonPlanFixture()
    {
        var plan = DeserializePlanFixture("plan-chain-proposal.json");

        var change = plan.ResourceChanges.Single(x =>
            x.Address == "terraform_data.b" && x.PreviousAddress == "terraform_data.a");

        Assert.NotNull(change.Change);
        Assert.Equal(new[] { ResourceAction.Delete }, change.Change.Actions);
        Assert.Equal(Reason.NoMoveTarget, change.ActionReason);
    }

    [Theory]
    [InlineData("replace_because_tainted", Reason.ReplaceTainted)]
    [InlineData("replace_because_cannot_update", Reason.ReplaceCannotUpdate)]
    [InlineData("replace_by_request", Reason.ReplaceRequest)]
    [InlineData("replace_by_triggers", Reason.ReplaceByTriggers)]
    [InlineData("delete_because_no_resource_config", Reason.MissingResourceConfig)]
    [InlineData("delete_because_no_module", Reason.MissingModule)]
    [InlineData("delete_because_wrong_repetition", Reason.WrongRepetition)]
    [InlineData("delete_because_count_index", Reason.CountIndex)]
    [InlineData("delete_because_each_key", Reason.EachKey)]
    [InlineData("delete_because_no_move_target", Reason.NoMoveTarget)]
    [InlineData("read_because_config_unknown", Reason.ReadConfigUnknown)]
    [InlineData("read_because_dependency_pending", Reason.ReadDependencyPending)]
    [InlineData("read_because_check_nested", Reason.ReadCheckNested)]
    public void DeserializesKnownActionReasons(string actionReason, Reason expected)
    {
        var change = DeserializeResourceChange(actionReason);

        Assert.Equal(expected, change.ActionReason);
    }

    [Fact]
    public void DeserializesUnknownActionReasonAsUnknown()
    {
        var change = DeserializeResourceChange("delete_because_some_future_reason");

        Assert.Equal(Reason.Unknown, change.ActionReason);
    }

    [Fact]
    public void DeserializesMissingActionReasonAsUnknown()
    {
        var change = JsonSerializer.Deserialize(
            """{"address":"terraform_data.a","change":{"actions":["create"]}}""",
            JsonOutputContext.Default.ResourceChange);

        Assert.NotNull(change);
        Assert.Equal(Reason.Unknown, change.ActionReason);
    }

    [Theory]
    [InlineData("\"replace_because_tainted\"", ActionReason.Tainted)]
    [InlineData("\"replace_because_cannot_update\"", ActionReason.ReplaceCannotUpdate)]
    [InlineData("\"replace_by_request\"", ActionReason.ReplaceRequest)]
    [InlineData("\"replace_by_triggers\"", ActionReason.ReplaceByTriggers)]
    [InlineData("\"delete_because_no_resource_config\"", ActionReason.DeleteMissingConfig)]
    [InlineData("\"delete_because_no_module\"", ActionReason.DeleteMissingModule)]
    [InlineData("\"delete_because_wrong_repetition\"", ActionReason.DeleteMissingRepetition)]
    [InlineData("\"delete_because_count_index\"", ActionReason.DeleteCountIndex)]
    [InlineData("\"delete_because_each_key\"", ActionReason.DeleteForEachKey)]
    [InlineData("\"delete_because_no_move_target\"", ActionReason.DeleteNoMoveTarget)]
    [InlineData("\"read_because_config_unknown\"", ActionReason.ReadConfigUnknown)]
    [InlineData("\"read_because_dependency_pending\"", ActionReason.ReadDependencyPending)]
    [InlineData("\"read_because_check_nested\"", ActionReason.ReadCheckNested)]
    [InlineData("\"delete_because_some_future_reason\"", ActionReason.Unknown)]
    public void DeserializesActionReasonEnum(string json, ActionReason expected)
    {
        Assert.Equal(expected, JsonSerializer.Deserialize<ActionReason>(json));
    }

    private static PlanRepresentation DeserializePlanFixture(string fileName)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Terraform", fileName);
        var json = File.ReadAllText(path);

        var plan = JsonSerializer.Deserialize(json, JsonOutputContext.Default.PlanRepresentation);
        Assert.NotNull(plan);
        return plan;
    }

    private static ResourceChange DeserializeResourceChange(string actionReason)
    {
        var json = $$"""
            {
              "address": "terraform_data.b",
              "previous_address": "terraform_data.a",
              "change": { "actions": ["delete"] },
              "action_reason": "{{actionReason}}"
            }
            """;

        var change = JsonSerializer.Deserialize(json, JsonOutputContext.Default.ResourceChange);
        Assert.NotNull(change);
        return change;
    }
}
