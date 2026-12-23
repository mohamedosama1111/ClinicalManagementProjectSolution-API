using ClinicalManagementProject.Contexts;
using ClinicalManagementProject.Exceptions;
using ClinicalManagementProject.Profiles;
using ClinicalManagementProject.Repositories.Classes;
using ClinicalManagementProject.Repositories.Interfaces;
using ClinicalManagementProject.Services.Classes;
using ClinicalManagementProject.Services.Interfaces;
using ClinicalManagementProject.Validators.Patients;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace ClinicalManagementProject
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddDbContext<ClinicDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            builder.Services.AddAutoMapper(config =>
            {
                config.AddProfile(new MappingProfile());
            });

            #region Repositories
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            builder.Services.AddScoped<IDoctorRepository, DoctorRepository>();
            builder.Services.AddScoped<IAppointmentRepository, AppointmentRepository>();
            #endregion

            #region Services
            builder.Services.AddScoped<IClinicService, ClinicService>();
            builder.Services.AddScoped<IPatientService, PatientService>();
            builder.Services.AddScoped<IDoctorService, DoctorService>();
            builder.Services.AddScoped<IAppointmentService, AppointmentService>();
            #endregion

            builder.Services.AddExceptionHandler<GlobalExceptionHandler>().AddProblemDetails();

            builder.Services.AddValidatorsFromAssemblyContaining<CreatePatientDtoValidator>();

            var app = builder.Build();

            await app.MigrateAndSeedAsync();

            app.UseExceptionHandler();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();

            app.Run();
        }
    }
}