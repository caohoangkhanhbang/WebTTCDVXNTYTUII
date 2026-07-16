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

//1. Cho phép truy cập từ Angular Client bằng cách sử dụng CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularClient",
        policy => policy.WithOrigins("http://localhost:4200") // Địa chỉ Angular 
                        .AllowAnyMethod()                     // Cho phép GET, POST, PUT, DELETE...
                        .AllowAnyHeader());                    // Cho phép các Header gửi lên
});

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
app.UseStaticFiles();

app.UseAuthorization();

app.MapControllers();

app.Run();
