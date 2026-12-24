window.futharkTrainer = {
    _handler: null,

    // Forwards the physical keyboard to the trainer. Enter on a focused button or link stays a click.
    attachKeys(dotnet) {
        this.detachKeys();
        this._handler = e => {
            if (e.ctrlKey || e.metaKey || e.altKey || e.repeat) return;
            const t = e.target;
            if (t && ["INPUT", "SELECT", "TEXTAREA"].includes(t.tagName)) return;
            if (e.key === "Enter" && t && ["BUTTON", "A"].includes(t.tagName)) return;
            if (e.key === "Enter" || (e.key.length === 1 && e.key !== " ")) {
                e.preventDefault();
                dotnet.invokeMethodAsync("OnPhysicalKey", e.key);
            }
        };
        document.addEventListener("keydown", this._handler);
    },

    detachKeys() {
        if (this._handler) document.removeEventListener("keydown", this._handler);
        this._handler = null;
    },

    async copy(text) {
        try { await navigator.clipboard.writeText(text); return true; } catch { return false; }
    },

    // Prints once the rune font has loaded, so the sheet never prints in a fallback.
    async printWhenReady() {
        await document.fonts.ready;
        window.print();
    },
};
