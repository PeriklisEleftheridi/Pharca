const elQ = document.getElementById("q");
const btnSearch = document.getElementById("btnSearch");
const status = document.getElementById("status");
const results = document.getElementById("results");
const details = document.getElementById("details");
const sellQty = document.getElementById("sellQty");
const btnSell = document.getElementById("btnSell");
const sellStatus = document.getElementById("sellStatus");
let selectedBrandId = null;
let selectedBrandName = null;

function esc(s) {
  return String(s ?? "").replace(/[&<>"']/g, (c) => ({
    "&": "&amp;",
    "<": "&lt;",
    ">": "&gt;",
    '"': "&quot;",
    "'": "&#39;",
  }[c]));
}

function setSelected(brandId, brandName) {
  selectedBrandId = brandId;
  selectedBrandName = brandName;
  btnSell.disabled = !selectedBrandId;
  sellStatus.textContent = selectedBrandId
    ? `Selected: ${selectedBrandName} (ID: ${selectedBrandId})`
    : "";
}

function renderResults(items) {
  if (!items || items.length === 0) {
    results.innerHTML = "<div class=\"muted\">No results found</div>";
    return;
  }

  const rows = items.map((x) => {
    const id = x.brandId ?? x.BrandId ?? x.id;
    const brandName = x.brandName ?? x.BrandName ?? "";
    const categoryName = x.categoryName ?? x.CategoryName ?? "";
    const ingredientName = x.ingredientName ?? x.IngredientName ?? "";
    const qty = x.quantity ?? x.Quantity ?? "";
    return `
      <div class="result-row">
        <button class="linklike" data-id="${esc(id)}" data-name="${esc(brandName)}">
          ${esc(brandName)}
        </button>
        <span class="pill">${esc(categoryName)}</span>
        <span class="pill">${esc(ingredientName)}</span>
        <span class="pill">Quantity: ${esc(qty)}</span>
      </div>
    `;
  }).join("");

  results.innerHTML = `<div class="result-list">${rows}</div>`;

  results.querySelectorAll("button[data-id]").forEach((b) => {
    b.addEventListener("click", async () => {
      const id = b.getAttribute("data-id");
      const name = b.getAttribute("data-name");
      setSelected(id, name);
      await loadDetails(id);
    });
  });
}

function renderDetails(d) {
  if (!d) {
    details.innerHTML = "<div class=\"muted\">No Details Found</div>";
    return;
  }

  const brandId = d.brandId ?? d.BrandId ?? "";
  const brandName = d.brandName ?? d.BrandName ?? "";
  const categoryName = d.categoryName ?? d.CategoryName ?? "";
  const qty = d.brandQuantity ?? d.BrandQuantity ?? "";
  const desc = d.brandDescription ?? d.BrandDescription ?? "";

  const ingredientName = d.ingredientName ?? d.IngredientName ?? "";
  const treatment = d.treatment ?? d.Treatment ?? "";
  const conditions = d.conditions ?? d.Conditions ?? "";
  const precautions = d.precautions ?? d.Precautions ?? "";
  const commonSE = d.commonSideEffects ?? d.CommonSideEffects ?? "";
  const seriousSE = d.seriousSideEffects ?? d.SeriousSideEffects ?? "";
  const important = d.important ?? d.Important ?? "";

  details.innerHTML = `
    <div>
      <div><strong>${esc(brandName)}</strong> <span class="muted">(ID: ${esc(brandId)})</span></div>
      <div class="muted">Category: ${esc(categoryName)} | Quantity: <strong>${esc(qty)}</strong></div>
      ${desc ? `<div class="card-inset"><div class="muted">Description</div><div>${esc(desc)}</div></div>` : ""}

      <div class="card-inset">
        <div class="muted">Ingredient</div>
        <div><strong>${esc(ingredientName)}</strong></div>
        ${treatment ? `<div><span class="muted"> <strong>Treatment:</strong>&nbsp;</span> ${esc(treatment)}</div>` : ""}
        ${conditions ? `<div><span class="muted"><strong>Conditions:</strong>&nbsp;</span> ${esc(conditions)}</div>` : ""}
        ${precautions ? `<div><span class="muted"><strong>Precautions:</strong>&nbsp;</span> ${esc(precautions)}</div>` : ""}
        ${commonSE ? `<div><span class="muted"><strong>Common Side Effects:</strong>&nbsp;</span> ${esc(commonSE)}</div>` : ""}
        ${seriousSE ? `<div><span class="muted"><strong>Serious Side Effects:</strong>&nbsp;</span> ${esc(seriousSE)}</div>` : ""}
        ${important ? `<div><span class="muted"><strong>Important:</strong>&nbsp;</span> ${esc(important)}</div>` : ""}
      </div>
    </div>
  `;
}

async function loadDetails(brandId) {
  details.innerHTML = "<div class=\"muted\">Loading Details...</div>";
  try {
    const r = await fetch(`/bff/brands/${encodeURIComponent(brandId)}/details`);
    if (r.status === 404) {
      details.innerHTML = "<div class=\"muted\">Brand Name is not found</div>";
      return;
    }
    if (!r.ok) throw new Error(`Details API error: ${r.status}`);
    const data = await r.json();
    renderDetails(data);
  } catch (e) {
    details.innerHTML = `<div class="muted">Error: ${esc(e.message || String(e))}</div>`;
  }
}

async function doSearch() {
  const q = String(elQ.value || "").trim();
  results.innerHTML = "";
  details.innerHTML = '<div class="muted">Choose a result to see details</div>';
  setSelected(null, null);

  if (!q) {
    status.textContent = "Enter text to search";
    return;
  }

  status.textContent = "Loading...";
  try {
    const r = await fetch(`/bff/search?q=${encodeURIComponent(q)}&limit=100`);
    if (!r.ok) throw new Error(`Search API error: ${r.status}`);
    const data = await r.json();
    status.textContent = `Found: ${data?.length ?? 0}`;
    renderResults(data);
  } catch (e) {
    status.textContent = `Error: ${e.message || String(e)}`;
  }
}

async function doSell() {
  sellStatus.textContent = "";
  if (!selectedBrandId) {
    sellStatus.textContent = "First choose a brand from the results.";
    return;
  }

  const qty = Number(sellQty.value || 0);
  if (!Number.isFinite(qty) || qty <= 0) {
    sellStatus.textContent = "Enter quantity > 0.";
    return;
  }

  btnSell.disabled = true;
  sellStatus.textContent = "Execute Sell...";
  try {
    const r = await fetch(`/bff/brands/${encodeURIComponent(selectedBrandId)}/sell`, {
      method: "POST",
      headers: { "content-type": "application/json" },
      body: JSON.stringify({ quantity: qty }),
    });

    const data = await r.json().catch(() => ({}));

    if (!r.ok) {
      const msg = data?.message || `Sell API error: ${r.status}`;
      throw new Error(msg);
    }

    sellStatus.textContent = `Completed: Sold ${data.sold ?? qty}. New Quantity: ${data.newQuantity ?? data.NewQuantity ?? "?"}`;
    // refresh details for updated qty
    await loadDetails(selectedBrandId);
  } catch (e) {
    sellStatus.textContent = `Error: ${e.message || String(e)}`;
  } finally {
    btnSell.disabled = false;
  }
}

btnSearch.addEventListener("click", doSearch);
elQ.addEventListener("keydown", (e) => {
  if (e.key === "Enter") doSearch();
});
btnSell.addEventListener("click", doSell);
