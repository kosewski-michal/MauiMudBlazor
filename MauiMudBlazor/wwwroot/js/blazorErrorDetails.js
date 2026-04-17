(function () {
    const original = console.error.bind(console);

    function formatArg(value) {
        if (value instanceof Error)
            return value.stack || value.message;
        if (typeof value === "string")
            return value;
        try {
            return JSON.stringify(value);
        } catch {
            return String(value);
        }
    }

    console.error = function () {
        const text = Array.from(arguments).map(formatArg).join("\n");
        original.apply(console, arguments);
        queueMicrotask(function () {
            const ui = document.getElementById("blazor-error-ui");
            if (!ui || ui.style.display !== "block" || !text)
                return;

            const details = document.getElementById("blazor-error-details");
            if (!details)
                return;

            details.value = details.value ? details.value + "\n\n" + text : text;
        });
    };

    document.addEventListener("DOMContentLoaded", function () {
        const copyButton = document.getElementById("blazor-error-copy");
        const details = document.getElementById("blazor-error-details");
        if (!copyButton || !details)
            return;

        copyButton.addEventListener("click", function () {
            const text = details.value;
            if (!text)
                return;

            const fallbackCopy = function () {
                details.focus();
                details.select();
                document.execCommand("copy");
            };

            if (navigator.clipboard && navigator.clipboard.writeText) {
                navigator.clipboard.writeText(text).catch(fallbackCopy);
                return;
            }

            fallbackCopy();
        });
    });
})();
