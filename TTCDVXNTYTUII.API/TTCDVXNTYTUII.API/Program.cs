using Microsoft.Extensions.FileProviders;
using TTCDVXNTYTUII.API.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Dòng này giúp giữ nguyên tên thuộc tính (Property) của class như lúc khai báo để truyền api
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
    });
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSingleton<IConnectionService, ConnectionService>();
builder.Services.AddScoped<IManipulationDB, ManipulationDB>();

//1. Cho phép truy cập từ Angular Client bằng cách sử dụng CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularClient",
        policy => policy.WithOrigins("http://localhost:4200") // Địa chỉ Angular 
                        .AllowAnyMethod()                     // Cho phép GET, POST, PUT, DELETE...
                        .AllowAnyHeader());                    // Cho phép các Header gửi lên
});

// Cấu hình thư mục lưu ảnh tải lên bên ngoài thư mục chứa code 
var uploadsFolderPath = Path.Combine(Directory.GetCurrentDirectory(), "..", "uploads-folder");

// Tự động tạo thư mục nếu chưa tồn tại
if (!Directory.Exists(uploadsFolderPath))
{
    Directory.CreateDirectory(uploadsFolderPath);
}

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

//2. Cho phép truy cập từ Angular Client bằng cách sử dụng CORS
app.UseCors("AllowAngularClient");

app.UseHttpsRedirection();

//Cho phép truy cập vào thư mục wwwroot để phục vụ các tệp tĩnh (như hình ảnh, CSS, JS)
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(uploadsFolderPath),
    RequestPath = "/cdn" // Client sẽ truy cập qua URL: https://your-domain.com/cdn/my-image.jpg
});

app.UseAuthorization();

app.MapControllers();

app.Run();
