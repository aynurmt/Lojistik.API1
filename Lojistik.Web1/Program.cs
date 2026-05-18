var builder = WebApplication.CreateBuilder(args);

// 1. MVC Servislerini Ekle
builder.Services.AddControllersWithViews();

// 2. API'ye baðlanabilmek için HttpClient fabrikasýný ekle (BU SATIR KRÝTÝK!)
builder.Services.AddHttpClient();

var app = builder.Build();

// 3. Hata ve Geliþtirme Ortamý Ayarlarý
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // Varsayýlan HSTS deðeri 30 gündür.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// 4. Sayfa Yönlendirme (Route) Ayarý
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();