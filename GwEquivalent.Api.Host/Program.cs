using GwEquivalent.Api.Host;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddEnvironmentVariables();
builder.Services.ConfigureServices(builder.Configuration, builder.Environment);

var app = builder.Build();

var supabase = app.Services.GetRequiredService<Supabase.Client>();
await supabase.InitializeAsync();

app.Services.ResetDatabase();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseCors(cors =>
{
    var corsUrls = new List<string>();
    builder.Configuration.GetSection("cors").Bind(corsUrls);
    cors.AllowAnyHeader();
    cors.AllowAnyMethod();
    if (!corsUrls.Any())
    {
        cors.AllowAnyOrigin();
        return;
    }

    cors.AllowCredentials();
    cors.WithOrigins(corsUrls.ToArray());
});

app.UseAuthentication();   
app.UseAuthorization();

app.UseSwagger();
app.UseSwaggerUI();
app.UseStaticFiles();
app.MapEndpoints();

app.Run();

