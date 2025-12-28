using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

// Redis Bağlantısı (Kubernetes'ten gelecek ayar)
var redisString = builder.Configuration["RedisConnection"] ?? "localhost:6379";
var redis = ConnectionMultiplexer.Connect(redisString);
builder.Services.AddSingleton<IConnectionMultiplexer>(redis);

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHealthChecks();

var app = builder.Build();

app.MapHealthChecks("/health");

// Endpoint: Not Ekle
app.MapPost("/notlar", async (IConnectionMultiplexer redis, string not) =>
{
    var db = redis.GetDatabase();
    await db.StringSetAsync(Guid.NewGuid().ToString(), not);
    return Results.Ok("Not kaydedildi!");
});

// Endpoint: Notları Getir
app.MapGet("/notlar", async (IConnectionMultiplexer redis) =>
{
    var db = redis.GetDatabase();
    var keys = redis.GetServer(redis.GetEndPoints().First()).Keys();
    var notlar = new List<string>();

    foreach (var key in keys)
    {
        var val = await db.StringGetAsync(key);
        notlar.Add(val.ToString());
    }
    return notlar;
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
