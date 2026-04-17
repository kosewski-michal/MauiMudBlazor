# Manual Android notification tests

Scenarios to verify on an Android device or emulator.
Before testing, make sure app notifications are enabled.

## Permissions

- [ ] Android 13+: the app requests notification permission and handles denial correctly.
- [ ] After changing permission in app settings, the new state is detected.
- [ ] Android 12+: exact alarm access is checked before scheduling.

## Delivery and sync

- [ ] A test notification appears when the app is in the foreground, in the background, and when the screen is locked.
- [ ] An event reminder appears at the scheduled time.
- [ ] Editing an event updates scheduled reminders; deleting it cancels them.
- [ ] Recurring events have separate reminders without duplicates.
- [ ] Restarting the app or device does not lose or duplicate reminders.
- [ ] Time zone changes and battery saver restrictions do not cause app errors.

## Error handling

- [ ] Denied or missing permissions show a clear message.
- [ ] Operations clear the busy UI state even after an error.
- [ ] Logs do not contain sensitive data.
