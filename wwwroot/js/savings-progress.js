
(() => {

    "use strict";

    /* ==========================================
             SECTION 1: PAGE ELEMENTS
       ========================================== */

    const panel =
        document.getElementById("savings-refresh");

    const button =
        document.getElementById("refresh-progress");

    const content =
        document.getElementById("progress-content");

    const status =
        document.getElementById("progress-status");

    const error =
        document.getElementById("progress-error");

    // Verify that the required elements exist.
    if (!panel || !button || !content ||
        !status || !error) {

        return;
    }

    /* ==========================================
          SECTION 2: REFRESH SAVINGS PROGRESS
       ========================================== */

    async function refreshProgress() {

        // Prevent duplicate requests.
        if (button.disabled) {

            return;
        }

        /* ======================================
                   LOADING STATE
           ====================================== */

        // Disable the refresh button.
        button.disabled = true;

        // Mark the content as loading.
        content.setAttribute(
            "aria-busy",
            "true"
        );

        // Display the loading message.
        status.textContent =
            "Loading savings progress...";

        // Hide any previous errors.
        error.hidden = true;
        error.textContent = "";

        /* ======================================
                   REQUEST TIMEOUT
           ====================================== */

        const controller =
            new AbortController();

        const timeout = setTimeout(
            () => controller.abort(),
            15000
        );

        try {

            /* ==================================
                      FETCH REQUEST
               ================================== */

            const response = await fetch(
                panel.dataset.url,
                {
                    method: "GET",

                    credentials: "same-origin",

                    cache: "no-store",

                    headers: {
                        "Accept": "text/html"
                    },

                    signal: controller.signal
                }
            );

            /* ==================================
                   AUTHENTICATION ERRORS
               ================================== */

            if (
                response.redirected ||
                response.status === 401 ||
                response.status === 403
            ) {

                throw new Error(
                    "Your session may have expired. " +
                    "Sign in again and retry."
                );
            }

            /* ==================================
                       FAILED REQUESTS
               ================================== */

            if (!response.ok) {

                throw new Error(
                    "Unable to refresh savings progress. " +
                    "Please try again."
                );
            }

            // Verify that the expected partial view
            // was returned by the server.
            if (
                response.headers.get(
                    "X-Savings-Progress"
                ) !== "1"
            ) {

                throw new Error(
                    "Unexpected server response. " +
                    "Please try again."
                );
            }

            /* ==================================
                     RETRIEVE UPDATED DATA
               ================================== */

            const html = await response.text();

            /* ==================================
                      EMPTY RESPONSE
               ================================== */

            if (!html.trim()) {

                throw new Error(
                    "The server returned an empty response. " +
                    "Please retry."
                );
            }

            /* ==================================
                    UPDATE PAGE CONTENT
               ================================== */

            // Replace only the savings progress section.
            // This updates totals, percentages,
            // progress bars, and goal status.
            content.innerHTML = html;

            /* ==================================
                       SUCCESS STATE
               ================================== */

            status.textContent =
                "Savings progress updated.";

        } catch (exception) {

            /* ==================================
                       ERROR HANDLING
               ================================== */

            // Remove the loading message.
            status.textContent = "";

            if (exception.name === "AbortError") {

                error.textContent =
                    "The request timed out. " +
                    "Please try again.";

            } else if (exception instanceof TypeError) {

                error.textContent =
                    "Network error. Check your " +
                    "connection and try again.";

            } else {

                error.textContent =
                    exception.message;
            }

            // Display the error message.
            error.hidden = false;

            // Preserve existing savings information
            // when a request fails.

        } finally {

            /* ==================================
                       RESTORE CONTROLS
               ================================== */

            // Clear the request timeout.
            clearTimeout(timeout);

            // Re-enable the refresh button.
            button.disabled = false;

            // Remove the loading state.
            content.setAttribute(
                "aria-busy",
                "false"
            );
        }
    }

    /* ==========================================
              SECTION 3: EVENT LISTENER
       ========================================== */

    // Refresh savings progress when clicked.
    button.addEventListener(
        "click",
        refreshProgress
    );

})();
