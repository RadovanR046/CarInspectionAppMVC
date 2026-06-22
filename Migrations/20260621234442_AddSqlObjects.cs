using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarInspectionApp.Migrations
{
    /// <inheritdoc />
    public partial class AddSqlObjects : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE PROCEDURE GetAppointmentsByStatus
                    @Status NVARCHAR(50)
                AS
                BEGIN
                    SELECT 
                        a.AppointmentId,
                        u.Name AS UserName,
                        v.VinNumber,
                        b.BrandName,
                        cm.ModelName,
                        ts.Date,
                        ts.Time,
                        s.Address,
                        c.Name AS CityName,
                        w.Name AS WorkerName,
                        a.Status,
                        a.Note
                    FROM Appointments a
                    JOIN Vehicles v ON a.VehicleId = v.VehicleId
                    JOIN Users u ON v.UserId = u.UserId
                    JOIN CarModels cm ON v.CarModelId = cm.CarModelId
                    JOIN Brands b ON cm.BrandId = b.BrandId
                    JOIN TimeSlots ts ON a.TimeSlotId = ts.TimeSlotId
                    JOIN Stations s ON ts.StationId = s.StationId
                    JOIN Cities c ON s.CityId = c.CityId
                    JOIN Workers w ON a.WorkerId = w.WorkerId
                    WHERE a.Status = @Status;
                END
                ");

            migrationBuilder.Sql(@"
                CREATE FUNCTION dbo.GetWorkerAppointmentCount
                (
                    @WorkerId INT
                )
                RETURNS INT
                AS
                BEGIN
                    DECLARE @Count INT;

                    SELECT @Count = COUNT(*)
                    FROM Appointments
                    WHERE WorkerId = @WorkerId;

                    RETURN @Count;
                END
                ");

            migrationBuilder.Sql(@"
                CREATE TRIGGER trg_AfterInsertAppointment
                ON Appointments
                AFTER INSERT
                AS
                BEGIN
                    UPDATE TimeSlots
                    SET Status = 'Occupied'
                    WHERE TimeSlotId IN
                    (
                        SELECT TimeSlotId
                        FROM inserted
                    );
                END
                ");

            migrationBuilder.Sql(@"
                CREATE TRIGGER trg_InsteadOfDeleteBrand
                ON Brands
                INSTEAD OF DELETE
                AS
                BEGIN
                    IF EXISTS
                    (
                        SELECT 1
                        FROM deleted d
                        JOIN CarModels cm ON cm.BrandId = d.BrandId
                    )
                    BEGIN
                        RAISERROR('Cannot delete brand because it has car models.', 16, 1);
                        RETURN;
                    END;

                    DELETE FROM Brands
                    WHERE BrandId IN
                    (
                        SELECT BrandId
                        FROM deleted
                    );
                END
                ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP TRIGGER IF EXISTS trg_InsteadOfDeleteBrand");
            migrationBuilder.Sql("DROP TRIGGER IF EXISTS trg_AfterInsertAppointment");
            migrationBuilder.Sql("DROP FUNCTION IF EXISTS dbo.GetWorkerAppointmentCount");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS GetAppointmentsByStatus");
        }
    }
}
