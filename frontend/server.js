import express from "express";
import path from "path";
import { fileURLToPath } from "url";

const __filename = fileURLToPath(import.meta.url);
const __dirname = path.dirname(__filename);

const app = express();

app.use(express.json());
app.use("/static", express.static(path.join(__dirname, "static")));

app.set("view engine", "ejs");
app.set("views", path.join(__dirname, "views"));

const port = process.env.PORT || 3000;

const SERVICE = {
  searchApi: process.env.SEARCH_API_URL || "http://localhost:5101",
  detailsApi: process.env.DETAILS_API_URL || "http://localhost:5102",
  salesApi: process.env.SALES_API_URL || "http://localhost:5103",
  inventoryApi: process.env.INVENTORY_API_URL || "http://localhost:5104",
};

async function proxyJson(req, res, url, init = {}) {
  try {
    const r = await fetch(url, {
      method: init.method || "GET",
      headers: {
        "content-type": "application/json",
        ...(init.headers || {}),
      },
      body: init.body,
    });

    const text = await r.text();
    res.status(r.status);

   
    try {
      return res.json(JSON.parse(text));
    } catch {
      return res.send(text);
    }
  } catch (err) {
    console.error("Proxy error:", err);
    return res
      .status(502)
      .json({ message: "Bad gateway", detail: String(err?.message || err) });
  }
}


app.get("/", (req, res) => res.render("index"));
app.get("/inventory", (req, res) => res.render("inventory"));


app.get("/bff/search", async (req, res) => {
  const q = String(req.query.q || "").trim();
  const limit = String(req.query.limit || "100");
  const url = `${SERVICE.searchApi}/api/search?q=${encodeURIComponent(
    q
  )}&limit=${encodeURIComponent(limit)}`;
  return proxyJson(req, res, url);
});

app.get("/bff/brands/:id/details", async (req, res) => {
  const id = req.params.id;
  const url = `${SERVICE.detailsApi}/api/brands/${encodeURIComponent(
    id
  )}/details`;
  return proxyJson(req, res, url);
});

app.post("/bff/brands/:id/sell", async (req, res) => {
  const id = req.params.id;
  const url = `${SERVICE.salesApi}/api/brands/${encodeURIComponent(id)}/sell`;
  return proxyJson(req, res, url, {
    method: "POST",
    body: JSON.stringify(req.body || {}),
  });
});

app.get("/bff/inventory/search", async (req, res) => {
  const q = String(req.query.q || "").trim();
  const limit = String(req.query.limit || "100");
  const url = `${SERVICE.inventoryApi}/api/inventory/search?q=${encodeURIComponent(
    q
  )}&limit=${encodeURIComponent(limit)}`;
  return proxyJson(req, res, url);
});

app.put("/bff/inventory/brands/:id", async (req, res) => {
  const id = req.params.id;
  const url = `${SERVICE.inventoryApi}/api/inventory/brands/${encodeURIComponent(
    id
  )}`;
  return proxyJson(req, res, url, {
    method: "PUT",
    body: JSON.stringify(req.body || {}),
  });
});

app.get("/health", (req, res) => res.json({ status: "OK" }));

app.listen(port, () => {
  console.log(`Frontend running on http://localhost:${port}`);
  console.log("Internal API config:", SERVICE);
});
