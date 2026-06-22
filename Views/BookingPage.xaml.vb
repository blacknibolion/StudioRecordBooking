Imports StudioRecordBooking.StudioRecordBooking.Data
Imports StudioRecordBooking.StudioRecordBooking.Models
Imports System.Linq
Imports System.Windows
Imports System.Windows.Controls


Namespace StudioRecordBooking.StudioRecordBooking.Views


    Partial Public Class BookingPage

        Inherits Page



        Private ReadOnly db As New AppDbContext()



        Public Sub New()

            InitializeComponent()

            LoadArtists()

            LoadStudios()

            LoadBookings()

        End Sub





        Private Sub LoadArtists()


            cmbArtists.ItemsSource =
                db.Artists.ToList()


            cmbArtists.DisplayMemberPath =
                "FullName"


            cmbArtists.SelectedValuePath =
                "ArtistId"


        End Sub





        Private Sub LoadStudios()


            cmbStudios.ItemsSource =
                db.Studios.ToList()


            cmbStudios.DisplayMemberPath =
                "StudioName"


            cmbStudios.SelectedValuePath =
                "StudioId"


        End Sub






        Private Sub LoadBookings()


            BookingGrid.ItemsSource =
                db.Bookings.ToList()


        End Sub





        Private Sub Save_Click(
            sender As Object,
            e As RoutedEventArgs)



            If cmbArtists.SelectedValue Is Nothing Then

                MessageBox.Show("Select artist")

                Return

            End If



            If cmbStudios.SelectedValue Is Nothing Then

                MessageBox.Show("Select studio")

                Return

            End If




            Dim artistId As Integer =
                CInt(cmbArtists.SelectedValue)



            Dim studioId As Integer =
                CInt(cmbStudios.SelectedValue)





            Dim startTime As TimeSpan =
                TimeSpan.Parse(txtStartTime.Text)



            Dim endTime As TimeSpan =
                TimeSpan.Parse(txtEndTime.Text)





            ' Check conflict


            Dim conflict = db.Bookings.Any(Function(b) _
                           b.StudioId = studioId AndAlso
                           b.BookingDate.Date = bookingDate.SelectedDate.Value.Date AndAlso
                           startTime < b.EndTime AndAlso
                           endTime > b.StartTime)



            If conflict Then

                MessageBox.Show(
                    "Studio already booked at this time"
                )

                Return

            End If


            Dim booking As New Booking With
            {
            .ArtistId = artistId,
            .StudioId = studioId,
            .BookingDate = bookingDate.SelectedDate.Value,
            .StartTime = startTime,
            .EndTime = endTime,
            .Status = "Pending",
            .Notes = txtNotes.Text
            }


            db.Bookings.Add(booking)


            db.SaveChanges()



            MessageBox.Show(
                "Booking created"
            )


            LoadBookings()


        End Sub



    End Class


End Namespace