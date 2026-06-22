Imports Microsoft.EntityFrameworkCore
Imports StudioRecordBooking.StudioRecordBooking.Models


Namespace StudioRecordBooking.Data


    Public Class AppDbContext
        Inherits DbContext


        Public Property Artists As DbSet(Of Artist)

        Public Property Studios As DbSet(Of Studio)

        Public Property Bookings As DbSet(Of Booking)


        Protected Overrides Sub OnConfiguring(
            optionsBuilder As DbContextOptionsBuilder)


            optionsBuilder.UseSqlServer(
                "Server=(localdb)\MSSQLLocalDB;" &
                "Database=StudioRecordBookingDB;" &
                "Trusted_Connection=True;" &
                "TrustServerCertificate=True"
            )


        End Sub


    End Class


End Namespace