import { Dialog, cancelDialogButton } from "@serenity-is/corelib";

export function noteDialog(title: string, fieldLabel: string, action: string, save: (note: string) => PromiseLike<unknown>) {
    const input = <textarea class="form-control" required maxlength={1000} rows={4}></textarea> as HTMLTextAreaElement;
    let saving = false;
    new Dialog({
        title,
        size: "md",
        element: body => body.append(<label class="d-grid gap-2">{fieldLabel}{input}</label>),
        onOpen: () => input.focus(),
        buttons: [cancelDialogButton(), {
            text: action,
            cssClass: action === "Reject" ? "btn-danger" : "btn-primary",
            result: "saved",
            click: async (): Promise<void | false> => {
                if (saving)
                    return false;

                input.setCustomValidity(input.value.trim() ? "" : "Enter a note.");
                if (!input.reportValidity())
                    return false;

                saving = true;
                try {
                    await save(input.value.trim());
                } catch {
                    return false;
                } finally {
                    saving = false;
                }
            }
        }]
    });
}
