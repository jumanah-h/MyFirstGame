Public Class Player
    Inherits GameObject

    Public Property Score As Integer = 0
    Public Property AttackCooldown As Integer = 0 ' Prevents rapid-fire attacking

    Public Sub New(startX As Single, startY As Single)
        Me.X = startX
        Me.Y = startY
        Me.Speed = 5.0F
        Me.Health = 100
    End Sub

    Public Sub UpdateCooldown()
        If AttackCooldown > 0 Then AttackCooldown -= 1
    End Sub

    ' Basic attack logic: returns true if a monster is within reach
    Public Function CanAttack(monster As Monster) As Boolean
        If AttackCooldown > 0 Then Return False

        ' Create a slightly larger "attack box" around the player
        Dim attackRange As New Rectangle(CInt(X) - 20, CInt(Y) - 20, Width + 40, Height + 40)
        Return attackRange.IntersectsWith(monster.Bounds)
    End Function
End Class