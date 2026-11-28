
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Net;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<CampusDbContext>(options =>
    options.UseSqlite("Data Source=campus.db"));

var app = builder.Build();

// Initialize database and seed sample data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CampusDbContext>();
    db.Database.EnsureCreated();

    if (!db.ServiceRequests.Any())
    {
        db.ServiceRequests.AddRange(
            new ServiceRequest
            {
                StudentName = "Aarav Patel",
                Category = "IT Support",
                Description = "Wi-Fi is not connecting in the library.",
                Status = "Pending"
            },
            new ServiceRequest
            {
                StudentName = "Diya Shah",
                Category = "Maintenance",
                Description = "Classroom projector needs checking.",
                Status = "In Progress"
            });

        db.SaveChanges();
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();

// ---------------------------------------------------------
// CSS
// ---------------------------------------------------------

string Css = """
<style>
:root {
    font-family: Inter, "Segoe UI", Arial, sans-serif;
    color: #202b3c;
    background: #f4f7fb;
}
* { box-sizing: border-box; }
body { margin: 0; }
.topbar {
    min-height: 72px;
    background: white;
    border-bottom: 1px solid #e7ebf2;
    display: flex;
    align-items: center;
    justify-content: space-between;
    padding: 16px max(calc((100% - 1120px)/2), 24px);
    gap: 24px;
    flex-wrap: wrap;
}
.brand {
    font-size: 20px;
    font-weight: 800;
    color: #19263b;
    text-decoration: none;
}
nav { display: flex; gap: 22px; flex-wrap: wrap; }
nav a {
    font-size: 14px;
    text-decoration: none;
    color: #586579;
    font-weight: 600;
}
nav a:hover { color: #4f46e5; }
.container {
    max-width: 1120px;
    margin: 38px auto;
    padding: 0 24px;
    min-height: calc(100vh - 160px);
}
.hero {
    background: linear-gradient(120deg,#202c50,#5145b7);
    color: white;
    padding: 36px 42px;
    border-radius: 22px;
    box-shadow: 0 14px 35px #28376c20;
}
.hero h1 { font-size: 32px; margin: 8px 0; }
.hero p { color: #e1e5f0; }
.eyebrow {
    font-size: 11px;
    font-weight: 800;
    letter-spacing: 2px;
    color: #8f9cfb;
}
.btn {
    display: inline-block;
    border: 0;
    border-radius: 9px;
    padding: 12px 17px;
    background: #5548d9;
    color: white;
    text-decoration: none;
    font-weight: 700;
    font-size: 14px;
    cursor: pointer;
}
.hero .btn { background: white; color: #37318d; margin-top: 10px; }
.stats {
    display: grid;
    grid-template-columns: repeat(3,1fr);
    gap: 18px;
    margin: 22px 0;
}
.stat, .panel {
    background: white;
    border: 1px solid #e8ecf3;
    border-radius: 16px;
    box-shadow: 0 5px 18px #293b6507;
}
.stat { padding: 22px 24px; }
.stat span { display: block; color: #738095; font-size: 13px; font-weight: 600; }
.stat strong { display: block; font-size: 32px; margin-top: 10px; }
.panel { padding: 24px; margin-bottom: 22px; }
.section-heading {
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 20px;
    margin-bottom: 18px;
}
.table-wrap { overflow-x: auto; }
table { border-collapse: collapse; width: 100%; font-size: 13px; }
th {
    text-align: left;
    color: #7c8798;
    font-size: 11px;
    text-transform: uppercase;
    letter-spacing: .7px;
    background: #f8f9fc;
}
td, th { padding: 15px 13px; border-bottom: 1px solid #edf0f5; }
td strong, td small { display: block; }
td small { color: #7e8999; margin-top: 5px; }
.status {
    display: inline-block;
    padding: 6px 10px;
    border-radius: 20px;
    font-size: 11px;
    font-weight: 800;
    white-space: nowrap;
}
.Pending { background: #fff1d9; color: #a96708; }
.InProgress { background: #e4edff; color: #315cbb; }
.Completed { background: #dff7eb; color: #147a52; }
.api-note {
    background: #eeedff;
    border: 1px solid #dedbff;
    border-radius: 12px;
    padding: 16px 19px;
    color: #514b85;
    font-size: 13px;
}
.page-heading { margin-bottom: 24px; }
.page-heading h1 { font-size: 32px; }
.form-panel { max-width: 680px; }
.field { margin-bottom: 20px; }
.field label { display: block; font-size: 13px; font-weight: 700; margin-bottom: 8px; }
.field input, .field select, .field textarea, .actions select {
    width: 100%;
    border: 1px solid #dce2ec;
    border-radius: 8px;
    padding: 12px;
    font: inherit;
    font-size: 14px;
    background: white;
    color: #293548;
}
.form-actions { display: flex; justify-content: flex-end; gap: 10px; margin-top: 24px; }
.btn-light { background: #eef0f6; color: #455066; }
.actions { display: flex; align-items: center; gap: 8px; flex-wrap: wrap; }
.actions form { display: flex; gap: 5px; align-items: center; }
.actions select { width: 125px; padding: 8px; font-size: 12px; }
.btn-small { padding: 9px 10px; font-size: 12px; }
.btn-danger {
    border: 0;
    border-radius: 8px;
    padding: 9px 10px;
    background: #fff0f0;
    color: #b52e3a;
    font-weight: 700;
    cursor: pointer;
}
.alert { padding: 12px 15px; background: #e1f8ec; color: #16764e; border-radius: 9px; margin-bottom: 16px; }
.validation { color: #b52e3a; font-size: 12px; }
footer {
    text-align: center;
    padding: 24px;
    color: #8b95a5;
    font-size: 12px;
    border-top: 1px solid #e8ecf3;
    background: white;
}
@media(max-width:700px) {
    .topbar { align-items: flex-start; flex-direction: column; padding: 18px 22px; }
    nav { gap: 14px; }
    .container { margin: 22px auto; padding: 0 15px; }
    .hero { padding: 27px 24px; }
    .stats { gap: 9px; }
    .stat { padding: 16px 12px; }
    .stat strong { font-size: 26px; }
    .stat span { font-size: 11px; }
    .panel { padding: 16px; }
}
</style>
""";

// ---------------------------------------------------------
// HTML layout helper
// ---------------------------------------------------------

string Layout(string title, string body)
{
    return $$"""
    <!DOCTYPE html>
    <html lang="en">
    <head>
        <meta charset="utf-8">
        <meta name="viewport" content="width=device-width, initial-scale=1">
        <title>{{title}} - Smart Campus</title>
        {{Css}}
    </head>
    <body>
        <header class="topbar">
            <a class="brand" href="/">Smart Campus</a>
            <nav>
                <a href="/">Dashboard</a>
                <a href="/requests">Service Requests</a>
                <a href="/requests/create">New Request</a>
                <a href="/api/requests" target="_blank">API JSON</a>
            </nav>
        </header>
        <main class="container">
            {{body}}
        </main>
        <footer>Smart Campus Service Portal · ASP.NET Core + SQLite + REST API</footer>
    </body>
    </html>
    """;
}

// HTML encoding helper
string E(string? value) => WebUtility.HtmlEncode(value ?? "");

// ---------------------------------------------------------
// Dashboard
// ---------------------------------------------------------

app.MapGet("/", async (CampusDbContext db) =>
{
    var total = await db.ServiceRequests.CountAsync();
    var pending = await db.ServiceRequests.CountAsync(r => r.Status == "Pending");
    var completed = await db.ServiceRequests.CountAsync(r => r.Status == "Completed");

    var recent = await db.ServiceRequests
        .OrderByDescending(r => r.CreatedAt)
        .Take(5)
        .ToListAsync();

    string rows = "";

    foreach (var r in recent)
    {
        rows += $"""
        <tr>
            <td><strong>{E(r.StudentName)}</strong><small>#{r.Id} · {E(r.Description)}</small></td>
            <td>{E(r.Category)}</td>
            <td>{r.CreatedAt:dd MMM yyyy}</td>
            <td><span class="status {r.Status.Replace(" ", "")}">{E(r.Status)}</span></td>
        </tr>
        """;
    }

    string body = $$"""
    <section class="hero">
        <p class="eyebrow">CAMPUS SERVICES</p>
        <h1>Good day!</h1>
        <p>Raise a request, track progress, and keep campus services moving.</p>
        <a class="btn" href="/requests/create">Create a request</a>
    </section>

    <div class="stats">
        <div class="stat"><span>Total requests</span><strong>{{total}}</strong></div>
        <div class="stat"><span>Pending</span><strong>{{pending}}</strong></div>
        <div class="stat"><span>Completed</span><strong>{{completed}}</strong></div>
    </div>

    <section class="panel">
        <div class="section-heading">
            <div><h2>Recent requests</h2><p>Latest service activity</p></div>
            <a href="/requests">View all →</a>
        </div>
        {{(recent.Count > 0 ? $"""
        <div class="table-wrap">
            <table>
                <thead><tr><th>Request</th><th>Category</th><th>Submitted</th><th>Status</th></tr></thead>
                <tbody>{rows}</tbody>
            </table>
        </div>
        """ : "<p>No requests yet. Create the first one.</p>")}}
    </section>

    <div class="api-note">
        <strong>For practical demonstration:</strong>
        REST API available at <code>/api/requests</code>.
        Open it to view database records as JSON.
    </div>
    """;

    return Results.Content(Layout("Dashboard", body), "text/html");
});

// ---------------------------------------------------------
// View all requests
// ---------------------------------------------------------

app.MapGet("/requests", async (CampusDbContext db, HttpContext context) =>
{
    var requests = await db.ServiceRequests
        .OrderByDescending(r => r.CreatedAt)
        .ToListAsync();

    string message = context.Request.Query["message"].ToString();

    string rows = "";

    foreach (var r in requests)
    {
        rows += $$"""
        <tr>
            <td><strong>{{E(r.StudentName)}}</strong><small>#{{r.Id}} · {{E(r.Description)}}</small></td>
            <td>{{E(r.Category)}}</td>
            <td>{{r.CreatedAt:dd MMM, hh:mm tt}}</td>
            <td><span class="status {{r.Status.Replace(" ", "")}}">{{E(r.Status)}}</span></td>
            <td>
                <div class="actions">
                    <form action="/requests/update-status" method="post">
                        <input type="hidden" name="id" value="{{r.Id}}">
                        <select name="status">
                            <option {{(r.Status == "Pending" ? "selected" : "")}}>Pending</option>
                            <option {{(r.Status == "In Progress" ? "selected" : "")}}>In Progress</option>
                            <option {{(r.Status == "Completed" ? "selected" : "")}}>Completed</option>
                        </select>
                        <button class="btn btn-small" type="submit">Save</button>
                    </form>
                    <form action="/requests/delete" method="post"
                          onsubmit="return confirm('Delete this request?')">
                        <input type="hidden" name="id" value="{{r.Id}}">
                        <button class="btn-danger" type="submit">Delete</button>
                    </form>
                </div>
            </td>
        </tr>
        """;
    }

    string body = $$"""
    <div class="page-heading">
        <p class="eyebrow">CAMPUS SERVICES</p>
        <h1>Service requests</h1>
        <p>Review requests and update their status.</p>
        <a class="btn" href="/requests/create">New request</a>
    </div>

    {{(string.IsNullOrWhiteSpace(message) ? "" : $"<div class='alert'>{E(message)}</div>")}}

    <section class="panel">
        <div class="table-wrap">
            <table>
                <thead>
                    <tr><th>Student / Description</th><th>Category</th><th>Created</th><th>Status</th><th>Actions</th></tr>
                </thead>
                <tbody>{{rows}}</tbody>
            </table>
        </div>
        {{(requests.Count == 0 ? "<p>No requests found.</p>" : "")}}
    </section>
    """;

    return Results.Content(Layout("Service Requests", body), "text/html");
});

// ---------------------------------------------------------
// Create request - GET
// ---------------------------------------------------------

app.MapGet("/requests/create", () =>
{
    string body = """
    <div class="page-heading">
        <p class="eyebrow">CAMPUS SERVICES</p>
        <h1>Submit a request</h1>
        <p>Tell us what needs attention.</p>
    </div>

    <section class="panel form-panel">
        <form action="/requests/create" method="post">
            <div class="field">
                <label for="StudentName">Student name</label>
                <input id="StudentName" name="StudentName" maxlength="80" required placeholder="e.g. Aarav Patel">
            </div>

            <div class="field">
                <label for="Category">Category</label>
                <select id="Category" name="Category" required>
                    <option>IT Support</option>
                    <option>Maintenance</option>
                    <option>Library</option>
                    <option>Hostel</option>
                    <option>Transport</option>
                    <option>Other</option>
                </select>
            </div>

            <div class="field">
                <label for="Description">Description</label>
                <textarea id="Description" name="Description" rows="4" maxlength="500" required placeholder="Describe the issue..."></textarea>
            </div>

            <div class="form-actions">
                <a class="btn btn-light" href="/requests">Cancel</a>
                <button class="btn" type="submit">Submit request →</button>
            </div>
        </form>
    </section>
    """;

    return Results.Content(Layout("New Request", body), "text/html");
});

// ---------------------------------------------------------
// Create request - POST
// ---------------------------------------------------------

app.MapPost("/requests/create", async (
    [FromForm] ServiceRequest request,
    CampusDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(request.StudentName) ||
        string.IsNullOrWhiteSpace(request.Category) ||
        string.IsNullOrWhiteSpace(request.Description))
    {
        return Results.Redirect("/requests/create");
    }

    if (request.StudentName.Length > 80 || request.Description.Length > 500)
        return Results.Redirect("/requests/create");

    request.Id = 0;
    request.Status = "Pending";
    request.CreatedAt = DateTime.Now;

    db.ServiceRequests.Add(request);
    await db.SaveChangesAsync();

    return Results.Redirect("/requests?message=" +
        Uri.EscapeDataString("Service request submitted successfully."));
});

// ---------------------------------------------------------
// Update status
// ---------------------------------------------------------

app.MapPost("/requests/update-status", async (
    int id,
    [FromForm] string status,
    CampusDbContext db) =>
{
    var allowed = new[] { "Pending", "In Progress", "Completed" };

    if (!allowed.Contains(status))
        return Results.BadRequest("Invalid status.");

    var request = await db.ServiceRequests.FindAsync(id);

    if (request is null)
        return Results.NotFound();

    request.Status = status;
    await db.SaveChangesAsync();

    return Results.Redirect("/requests?message=" +
        Uri.EscapeDataString("Request status updated."));
});

// ---------------------------------------------------------
// Delete request
// ---------------------------------------------------------

app.MapPost("/requests/delete", async (int id, CampusDbContext db) =>
{
    var request = await db.ServiceRequests.FindAsync(id);

    if (request is not null)
    {
        db.ServiceRequests.Remove(request);
        await db.SaveChangesAsync();
    }

    return Results.Redirect("/requests");
});

// ---------------------------------------------------------
// REST API - Get all requests
// GET /api/requests
// ---------------------------------------------------------

app.MapGet("/api/requests", async (CampusDbContext db) =>
{
    return await db.ServiceRequests
        .OrderByDescending(r => r.CreatedAt)
        .ToListAsync();
});

// ---------------------------------------------------------
// REST API - Get request by ID
// GET /api/requests/{id}
// ---------------------------------------------------------

app.MapGet("/api/requests/{id:int}", async (int id, CampusDbContext db) =>
{
    var request = await db.ServiceRequests.FindAsync(id);

    return request is null
        ? Results.NotFound()
        : Results.Ok(request);
});

// ---------------------------------------------------------
// REST API - Create request using JSON
// POST /api/requests
// ---------------------------------------------------------

app.MapPost("/api/requests", async (
    [FromBody] ServiceRequest request,
    CampusDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(request.StudentName) ||
        string.IsNullOrWhiteSpace(request.Category) ||
        string.IsNullOrWhiteSpace(request.Description))
    {
        return Results.BadRequest("StudentName, Category and Description are required.");
    }

    if (request.StudentName.Length > 80 || request.Description.Length > 500)
        return Results.BadRequest("Input length exceeds allowed limit.");

    request.Id = 0;
    request.Status = "Pending";
    request.CreatedAt = DateTime.Now;

    db.ServiceRequests.Add(request);
    await db.SaveChangesAsync();

    return Results.Created($"/api/requests/{request.Id}", request);
});

// ---------------------------------------------------------
// Database model
// ---------------------------------------------------------

app.Run();

// ---------------------------------------------------------
// Model
// ---------------------------------------------------------

public class ServiceRequest
{
    public int Id { get; set; }

    [Required]
    [StringLength(80)]
    [Display(Name = "Student name")]
    public string StudentName { get; set; } = "";

    [Required]
    public string Category { get; set; } = "IT Support";

    [Required]
    [StringLength(500)]
    public string Description { get; set; } = "";

    public string Status { get; set; } = "Pending";

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

// ---------------------------------------------------------
// EF Core DbContext
// ---------------------------------------------------------

public class CampusDbContext(DbContextOptions<CampusDbContext> options)
    : DbContext(options)
{
    public DbSet<ServiceRequest> ServiceRequests => Set<ServiceRequest>();
}
