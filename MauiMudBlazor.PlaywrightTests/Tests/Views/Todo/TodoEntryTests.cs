using MauiMudBlazor.PlaywrightTests.Fixtures;
using MauiMudBlazor.PlaywrightTests.Support.Infrastructure;
using MauiMudBlazor.PlaywrightTests.Support.Features.Shared;
using MauiMudBlazor.PlaywrightTests.Support.Features.Todo;
using Microsoft.Playwright;
using Xunit;

namespace MauiMudBlazor.PlaywrightTests.Tests.Views.Todo;

[Collection(nameof(PlaywrightTestCollection))]
public sealed class TodoEntryTests(PlaywrightAppFixture fixture) : PlaywrightTestBase(fixture)
{
    [Fact]
    [Trait("Scenario", "Step")]
    public async Task Step01_AddTask()
    {
        await SetTestStepAsync("Step01: Adding task");
        try
        {
            var action = AddEntryDialogActions.Todo;

            await TodoScenarios.NavigateAsync(fixture.Page);
            await TodoScenarios.AddTaskAsync(fixture.Page, action);
            await TodoScenarios.AssertTaskPendingAsync(fixture.Page, action.EntryText);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }

    [Fact]
    [Trait("Scenario", "Step")]
    public async Task SaveButtonStaysEnabledWhileEnteringTaskName()
    {
        await SetTestStepAsync("Checking task save button while entering task name");
        var taskName = $"PW aktywne zapisanie {Guid.NewGuid():N}";
        try
        {
            await TodoScenarios.NavigateAsync(fixture.Page);
            await fixture.Page.Locator("[data-testid='todo-add-task']").ClickAsync();

            var dialog = fixture.Page.Locator(".mud-dialog").Last;
            await dialog.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });
            Assert.Equal(2, await dialog.Locator(".mud-dialog-title button").CountAsync());

            var saveButton = dialog.GetByRole(
                AriaRole.Button,
                new LocatorGetByRoleOptions { Name = AppLabels.DialogSave, Exact = true });
            Assert.False(await saveButton.IsDisabledAsync());

            var taskNameInput = dialog.GetByLabel(AppLabels.TodoTaskName, new LocatorGetByLabelOptions { Exact = true });
            await taskNameInput.FillAsync(taskName);
            Assert.False(await saveButton.IsDisabledAsync());

            await saveButton.ClickAsync();
            await TodoScenarios.AssertTaskPendingAsync(fixture.Page, taskName);
        }
        finally
        {
            if (!fixture.Page.IsClosed)
            {
                var dialog = fixture.Page.Locator(".mud-dialog").Last;
                if (await dialog.CountAsync() > 0 && await dialog.IsVisibleAsync())
                    await dialog.Locator("[aria-label='Anuluj']").ClickAsync();
            }

            await ClearBannerAsync();
        }
    }

    [Fact]
    [Trait("Scenario", "Step")]
    public async Task Step02_MarkTaskDone()
    {
        await SetTestStepAsync("Step02: Marking task done");
        try
        {
            var action = AddEntryDialogActions.Todo with { EntryText = "PW zadanie done krok 2" };

            await TodoScenarios.NavigateAsync(fixture.Page);
            await TodoScenarios.AddTaskAsync(fixture.Page, action);
            await TodoScenarios.MarkTaskDoneAsync(fixture.Page, action.EntryText);
            await TodoScenarios.AssertTaskCompletedAsync(fixture.Page, action.EntryText);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }

    [Fact]
    [Trait("Scenario", "Full")]
    public async Task Step03_Full_AddMarkDoneAndDelete()
    {
        await SetTestStepAsync("Step03: Full add, mark done and delete");
        try
        {
            var action = PlaywrightTestData.WithUniqueEntry(AddEntryDialogActions.Todo, "PW zadanie testowe");

            await TodoScenarios.RunAddMarkDoneAndDeleteAsync(
                fixture.Page,
                fixture.ScreenshotsDirectory,
                action);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }
}

