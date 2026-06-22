Imports StudioRecordBooking.StudioRecordBooking.Models

Namespace StudioRecordBooking.Models


    Public Class Booking


        Public Property BookingId As Integer


        Public Property ArtistId As Integer


        Public Property StudioId As Integer


        Public Property BookingDate As DateTime


        Public Property StartTime As TimeSpan


        Public Property EndTime As TimeSpan


        Public Property Status As String


        Public Property Notes As String



        ' Navigation

        Public Property Artist As Artist


        Public Property Studio As Studio



    End Class


End Namespace