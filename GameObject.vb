Public Class GameObject
    Public Property X As Single
    Public Property Y As Single
    Public Property Width As Integer = 32
    Public Property Height As Integer = 32
    Public Property Speed As Single = 0
    Public Property Health As Integer = 100
    Public Property IsDead As Boolean = False

    ' Returns a Rectangle for GDI+ drawing and collision detection
    Public ReadOnly Property Bounds As Rectangle
        Get
            Return New Rectangle(CInt(X), CInt(Y), Width, Height)
        End Get
    End Property

    ' Helper function for AABB (Axis-Aligned Bounding Box) Collision
    Public Function IsCollidingWith(other As GameObject) As Boolean
        Return Me.Bounds.IntersectsWith(other.Bounds)
    End Function
End Class