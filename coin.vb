Public Class Coin
    Inherits GameObject

    Public Sub New(startX As Single, startY As Single)
        Me.X = startX
        Me.Y = startY
        Me.Width = 20
        Me.Height = 20
    End Sub
End Class