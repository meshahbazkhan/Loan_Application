var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

// // Correct Placement: Add services to the builder before the app is built.
builder.Services.AddHttpClient("LoanApiClient", client =>
{
    client.BaseAddress = new Uri("http://localhost:5099/"); 
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});
builder.Services.AddHttpClient("UserApiClient", client =>
{
    client.BaseAddress = new Uri("http://localhost:5099/"); 
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();