namespace Server
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllers();

            // הגדרת CORS
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAllOrigins", builder =>
                {
                    builder.AllowAnyOrigin()   // מאפשר לכל מקור לגשת
                           .AllowAnyMethod()   // מאפשר כל שיטה (GET, POST וכו')
                           .AllowAnyHeader();  // מאפשר כל כותרת
                });
            });

            // Swagger/OpenAPI
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            // הפעלת CORS
            app.UseCors("AllowAllOrigins"); // חייבים לקרוא לפונקציה הזו כדי לאפשר את ה-CORS

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
