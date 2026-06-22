Imports StudioRecordBooking.StudioRecordBooking.Data
Imports StudioRecordBooking.StudioRecordBooking.StudioRecordBooking.Views
Imports StudioRecordBooking.StudioRecordBooking.Views


Namespace StudioRecordBooking

    Partial Public Class MainWindow
        Inherits Window

        Private db As New AppDbContext()

        Public Sub New()
            InitializeComponent()

            Dim count = db.Artists.Count()

            MessageBox.Show(
                "Artists in database: " & count
            )
        End Sub

        Private Sub Artists_Click(
            sender As Object,
            e As RoutedEventArgs)

            MainFrame.Navigate(New ArtistPage())
        End Sub

        Private Sub Studios_Click(
        sender As Object,
        e As RoutedEventArgs)

            MainFrame.Navigate(New StudioPage())

        End Sub

        Private Sub Bookings_Click(
        sender As Object,
        e As RoutedEventArgs)

            MainFrame.Navigate(New BookingPage())

        End Sub

    End Class

End Namespace