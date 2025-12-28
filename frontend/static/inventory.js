const elQ = document.getElementById("q");
const btnSearch = document.getElementById("btnSearch");
const status = document.getElementById("status");
const results = document.getElementById("results");

function esc(s) {
  return String(s ?? "").replace(/[&<>"']/g, (c) => ({
    "&": "&amp;",
    "<": "&lt;",
    ">": "&gt;",
    '"': "&quot;",
    "'": "&#39;",
  }[c]));
}

function render(items) {
  if (!items || items.length === 0) {
    results.innerHTML = "<div class=\"muted\">Nothing Found</div>";
    return;
  }

  const rows = items.map((x) => {
    const id = x.brandId ?? x.BrandId ?? x.id;
    const name = x.brandName ?? x.BrandName ?? "";
    const qty = x.quantity ?? x.Quantity ?? "";
    return `
      <tr>
        <td>${esc(name)}</td>
        <td><strong>${esc(qty)}</strong></td>
        <td class="row">
          <input class="qty" type="number" min="0" max="9999" step="1" placeholder="New Quantity" data-id="${esc(id)}" />
          <button class="btnUpdate" data-id="${esc(id)}" data-name="${esc(name)}">Update</button>
          <span class="mini-status muted" id="st-${esc(id)}"></span>
        </td>
      </tr>
    `;
  }).join("");

  results.innerHTML = `
    <table class="tbl">
      <thead>
        <tr><th>Brand</th><th>Quantity</th><th>Update</th></tr>
      </thead>
      <tbody>${rows}</tbody>
    </table>
  `;

  results.querySelectorAll(".btnUpdate").forEach((btn) => {
    btn.addEventListener("click", async () => {
      const id = btn.getAttribute("data-id");
      const name = btn.getAttribute("data-name");
      const input = results.querySelector(`input.qty[data-id="${CSS.escape(id)}"]`);
      const st = document.getElementById(`st-${id}`);
      const qty = Number(input?.value || NaN);

      st.textContent = "The range should be from 0 to 999 Range ";
      if (!Number.isFinite(qty) || qty < 0 || qty > 9999) {
        st.textContent = "Qty 0..9999";
        return;
      }

      btn.disabled = true;
      st.textContent = "Updating...";
      try {
        const r = await fetch(`/bff/inventory/brands/${encodeURIComponent(id)}`, {
          method: "PUT",
          headers: { "content-type": "application/json" },
          body: JSON.stringify({ quantity: qty }),
        });
        const data = await r.json().catch(() => ({}));
        if (!r.ok) throw new Error(data?.message || `Update error: ${r.status}`);

        st.textContent = `Completed → ${data.quantity ?? data.Quantity ?? qty}`;
     
        const row = btn.closest("tr");
        if (row) row.children[1].innerHTML = `<strong>${esc(data.quantity ?? data.Quantity ?? qty)}</strong>`;
      } catch (e) {
        st.textContent = `Error: ${e.message || String(e)}`;
      } finally {
        btn.disabled = false;
      }
    });
  });
}

async function doSearch() {
  const q = String(elQ.value || "").trim();
  results.innerHTML = "";
  if (!q) {
    status.textContent = "Enter Text To Search";
    return;
  }

  status.textContent = "Searching...";
  try {
    const r = await fetch(`/bff/inventory/search?q=${encodeURIComponent(q)}&limit=100`);
    if (!r.ok) throw new Error(`Inventory API error: ${r.status}`);
    const data = await r.json();
    status.textContent = `Found: ${data?.length ?? 0}`;
    render(data);
  } catch (e) {
    status.textContent = `Error: ${e.message || String(e)}`;
  }
}

btnSearch.addEventListener("click", doSearch);
elQ.addEventListener("keydown", (e) => {
  if (e.key === "Enter") doSearch();
});
