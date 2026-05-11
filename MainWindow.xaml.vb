Imports System.Windows.Threading
Imports System.Windows.Shapes
Imports System.Windows.Media
Imports System.Windows.Controls
Imports System.Windows.Media.Imaging

Namespace snakeGame

    Partial Public Class MainWindow
        Inherits Window

        Private Const GridSize As Integer = 20
        Private Const CellSize As Integer = 20

        Private snake As New List(Of Point)
        Private direction As Point = New Point(1, 0)
        Private food As Point
        Private gameTimer As DispatcherTimer
        Private isDead As Boolean = False

        Private deathText As TextBlock

        Public Sub New()
            InitializeComponent()
            StartGame()
        End Sub

        Private Sub StartGame()
            snake.Clear()
            snake.Add(New Point(5, 5))
            direction = New Point(1, 0)
            PlaceFood()
            isDead = False
            If gameTimer Is Nothing Then
                gameTimer = New DispatcherTimer()
                AddHandler gameTimer.Tick, AddressOf GameTick
                gameTimer.Interval = TimeSpan.FromMilliseconds(100)
            End If
            If deathText IsNot Nothing Then
                GameCanvas.Children.Remove(deathText)
            End If
            gameTimer.Start()
            Me.Focus()
        End Sub

        Private Sub GameTick(sender As Object, e As EventArgs)
            If isDead Then Return

            Dim newHead = New Point(snake(0).X + direction.X, snake(0).Y + direction.Y)

            ' Çarpma kontrolü
            If newHead.X < 0 OrElse newHead.Y < 0 OrElse newHead.X >= GridSize OrElse newHead.Y >= GridSize OrElse snake.Contains(newHead) Then
                gameTimer.Stop()
                isDead = True
                ShowDeath()
                DrawGame()
                Return
            End If

            snake.Insert(0, newHead)

            If newHead = food Then
                PlaceFood()
            Else
                snake.RemoveAt(snake.Count - 1)
            End If

            DrawGame()
        End Sub

        Private Sub PlaceFood()
            Dim rnd As New Random()
            Do
                food = New Point(rnd.Next(0, GridSize), rnd.Next(0, GridSize))
            Loop While snake.Contains(food)
        End Sub

        Private Sub DrawGame()
            GameCanvas.Children.Clear()
            For i = 0 To snake.Count - 1
                Dim img As New Image With {
                    .Width = CellSize,
                    .Height = CellSize
                }
                If isDead Then
                    If i = 0 Then
                        img.Source = New BitmapImage(New Uri("pack://application:,,,/Assets/DeadHead.png"))
                    Else
                        img.Source = New BitmapImage(New Uri("pack://application:,,,/Assets/DeadBody.png"))
                    End If
                Else
                    If i = 0 Then
                        img.Source = New BitmapImage(New Uri("pack://application:,,,/Assets/Head.png"))
                    Else
                        img.Source = New BitmapImage(New Uri("pack://application:,,,/Assets/Body.png"))
                    End If
                End If
                Canvas.SetLeft(img, snake(i).X * CellSize)
                Canvas.SetTop(img, snake(i).Y * CellSize)
                GameCanvas.Children.Add(img)
            Next
            ' Yemi çiz
            Dim foodImg As New Image With {
                .Width = CellSize,
                .Height = CellSize,
                .Source = New BitmapImage(New Uri("pack://application:,,,/Assets/Food.png"))
            }
            Canvas.SetLeft(foodImg, food.X * CellSize)
            Canvas.SetTop(foodImg, food.Y * CellSize)
            GameCanvas.Children.Add(foodImg)

            ' Ölüm yazısı
            If isDead AndAlso deathText IsNot Nothing Then
                GameCanvas.Children.Add(deathText)
            End If
        End Sub

        Private Sub ShowDeath()
            deathText = New TextBlock With {
                .Text = "YOU ARE DEAD!",
                .FontSize = 40,
                .Foreground = Brushes.Red,
                .FontWeight = FontWeights.Bold,
                .Background = Brushes.Black,
                .Opacity = 0.8,
                .Width = GameCanvas.Width,
                .Height = 60,
                .TextAlignment = TextAlignment.Center
            }
            Canvas.SetLeft(deathText, 0)
            Canvas.SetTop(deathText, GameCanvas.Height / 2 - 30)
            GameCanvas.Children.Add(deathText)
        End Sub

        Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
            MyBase.OnKeyDown(e)
            If isDead Then Return
            Select Case e.Key
                Case Key.Up
                    If direction.Y <> 1 Then direction = New Point(0, -1)
                Case Key.Down
                    If direction.Y <> -1 Then direction = New Point(0, 1)
                Case Key.Left
                    If direction.X <> 1 Then direction = New Point(-1, 0)
                Case Key.Right
                    If direction.X <> -1 Then direction = New Point(1, 0)
            End Select
        End Sub

    End Class

End Namespace