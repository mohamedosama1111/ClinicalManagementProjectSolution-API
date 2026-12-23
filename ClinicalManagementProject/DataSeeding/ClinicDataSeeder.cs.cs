using ClinicalManagementProject.Contexts;
using ClinicalManagementProject.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ClinicalManagementProject.DataSeeding
{
    public static class ClinicDataSeeder
    {
        public static async Task SeedAsync(ClinicDbContext dbContext, string filesPath, ILogger logger, CancellationToken ct = default)
        {
            if (!await dbContext.Clinics.AnyAsync(ct))
            {
                var clinics = LoadFromJson<Clinic>(filesPath, "clinics.json");
                dbContext.Clinics.AddRange(clinics);
                logger.LogInformation($"Seeded {clinics.Count} clinics");
            }
            if (!await dbContext.Doctors.AnyAsync(ct))
            {
                var doctors = LoadFromJson<Doctor>(filesPath, "doctors.json");
                dbContext.Doctors.AddRange(doctors);
                logger.LogInformation($"Seeded {doctors.Count} doctors");
            }
            if (!await dbContext.Patients.AnyAsync(ct))
            {
                var patients = LoadFromJson<Patient>(filesPath, "patients.json");
                dbContext.Patients.AddRange(patients);
                logger.LogInformation($"Seeded {patients.Count} patients");
            }
            if (dbContext.ChangeTracker.HasChanges())
                await dbContext.SaveChangesAsync(ct);
        }

        private static List<T> LoadFromJson<T>(string folder, string fileName)
        {
            var path = Path.Combine(folder, fileName);
            if (!File.Exists(path))
                throw new FileNotFoundException($"Seed file not found : {path}");

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            options.Converters.Add(new JsonStringEnumConverter());

            return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(path), options) ?? [];
        }
    }
}