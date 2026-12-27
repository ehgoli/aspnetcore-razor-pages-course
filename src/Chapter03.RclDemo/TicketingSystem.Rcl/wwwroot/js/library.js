// ============================================================================
// Session 5, Chapter 3: RCL library JavaScript file
// This file is served at /_content/TicketingSystem.Rcl/js/library.js.
// Its simple job: flag successful loading on <html> and log a message to the browser console.
// ============================================================================
(function () {
    "use strict";

    document.documentElement.setAttribute("data-rcl-ready", "true");
    console.info("TicketingSystem.Rcl → library.js با موفقیت بارگذاری شد.");
})();
