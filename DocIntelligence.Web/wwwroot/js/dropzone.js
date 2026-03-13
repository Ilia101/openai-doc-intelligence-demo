// DocIntelligence — JS interop helpers

// Programmatically click the hidden InputFile element
window.triggerFileInput = (elementId) => {
    const el = document.getElementById(elementId);
    if (el) el.click();
};

// Auto-scroll the live log to the bottom as new lines arrive
window.scrollLogToBottom = (elementId) => {
    const el = document.getElementById(elementId);
    if (el) el.scrollTop = el.scrollHeight;
};
