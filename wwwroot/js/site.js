// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

const searchForm = document.getElementById("deals-search-form");
const dealsGrid = document.getElementById("deals-grid");
const loadingMessage = document.getElementById("deals-loading-message");

function showDealsLoading() {
    if (!dealsGrid || !loadingMessage) return;

    document.getElementById("deals-empty-state")?.classList.add("d-none");
    loadingMessage.classList.remove("d-none");
    dealsGrid.classList.remove("d-none");
    dealsGrid.setAttribute("aria-busy", "true");
    dealsGrid.innerHTML = Array.from({ length: 6 }, () => `
        <div class="col">
            <article class="card h-100 placeholder-glow" aria-hidden="true">
                <span class="placeholder w-100 bg-secondary" style="height: 200px;"></span>
                <div class="card-body text-center">
                    <span class="placeholder col-9 mb-3"></span>
                    <span class="placeholder col-5"></span>
                </div>
            </article>
        </div>`).join("");
}

searchForm?.addEventListener("submit", showDealsLoading);

document.querySelector("nav[aria-label='Paginação de ofertas']")
    ?.addEventListener("click", (event) => {
        const link = event.target.closest("a.page-link");
        if (link && !link.closest(".page-item")?.classList.contains("disabled")) {
            showDealsLoading();
        }
    });
