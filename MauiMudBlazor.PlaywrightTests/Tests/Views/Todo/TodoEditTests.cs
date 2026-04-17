using MauiMudBlazor.PlaywrightTests.Fixtures;
using MauiMudBlazor.PlaywrightTests.Support;
using MauiMudBlazor.PlaywrightTests.Support.Features.Shared;
using MauiMudBlazor.PlaywrightTests.Support.Features.Todo;
using Xunit;

namespace MauiMudBlazor.PlaywrightTests.Tests.Views.Todo;

[Collection(nameof(PlaywrightTestCollection))]
public sealed class TodoEditTests(PlaywrightAppFixture fixture) : PlaywrightTestBase(fixture)
{
    [Fact]
    [Trait("Scenario", "Step")]
    public async Task Step01_AddTaskForEdit()
    {
        await SetTestStepAsync("Step01: Adding task for edit");
        try
        {
            var action = AddEntryDialogActions.Todo;

            await TodoEditScenarios.NavigateAsync(fixture.Page);
            await TodoEditScenarios.AddTaskAsync(fixture.Page, action);
            await TodoEditScenarios.AssertTaskPendingAsync(fixture.Page, action.EntryText);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }

    [Fact]
    [Trait("Scenario", "Step")]
    public async Task Step02_EditTaskName()
    {
        await SetTestStepAsync("Step02: Editing task name");
        try
        {
            var action = AddEntryDialogActions.Todo with { EntryText = "PW zadanie przed edycja" };
            const string editedName = "PW zadanie po edycji";

            await TodoEditScenarios.NavigateAsync(fixture.Page);
            await TodoEditScenarios.AddTaskAsync(fixture.Page, action);
            await TodoEditScenarios.EditTaskAsync(fixture.Page, action.EntryText, editedName);
            await TodoEditScenarios.AssertTaskPendingAsync(fixture.Page, editedName);
            await TodoEditScenarios.DeleteTaskAsync(fixture.Page, editedName);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }

    [Fact]
    [Trait("Scenario", "Full")]
    public async Task Step03_Full_AddEditAndDeleteTask()
    {
        await SetTestStepAsync("Step03: Full add, edit and delete task");
        try
        {
            var action = AddEntryDialogActions.Todo with { EntryText = "PW zadanie edycja full" };
            var editedName = action.EntryText + TodoEditScenarios.EditedTaskSuffix;

            await TodoEditScenarios.RunFullEditFlowAsync(fixture.Page, action, editedName);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }
}

