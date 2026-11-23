using Microsoft.EntityFrameworkCore;
using Ordinace.Domain.Entities;
using Ordinace.Domain.Enums;

namespace Ordinace.Persistence;

public static class DataSeeder
{
    public static async Task SeedAsync(OrdinaceDbContext db)
    {
        // 1. Workplace
        if (!await db.Workplaces.AnyAsync())
        {
            var workplace = new Workplace
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Name = "Ordinace Na Vyhlídce",
                Address = "Vyhlídková 124/8, 500 03 Hradec Králové",
                IsActive = true
            };
            await db.Workplaces.AddAsync(workplace);
            await db.SaveChangesAsync();
        }

        var defaultWorkplaceId = Guid.Parse("11111111-1111-1111-1111-111111111111");

        // 2. Doctors
        var doc1Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
        var doc2Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
        var doc3Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc");

        if (!await db.Doctors.AnyAsync())
        {
            var doctors = new List<Doctor>
            {
                new()
                {
                    Id = doc1Id,
                    FirstName = "Jana",
                    LastName = "Hrubá",
                    Title = "MUDr.",
                    Phone = "+420 495 111 001",
                    Email = "hruba@ordinace-navyhlidce.cz",
                    ColorCode = "#2563eb", // Royal blue
                    IsActive = true
                },
                new()
                {
                    Id = doc2Id,
                    FirstName = "Petr",
                    LastName = "Svoboda",
                    Title = "MUDr.",
                    Phone = "+420 495 111 002",
                    Email = "svoboda@ordinace-navyhlidce.cz",
                    ColorCode = "#059669", // Emerald green
                    IsActive = true
                },
                new()
                {
                    Id = doc3Id,
                    FirstName = "Eva",
                    LastName = "Novotná",
                    Title = "MUDr.",
                    Phone = "+420 495 111 003",
                    Email = "novotna@ordinace-navyhlidce.cz",
                    ColorCode = "#7c3aed", // Violet
                    IsActive = true
                }
            };

            await db.Doctors.AddRangeAsync(doctors);
            await db.SaveChangesAsync();

            // Doctor Working Hours (1 = Monday ... 5 = Friday)
            var workingHours = new List<DoctorWorkingHours>
            {
                // MUDr. Jana Hrubá: Po, St 07:30-13:00, Pá 07:30-12:30
                new() { DoctorId = doc1Id, WorkplaceId = defaultWorkplaceId, DayOfWeek = 1, StartTime = new TimeOnly(7, 30), EndTime = new TimeOnly(13, 0) },
                new() { DoctorId = doc1Id, WorkplaceId = defaultWorkplaceId, DayOfWeek = 3, StartTime = new TimeOnly(7, 30), EndTime = new TimeOnly(13, 0) },
                new() { DoctorId = doc1Id, WorkplaceId = defaultWorkplaceId, DayOfWeek = 5, StartTime = new TimeOnly(7, 30), EndTime = new TimeOnly(12, 30) },

                // MUDr. Petr Svoboda: Út, Čt 08:00-15:00
                new() { DoctorId = doc2Id, WorkplaceId = defaultWorkplaceId, DayOfWeek = 2, StartTime = new TimeOnly(8, 0), EndTime = new TimeOnly(15, 0) },
                new() { DoctorId = doc2Id, WorkplaceId = defaultWorkplaceId, DayOfWeek = 4, StartTime = new TimeOnly(8, 0), EndTime = new TimeOnly(15, 0) },

                // MUDr. Eva Novotná: Po, St 13:00-18:00
                new() { DoctorId = doc3Id, WorkplaceId = defaultWorkplaceId, DayOfWeek = 1, StartTime = new TimeOnly(13, 0), EndTime = new TimeOnly(18, 0) },
                new() { DoctorId = doc3Id, WorkplaceId = defaultWorkplaceId, DayOfWeek = 3, StartTime = new TimeOnly(13, 0), EndTime = new TimeOnly(18, 0) }
            };

            await db.DoctorWorkingHours.AddRangeAsync(workingHours);
            await db.SaveChangesAsync();
        }

        // 3. Medical Procedures (VZP standard catalogue)
        if (!await db.MedicalProcedures.AnyAsync())
        {
            var procedures = new List<MedicalProcedure>
            {
                new() { Id = Guid.NewGuid(), Code = "09511", Name = "Komplexní vyšetření praktickým lékařem", Points = 550, Description = "Vstupní nebo periodická preventivní prohlídka" },
                new() { Id = Guid.NewGuid(), Code = "09513", Name = "Cílené / kontrolní vyšetření", Points = 220, Description = "Běžná kontrola a vyšetření pro akutní potíže" },
                new() { Id = Guid.NewGuid(), Code = "09523", Name = "Odběr žilní krve", Points = 45, Description = "Standardní odběr biologického materiálu" },
                new() { Id = Guid.NewGuid(), Code = "09532", Name = "Aplikace očkovací látky", Points = 85, Description = "Subkutánní nebo intramuskulární očkování" },
                new() { Id = Guid.NewGuid(), Code = "09115", Name = "EKG vyšetření 12svodové", Points = 160, Description = "Natočení a popis klidového elektrokardiogramu" },
                new() { Id = Guid.NewGuid(), Code = "09123", Name = "Stanovení CRP přístrojovou metodou (POCT)", Points = 110, Description = "Rychlý test hladiny C-reaktivního proteinu" },
                new() { Id = Guid.NewGuid(), Code = "09125", Name = "Stanovení glykémie glukometrem", Points = 35, Description = "Okamžitá orientační hladina cukru v krvi" },
                new() { Id = Guid.NewGuid(), Code = "09137", Name = "Chemické vyšetření moči papírkem", Points = 25, Description = "Semikvantitativní analýza moči" },
                new() { Id = Guid.NewGuid(), Code = "09220", Name = "Lokální anestezie", Points = 90, Description = "Místní znecitlivění pro drobný chirurgický zákrok" },
                new() { Id = Guid.NewGuid(), Code = "09525", Name = "Převaz a ošetření rány či defektu", Points = 140, Description = "Aseptické ošetření chirurgické nebo traumatické rány" }
            };

            await db.MedicalProcedures.AddRangeAsync(procedures);
            await db.SaveChangesAsync();
        }

        // 4. Generate ~900 Synthetic Czech Patients
        if (await db.Patients.CountAsync() < 100)
        {
            var maleFirstNames = new[] { "Jan", "Petr", "Jiří", "Josef", "Tomáš", "Martin", "Jaroslav", "Miroslav", "František", "Zdeněk", "Václav", "Michal", "Pavel", "Jakub", "Milan", "Radim", "David", "Lukáš", "Filip", "Ondřej" };
            var maleLastNames = new[] { "Novák", "Svoboda", "Novotný", "Dvořák", "Černý", "Procházka", "Kučera", "Veselý", "Horák", "Němec", "Marek", "Pospíšil", "Pokorný", "Hájek", "Král", "Jelínek", "Růžička", "Beneš", "Fiala", "Sedláček" };

            var femaleFirstNames = new[] { "Marie", "Jana", "Eva", "Hana", "Anna", "Lenka", "Kateřina", "Věra", "Lucie", "Alena", "Petra", "Jaroslava", "Veronika", "Martina", "Jitka", "Ludmila", "Helena", "Michaela", "Tereza", "Zuzana" };
            var femaleLastNames = new[] { "Nováková", "Svobodová", "Novotná", "Dvořáková", "Černá", "Procházková", "Kučerová", "Veselá", "Horáková", "Němcová", "Marková", "Pospíšilová", "Pokorná", "Hájková", "Králová", "Jelínková", "Růžičková", "Benešová", "Fialová", "Sedláčková" };

            var insuranceCodes = new[] { "111", "201", "205", "207", "211" };

            var patients = new List<Patient>(900);
            var random = new Random(42); // Deterministic seed for reproducible testing
            var usedInsuranceIds = new HashSet<string>();

            // Include explicit test case: paní Marie Krátká (the notoriously unreliable patient from story)
            var kratkaInsuranceId = GenerateValidInsuranceId(1975, 4, 18, true, usedInsuranceIds, random);
            patients.Add(new Patient
            {
                Id = Guid.Parse("99999999-9999-9999-9999-999999999999"),
                InsuranceId = kratkaInsuranceId,
                FirstName = "Marie",
                LastName = "Krátká",
                BirthYear = 1975,
                Phone = "+420 777 888 999",
                Email = "kratka.marie@email.cz",
                InsuranceCompanyCode = "111",
                Note = "Často ruší termíny na poslední chvíli.",
                CreatedAt = DateTime.UtcNow.AddMonths(-12),
                IsDeleted = false
            });

            for (int i = 1; i < 900; i++)
            {
                bool isFemale = random.Next(2) == 0;
                string firstName = isFemale
                    ? femaleFirstNames[random.Next(femaleFirstNames.Length)]
                    : maleFirstNames[random.Next(maleFirstNames.Length)];
                string lastName = isFemale
                    ? femaleLastNames[random.Next(femaleLastNames.Length)]
                    : maleLastNames[random.Next(maleLastNames.Length)];

                int birthYear = random.Next(1940, 2005);
                int birthMonth = random.Next(1, 13);
                int birthDay = random.Next(1, 28);

                string insuranceId = GenerateValidInsuranceId(birthYear, birthMonth, birthDay, isFemale, usedInsuranceIds, random);

                string phone = $"+420 {random.Next(601, 799)} {random.Next(100, 999)} {random.Next(100, 999)}";
                string email = $"{RemoveDiacritics(firstName.ToLower())}.{RemoveDiacritics(lastName.ToLower())}{random.Next(10, 99)}@seznam.cz";
                string insCode = insuranceCodes[random.Next(insuranceCodes.Length)];

                patients.Add(new Patient
                {
                    Id = Guid.NewGuid(),
                    InsuranceId = insuranceId,
                    FirstName = firstName,
                    LastName = lastName,
                    BirthYear = birthYear,
                    Phone = phone,
                    Email = email,
                    InsuranceCompanyCode = insCode,
                    CreatedAt = DateTime.UtcNow.AddDays(-random.Next(10, 700)),
                    IsDeleted = false
                });
            }

            await db.Patients.AddRangeAsync(patients);
            await db.SaveChangesAsync();

            // 5. Seed sample cancellations for "Marie Krátká" (5 cancellations to match client scenario)
            var kratka = patients[0];
            var testDoctor = await db.Doctors.FirstAsync();
            var cancelledList = new List<CancelledAppointment>
            {
                new() { PatientId = kratka.Id, DoctorId = testDoctor.Id, AppointmentDateTime = new DateTime(2026, 1, 15, 9, 0, 0, DateTimeKind.Utc), BookedAt = new DateTime(2026, 1, 5, 10, 0, 0, DateTimeKind.Utc), CancelledAt = new DateTime(2026, 1, 14, 18, 0, 0, DateTimeKind.Utc), PatientFirstName = kratka.FirstName, PatientLastName = kratka.LastName, PatientInsuranceId = kratka.InsuranceId, CancellationReason = "Pracovní zaneprázdnění" },
                new() { PatientId = kratka.Id, DoctorId = testDoctor.Id, AppointmentDateTime = new DateTime(2026, 3, 2, 10, 30, 0, DateTimeKind.Utc), BookedAt = new DateTime(2026, 2, 20, 11, 0, 0, DateTimeKind.Utc), CancelledAt = new DateTime(2026, 3, 2, 8, 15, 0, DateTimeKind.Utc), PatientFirstName = kratka.FirstName, PatientLastName = kratka.LastName, PatientInsuranceId = kratka.InsuranceId, CancellationReason = "Ranní nevolnost" },
                new() { PatientId = kratka.Id, DoctorId = testDoctor.Id, AppointmentDateTime = new DateTime(2026, 5, 20, 8, 15, 0, DateTimeKind.Utc), BookedAt = new DateTime(2026, 5, 10, 9, 0, 0, DateTimeKind.Utc), CancelledAt = new DateTime(2026, 5, 19, 16, 0, 0, DateTimeKind.Utc), PatientFirstName = kratka.FirstName, PatientLastName = kratka.LastName, PatientInsuranceId = kratka.InsuranceId, CancellationReason = "Hlídání vnoučat" },
                new() { PatientId = kratka.Id, DoctorId = testDoctor.Id, AppointmentDateTime = new DateTime(2026, 7, 8, 11, 0, 0, DateTimeKind.Utc), BookedAt = new DateTime(2026, 6, 25, 8, 0, 0, DateTimeKind.Utc), CancelledAt = new DateTime(2026, 7, 7, 20, 0, 0, DateTimeKind.Utc), PatientFirstName = kratka.FirstName, PatientLastName = kratka.LastName, PatientInsuranceId = kratka.InsuranceId, CancellationReason = "Odjezd na chalupu" },
                new() { PatientId = kratka.Id, DoctorId = testDoctor.Id, AppointmentDateTime = new DateTime(2026, 9, 14, 9, 30, 0, DateTimeKind.Utc), BookedAt = new DateTime(2026, 9, 1, 14, 0, 0, DateTimeKind.Utc), CancelledAt = new DateTime(2026, 9, 14, 7, 30, 0, DateTimeKind.Utc), PatientFirstName = kratka.FirstName, PatientLastName = kratka.LastName, PatientInsuranceId = kratka.InsuranceId, CancellationReason = "Zapomněla na termín" }
            };

            await db.CancelledAppointments.AddRangeAsync(cancelledList);
            await db.SaveChangesAsync();

            // 6. Seed sample planned appointments for the current and surrounding weeks
            await SeedSampleAppointmentsAsync(db);
        }
        else if (!await db.Appointments.AnyAsync())
        {
            await SeedSampleAppointmentsAsync(db);
        }
    }

    private static async Task SeedSampleAppointmentsAsync(OrdinaceDbContext db)
    {
        var doctors = await db.Doctors.ToListAsync();
        if (doctors.Count == 0) return;

        var hruba = doctors.FirstOrDefault(d => d.LastName == "Hrubá") ?? doctors[0];
        var svoboda = doctors.FirstOrDefault(d => d.LastName == "Svoboda") ?? doctors[0];
        var novotna = doctors.FirstOrDefault(d => d.LastName == "Novotná") ?? doctors[0];

        var samplePatients = await db.Patients.Take(15).ToListAsync();
        if (samplePatients.Count == 0) return;

        var defaultWorkplace = await db.Workplaces.FirstOrDefaultAsync();
        var defaultWorkplaceId = defaultWorkplace?.Id ?? Guid.Parse("11111111-1111-1111-1111-111111111111");

        // Calculate Monday of the current week (Europe/Prague local time)
        var today = DateTime.Today;
        int diff = (7 + (int)today.DayOfWeek - (int)DayOfWeek.Monday) % 7;
        var monday = today.AddDays(-diff);

        var appointments = new List<Appointment>
        {
            // --- Pondělí ---
            // MUDr. Jana Hrubá (ordinuje 07:30 - 13:00)
            new()
            {
                DoctorId = hruba.Id,
                PatientId = samplePatients[0].Id,
                WorkplaceId = defaultWorkplaceId,
                StartTime = monday.AddHours(8).AddMinutes(0),
                EndTime = monday.AddHours(8).AddMinutes(30),
                Status = AppointmentStatus.Planned,
                ReasonForVisit = "Pravidelná kontrola tlaku",
                CreatedAt = DateTime.Now.AddDays(-3)
            },
            new()
            {
                DoctorId = hruba.Id,
                PatientId = samplePatients[1].Id,
                WorkplaceId = defaultWorkplaceId,
                StartTime = monday.AddHours(9).AddMinutes(15),
                EndTime = monday.AddHours(9).AddMinutes(45),
                Status = AppointmentStatus.Planned,
                ReasonForVisit = "Předoperační vyšetření",
                CreatedAt = DateTime.Now.AddDays(-2)
            },
            new()
            {
                DoctorId = hruba.Id,
                PatientId = samplePatients[2].Id,
                WorkplaceId = defaultWorkplaceId,
                StartTime = monday.AddHours(10).AddMinutes(30),
                EndTime = monday.AddHours(11).AddMinutes(0),
                Status = AppointmentStatus.Planned,
                ReasonForVisit = "Bolest zad – vyšetření",
                CreatedAt = DateTime.Now.AddDays(-1)
            },

            // MUDr. Eva Novotná (ordinuje 13:00 - 18:00)
            new()
            {
                DoctorId = novotna.Id,
                PatientId = samplePatients[3].Id,
                WorkplaceId = defaultWorkplaceId,
                StartTime = monday.AddHours(13).AddMinutes(30),
                EndTime = monday.AddHours(14).AddMinutes(0),
                Status = AppointmentStatus.Planned,
                ReasonForVisit = "Očkování proti tetanu",
                CreatedAt = DateTime.Now.AddDays(-4)
            },
            new()
            {
                DoctorId = novotna.Id,
                PatientId = samplePatients[4].Id,
                WorkplaceId = defaultWorkplaceId,
                StartTime = monday.AddHours(15).AddMinutes(0),
                EndTime = monday.AddHours(15).AddMinutes(30),
                Status = AppointmentStatus.Planned,
                ReasonForVisit = "Konzultace krevních testů",
                CreatedAt = DateTime.Now.AddDays(-2)
            },

            // --- Úterý ---
            // MUDr. Petr Svoboda (ordinuje 08:00 - 15:00)
            new()
            {
                DoctorId = svoboda.Id,
                PatientId = samplePatients[5].Id,
                WorkplaceId = defaultWorkplaceId,
                StartTime = monday.AddDays(1).AddHours(8).AddMinutes(30),
                EndTime = monday.AddDays(1).AddHours(9).AddMinutes(0),
                Status = AppointmentStatus.Planned,
                ReasonForVisit = "Preventivní prohlídka",
                CreatedAt = DateTime.Now.AddDays(-5)
            },
            new()
            {
                DoctorId = svoboda.Id,
                PatientId = samplePatients[6].Id,
                WorkplaceId = defaultWorkplaceId,
                StartTime = monday.AddDays(1).AddHours(10).AddMinutes(0),
                EndTime = monday.AddDays(1).AddHours(10).AddMinutes(30),
                Status = AppointmentStatus.Planned,
                ReasonForVisit = "Kontrola po viróze",
                CreatedAt = DateTime.Now.AddDays(-1)
            },
            new()
            {
                DoctorId = svoboda.Id,
                PatientId = samplePatients[7].Id,
                WorkplaceId = defaultWorkplaceId,
                StartTime = monday.AddDays(1).AddHours(11).AddMinutes(30),
                EndTime = monday.AddDays(1).AddHours(12).AddMinutes(0),
                Status = AppointmentStatus.Planned,
                ReasonForVisit = "EKG a vyšetření",
                CreatedAt = DateTime.Now.AddDays(-3)
            },

            // --- Středa ---
            // MUDr. Jana Hrubá (07:30 - 13:00)
            new()
            {
                DoctorId = hruba.Id,
                PatientId = samplePatients[8].Id,
                WorkplaceId = defaultWorkplaceId,
                StartTime = monday.AddDays(2).AddHours(8).AddMinutes(0),
                EndTime = monday.AddDays(2).AddHours(8).AddMinutes(30),
                Status = AppointmentStatus.Planned,
                ReasonForVisit = "Odběr krve a glykémie",
                CreatedAt = DateTime.Now.AddDays(-2)
            },
            new()
            {
                DoctorId = hruba.Id,
                PatientId = samplePatients[9].Id,
                WorkplaceId = defaultWorkplaceId,
                StartTime = monday.AddDays(2).AddHours(9).AddMinutes(30),
                EndTime = monday.AddDays(2).AddHours(10).AddMinutes(0),
                Status = AppointmentStatus.Planned,
                ReasonForVisit = "Akutní nachlazení",
                CreatedAt = DateTime.Now.AddDays(-1)
            },

            // MUDr. Eva Novotná (13:00 - 18:00)
            new()
            {
                DoctorId = novotna.Id,
                PatientId = samplePatients[10].Id,
                WorkplaceId = defaultWorkplaceId,
                StartTime = monday.AddDays(2).AddHours(14).AddMinutes(0),
                EndTime = monday.AddDays(2).AddHours(14).AddMinutes(30),
                Status = AppointmentStatus.Planned,
                ReasonForVisit = "Pravidelná kontrola diabetu",
                CreatedAt = DateTime.Now.AddDays(-3)
            },

            // --- Čtvrtek ---
            // MUDr. Petr Svoboda (08:00 - 15:00)
            new()
            {
                DoctorId = svoboda.Id,
                PatientId = samplePatients[11].Id,
                WorkplaceId = defaultWorkplaceId,
                StartTime = monday.AddDays(3).AddHours(9).AddMinutes(0),
                EndTime = monday.AddDays(3).AddHours(9).AddMinutes(30),
                Status = AppointmentStatus.Planned,
                ReasonForVisit = "Kontrola cholesterolu",
                CreatedAt = DateTime.Now.AddDays(-4)
            },
            new()
            {
                DoctorId = svoboda.Id,
                PatientId = samplePatients[12].Id,
                WorkplaceId = defaultWorkplaceId,
                StartTime = monday.AddDays(3).AddHours(13).AddMinutes(0),
                EndTime = monday.AddDays(3).AddHours(13).AddMinutes(30),
                Status = AppointmentStatus.Planned,
                ReasonForVisit = "Potvrzení na řidičský průkaz",
                CreatedAt = DateTime.Now.AddDays(-2)
            },

            // --- Pátek ---
            // MUDr. Jana Hrubá (07:30 - 12:30)
            new()
            {
                DoctorId = hruba.Id,
                PatientId = samplePatients[13].Id,
                WorkplaceId = defaultWorkplaceId,
                StartTime = monday.AddDays(4).AddHours(8).AddMinutes(15),
                EndTime = monday.AddDays(4).AddHours(8).AddMinutes(45),
                Status = AppointmentStatus.Planned,
                ReasonForVisit = "Převaz rány po úrazu",
                CreatedAt = DateTime.Now.AddDays(-1)
            },
            new()
            {
                DoctorId = hruba.Id,
                PatientId = samplePatients[14].Id,
                WorkplaceId = defaultWorkplaceId,
                StartTime = monday.AddDays(4).AddHours(10).AddMinutes(0),
                EndTime = monday.AddDays(4).AddHours(10).AddMinutes(30),
                Status = AppointmentStatus.Planned,
                ReasonForVisit = "Konzultace medikace",
                CreatedAt = DateTime.Now.AddDays(-2)
            }
        };

        await db.Appointments.AddRangeAsync(appointments);
        await db.SaveChangesAsync();
    }

    private static string GenerateValidInsuranceId(int year, int month, int day, bool isFemale, HashSet<string> used, Random random)
    {
        while (true)
        {
            int yy = year % 100;
            int mm = isFemale ? month + 50 : month;
            int dd = day;

            int suffix3 = random.Next(100, 999);
            long first9 = (long)yy * 10000000 + (long)mm * 100000 + (long)dd * 1000 + suffix3;
            long mod = first9 % 11;
            int checkDigit = (int)(mod == 10 ? 0 : mod);

            string rc = $"{yy:D2}{mm:D2}{dd:D2}{suffix3:D3}{checkDigit}";
            if (used.Add(rc))
            {
                return rc;
            }
        }
    }

    private static string RemoveDiacritics(string text)
    {
        var normalized = text.Normalize(System.Text.NormalizationForm.FormD);
        var sb = new System.Text.StringBuilder();
        foreach (var c in normalized)
        {
            if (System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c) != System.Globalization.UnicodeCategory.NonSpacingMark)
            {
                sb.Append(c);
            }
        }
        return sb.ToString().Normalize(System.Text.NormalizationForm.FormC);
    }
}
