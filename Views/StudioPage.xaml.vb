Imports System.Linq
Imports System.Windows
Imports System.Windows.Controls
Imports StudioRecordBooking.StudioRecordBooking.Data
Imports StudioRecordBooking.StudioRecordBooking.Models


Namespace StudioRecordBooking.Views


    Partial Public Class StudioPage
        Inherits Page



        Private ReadOnly db As New AppDbContext()


        Private SelectedStudio As Studio



        Public Sub New()

            InitializeComponent()

            LoadStudios()

        End Sub




        Private Sub LoadStudios()


            StudioGrid.ItemsSource =
                db.Studios.ToList()


        End Sub




        Private Sub Save_Click(
            sender As Object,
            e As RoutedEventArgs)


            Dim studio As New Studio With
            {
                .StudioName = txtStudioName.Text,
                .Description = txtDescription.Text,
                .HourlyRate = Decimal.Parse(txtHourlyRate.Text),
                .IsActive = chkActive.IsChecked
            }



            db.Studios.Add(studio)

            db.SaveChanges()



            LoadStudios()

            ClearFields()



        End Sub





        Private Sub StudioGrid_SelectionChanged(
            sender As Object,
            e As SelectionChangedEventArgs)



            SelectedStudio =
                TryCast(StudioGrid.SelectedItem, Studio)



            If SelectedStudio IsNot Nothing Then


                txtStudioName.Text =
                    SelectedStudio.StudioName


                txtDescription.Text =
                    SelectedStudio.Description


                txtHourlyRate.Text =
                    SelectedStudio.HourlyRate.ToString()


                chkActive.IsChecked =
                    SelectedStudio.IsActive


            End If


        End Sub





        Private Sub Update_Click(
            sender As Object,
            e As RoutedEventArgs)


            If SelectedStudio Is Nothing Then Return



            SelectedStudio.StudioName =
                txtStudioName.Text


            SelectedStudio.Description =
                txtDescription.Text


            SelectedStudio.HourlyRate =
                Decimal.Parse(txtHourlyRate.Text)


            SelectedStudio.IsActive =
                chkActive.IsChecked



            db.SaveChanges()


            LoadStudios()


        End Sub






        Private Sub Delete_Click(
            sender As Object,
            e As RoutedEventArgs)


            If SelectedStudio Is Nothing Then Return



            db.Studios.Remove(SelectedStudio)


            db.SaveChanges()



            LoadStudios()


            ClearFields()


        End Sub





        Private Sub ClearFields()


            txtStudioName.Clear()

            txtDescription.Clear()

            txtHourlyRate.Clear()

            chkActive.IsChecked = False


            SelectedStudio = Nothing


        End Sub



    End Class


End Namespace