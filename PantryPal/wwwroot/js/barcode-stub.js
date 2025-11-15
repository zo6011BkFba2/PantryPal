// wwwroot/js/barcode-stub.js
// Minimal, friendly fake scanner. Replace with a real SDK later.
window.ppBarcode = {
    async scan() {
        // Simulate a small prompt; swap with camera/scanner integration down the road
        const codes = [
            "036000291452", // Coca-Cola example (fake)
            "049000042516", // Diet Coke example (fake)
            "041302000153", // Whole Milk (fake)
            "000000000000"  // Sample
        ];
        const picked = codes[Math.floor(Math.random() * codes.length)];
        try {
            // Mild UX hint via toast if available
            if (typeof window.ppNotify === "function") {
                window.ppNotify(`Scanned: ${picked}`, "Info", 1600);
            }
        } catch { }
        return picked;
    }
};
