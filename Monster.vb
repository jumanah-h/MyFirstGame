Public Class Monster
    Inherits GameObject

    Public Sub New(startX As Single, startY As Single)
        Me.X = startX
        Me.Y = startY
        Me.Speed = 2.0F
        Me.Health = 30
    End Sub

    Public Sub MoveTowards(target As Player)
        If target.IsDead OrElse Me.IsDead Then Exit Sub

        ' Simple AI: Move towards target coordinates
        If Me.X < target.X Then Me.X += Speed
        If Me.X > target.X Then Me.X -= Speed
        If Me.Y < target.Y Then Me.Y += Speed
        If Me.Y > target.Y Then Me.Y -= Speed
    End Sub
End Class