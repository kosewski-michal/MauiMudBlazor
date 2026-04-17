using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Features.Calendar.Models.Presentation;
using MauiMudBlazor.Features.Calendar.Services.Interfaces;
using MauiMudBlazor.Shared.Common;
using MauiMudBlazor.Shared.Components.Tags;
using MauiMudBlazor.Shared.Services.Interfaces;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using MudBlazor;

namespace MauiMudBlazor.Features.Calendar.Dialogs;

public partial class CalendarEventDialog
{
    private static readonly object DiagnosticLogLock = new();
    private static readonly string DiagnosticLogPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "MauiMudBlazor",
        "calendar-event-dialog-debug.log");

    private readonly CalendarEventDialogViewModel _viewModel = new();
    private MudForm _form = null!;
    private MudDatePicker _datePicker = null!;
    private TagComposer _tagComposer = null!;
    private string? _baselineFingerprint;
    private bool _isInitialized;
    private bool _isConfirmingDiscard;
    [Inject] private ICalendarEventService CalendarEventService { get; set; } = null!;
    [Inject] private IAppSettingsService AppSettingsService { get; set; } = null!;
    [Inject] private IDialogService DialogService { get; set; } = null!;

    [CascadingParameter] private IMudDialogInstance MudDialog { get; set; } = null!;

    [Parameter] public DateTime InitialDate { get; set; }
    [Parameter] public TimeSpan? InitialTime { get; set; }
    [Parameter] public CalendarEvent? EditingEvent { get; set; }

    protected override void OnParametersSet()
    {
        if (_isInitialized)
            return;

        _viewModel.MapFrom(EditingEvent, AppSettingsService.DefaultNotificationTime);

        if (EditingEvent is null)
        {
            _viewModel.SetInitialDate(InitialDate);
            _viewModel.SetInitialTime(InitialTime);
        }

        _baselineFingerprint = _viewModel.CreateStateFingerprint();
        _isInitialized = true;
        WriteDiagnostic("ParametersSet");
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!firstRender)
            return;

        WriteDiagnostic("FirstRender: validating form");
        await _form.Validate();
        WriteDiagnostic("FirstRender: form validation complete");
    }

    private Task OnTitleChanged(string title)
    {
        _viewModel.Title = title;
        WriteDiagnostic($"TitleChanged: valueLength={title.Length}");
        return InvokeAsync(StateHasChanged);
    }

    private Task OnSelectedDateChanged(DateTime? date)
    {
        _viewModel.SelectedDate = date;
        WriteDiagnostic($"SelectedDateChanged: datePresent={date.HasValue}");
        return InvokeAsync(StateHasChanged);
    }

    private async Task SubmitAsync()
    {
        WriteDiagnostic("SubmitAsync: started");
        try
        {
            await _form.Validate();
            WriteDiagnostic("SubmitAsync: form validation complete");

            if (!_form.IsValid || _viewModel.IsDisabled || _datePicker.HasErrors)
            {
                WriteDiagnostic("SubmitAsync: stopped by form/model/date validation");
                return;
            }

            await _tagComposer.CommitPendingCustomTagAsync();
            WriteDiagnostic("SubmitAsync: calling CalendarEventService.SaveEventAsync");

            var success = await CalendarEventService.SaveEventAsync(_viewModel);
            WriteDiagnostic($"SubmitAsync: save returned success={success}");
            if (success)
                MudDialog.Close(DialogResult.Ok(true));
        }
        catch (Exception ex)
        {
            WriteDiagnostic($"SubmitAsync: failed {ex}");
            throw;
        }
    }

    private Task HandleKeyDown(KeyboardEventArgs e)
    {
        if (e.Key == "Escape")
            WriteDiagnostic("HandleKeyDown: Escape");

        return e.Key == "Escape" ? CancelAsync() : Task.CompletedTask;
    }

    private async Task CancelAsync()
    {
        WriteDiagnostic("CancelAsync: started");
        if (_isConfirmingDiscard)
            return;

        if (HasUnsavedChanges())
        {
            _isConfirmingDiscard = true;
            try
            {
                var confirm = await DialogService.ShowMessageBox(
                    AppLabels.EventDiscardChangesTitle,
                    AppLabels.EventDiscardChangesMessage,
                    AppLabels.EventDiscardChangesConfirm,
                    cancelText: AppLabels.EventDiscardChangesStay);

                WriteDiagnostic($"CancelAsync: discard confirmation={confirm}");
                if (confirm != true)
                    return;
            }
            finally
            {
                _isConfirmingDiscard = false;
            }
        }

        MudDialog.Cancel();
        WriteDiagnostic("CancelAsync: dialog cancelled");
    }

    private bool HasUnsavedChanges()
    {
        if (_tagComposer is { HasUncommittedInput: true })
            return true;

        return _baselineFingerprint is not null
               && _viewModel.CreateStateFingerprint() != _baselineFingerprint;
    }

    private void WriteDiagnostic(string message)
    {
        var dateText = _viewModel.SelectedDate?.ToString("yyyy-MM-dd") ?? "null";
        var formValid = _form is not null && _form.IsValid;
        var dateHasErrors = _datePicker is not null && _datePicker.HasErrors;
        var line = $"{DateTimeOffset.UtcNow:O} {message}; titleLength={_viewModel.Title.Length}; titleEmpty={string.IsNullOrWhiteSpace(_viewModel.Title)}; selectedDate={dateText}; modelDisabled={_viewModel.IsDisabled}; formValid={formValid}; dateHasErrors={dateHasErrors}{Environment.NewLine}";

        lock (DiagnosticLogLock)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(DiagnosticLogPath)!);
            File.AppendAllText(DiagnosticLogPath, line);
        }
    }

    private void AdjustStartTime(int minutes)
    {
        if (_viewModel.StartTime.HasValue)
        {
            var newTime = _viewModel.StartTime.Value.Add(TimeSpan.FromMinutes(minutes));
            // Ensure time stays within 24-hour range
            if (newTime >= TimeSpan.Zero && newTime < TimeSpan.FromDays(1))
            {
                _viewModel.StartTime = newTime;
            }
        }
    }

    private void AdjustEndTime(int minutes)
    {
        if (_viewModel.EndTime.HasValue)
        {
            var newTime = _viewModel.EndTime.Value.Add(TimeSpan.FromMinutes(minutes));
            // Ensure time stays within 24-hour range
            if (newTime >= TimeSpan.Zero && newTime < TimeSpan.FromDays(1))
            {
                _viewModel.EndTime = newTime;
            }
        }
    }
}
