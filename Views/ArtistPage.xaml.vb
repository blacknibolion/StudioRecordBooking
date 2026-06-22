Imports System.Linq
Imports System.Windows
Imports System.Windows.Controls
Imports StudioRecordBooking.StudioRecordBooking.Data
Imports StudioRecordBooking.StudioRecordBooking.Models


Namespace StudioRecordBooking.Views


    Partial Public Class ArtistPage
        Inherits Page



        Private ReadOnly db As New AppDbContext()


        Private SelectedArtist As Artist




        Public Sub New()

            InitializeComponent()

            LoadArtists()

        End Sub





        Private Sub LoadArtists()

            db.ChangeTracker.Clear()

            ArtistGrid.ItemsSource =
            db.Artists.ToList()

        End Sub

        Private Sub Save_Click(
        sender As Object,
        e As RoutedEventArgs)


            If String.IsNullOrWhiteSpace(txtFullName.Text) Then

                MessageBox.Show("Artist name is required")

                Return

            End If

            Dim artist As New Artist With
            {
                .FullName = txtFullName.Text,
                .StageName = txtStageName.Text,
                .PhoneNumber = txtPhone.Text,
                .Email = txtEmail.Text
            }

            db.Artists.Add(artist)
            db.SaveChanges()

            MessageBox.Show("Artist saved successfully")

            LoadArtists()

            ClearFields()


        End Sub



        Private Sub ArtistGrid_SelectionChanged(
            sender As Object,
            e As SelectionChangedEventArgs)



            SelectedArtist =
                TryCast(ArtistGrid.SelectedItem, Artist)



            If SelectedArtist IsNot Nothing Then


                txtFullName.Text =
                    SelectedArtist.FullName


                txtStageName.Text =
                    SelectedArtist.StageName


                txtPhone.Text =
                    SelectedArtist.PhoneNumber


                txtEmail.Text =
                    SelectedArtist.Email


            End If


        End Sub






        Private Sub Update_Click(
            sender As Object,
            e As RoutedEventArgs)



            If SelectedArtist Is Nothing Then Return



            SelectedArtist.FullName =
                txtFullName.Text


            SelectedArtist.StageName =
                txtStageName.Text


            SelectedArtist.PhoneNumber =
                txtPhone.Text


            SelectedArtist.Email =
                txtEmail.Text



            db.SaveChanges()


            LoadArtists()



        End Sub






        Private Sub Delete_Click(
            sender As Object,
            e As RoutedEventArgs)



            If SelectedArtist Is Nothing Then Return



            db.Artists.Remove(SelectedArtist)


            db.SaveChanges()



            LoadArtists()


            ClearFields()



        End Sub





        Private Sub ClearFields()


            txtFullName.Clear()

            txtStageName.Clear()

            txtPhone.Clear()

            txtEmail.Clear()


            SelectedArtist = Nothing


        End Sub



    End Class


End Namespace