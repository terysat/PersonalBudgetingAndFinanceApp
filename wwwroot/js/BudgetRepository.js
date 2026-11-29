// BudgetRepository: a JavaScript class that communicates with the Budget REST API.
// Every method returns a Promise, so callers use "await".
export class BudgetRepository {
    #baseAddress;

    constructor(baseAddress) {
        this.#baseAddress = baseAddress; // e.g. "/api/budgets"
    }

    async #send(path = "", options = {}) {
        const response = await fetch(`${this.#baseAddress}${path}`, options);

        if (!response.ok) {
            const detail = await response.text();
            throw new Error(`HTTP ${response.status} ${response.statusText}: ${detail}`);
        }

        if (response.status === 204) return null;

        return response.json();
    }

    // Read budget spending progress
    // GET /api/budgets/{id}/progress
    readProgress(id) {
        return this.#send(`/${encodeURIComponent(id)}/progress`);
    }
}
