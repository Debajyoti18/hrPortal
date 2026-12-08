namespace HrPortal.Hr;

internal static class WorkflowNote
{
    internal static string Required(string? value)
    {
        var note = value?.Trim();
        if (string.IsNullOrEmpty(note) || note.Length > 1000)
            throw new ValidationError("NoteRequired", "Enter a note of 1 to 1,000 characters.");

        return note;
    }
}
