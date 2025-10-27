using Microsoft.EntityFrameworkCore;
using ShopProject.Data;

var builder = WebApplication.CreateBuilder(args);

// ----------------------------
// 1️⃣ Thêm các dịch vụ cần thiết
// ----------------------------
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ----------------------------
// 2️⃣ Kết nối Database
// ----------------------------
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ----------------------------
// 3️⃣ Bật CORS (cho phép frontend gọi API)
// ----------------------------
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin()     
              .AllowAnyMethod()     
              .AllowAnyHeader()); 
});

// ----------------------------
// 4️⃣ Build app
// ----------------------------
var app = builder.Build();

// ----------------------------
// 5️⃣ Cấu hình middleware
// ----------------------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Cho phép CORS
app.UseCors("AllowAll");

app.UseAuthorization();

// Map controller API
app.MapControllers();

// ----------------------------
// 6️⃣ Chạy ứng dụng
// ----------------------------
app.UseStaticFiles();
app.Run();
