Public Class Form1
    ' --- حالة اللعبة ---
    Private hero As Player
    Private enemies As List(Of Monster)
    Private coins As List(Of Coin) ' قائمة العملات الجديدة
    Private gameTimer As Timer
    Private random As New Random()

    Private moveUp, moveDown, moveLeft, moveRight As Boolean
    Private isAttacking As Boolean

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.DoubleBuffered = True
        Me.ClientSize = New Size(800, 600)
        Me.Text = "لعبة الوحوش والنقاط (شبه 3D)"

        hero = New Player(400, 300)
        enemies = New List(Of Monster)()
        coins = New List(Of Coin)()

        SpawnMonster()
        SpawnMonster()
        
        ' إنشاء بعض العملات في البداية
        For i As Integer = 1 To 5
            SpawnCoin()
        Next

        gameTimer = New Timer()
        gameTimer.Interval = 16 
        AddHandler gameTimer.Tick, AddressOf GameLoop
        gameTimer.Start()
    End Sub

    Private Sub GameLoop(sender As Object, e As EventArgs)
        If hero.IsDead Then
            gameTimer.Stop()
            MessageBox.Show($"انتهت اللعبة! مجموع نقاطك: {hero.Score}", "خسارة")
            Exit Sub
        End If

        UpdatePlayer()
        UpdateMonsters()
        hero.UpdateCooldown()

        Me.Invalidate()
    End Sub

    Private Sub UpdatePlayer()
        ' الحركة
        If moveUp AndAlso hero.Y > 0 Then hero.Y -= hero.Speed
        If moveDown AndAlso hero.Y < Me.ClientSize.Height - hero.Height Then hero.Y += hero.Speed
        If moveLeft AndAlso hero.X > 0 Then hero.X -= hero.Speed
        If moveRight AndAlso hero.X < Me.ClientSize.Width - hero.Width Then hero.X += hero.Speed

        ' جمع النقاط (العملات)
        For i As Integer = coins.Count - 1 To 0 Step -1
            If hero.IsCollidingWith(coins(i)) Then
                hero.Score += 50 ' إضافة 50 نقطة
                coins.RemoveAt(i)
                SpawnCoin() ' ظهور عملة جديدة
            End If
        Next

        ' الهجوم
        If isAttacking AndAlso hero.AttackCooldown = 0 Then
            hero.AttackCooldown = 30 
            For i As Integer = enemies.Count - 1 To 0 Step -1
                Dim m = enemies(i)
                If hero.CanAttack(m) Then
                    m.Health -= 15
                    If m.Health <= 0 Then
                        m.IsDead = True
                        hero.Score += 100 ' 100 نقطة لقتل الوحش
                        enemies.RemoveAt(i)
                        SpawnMonster() 
                    End If
                End If
            Next
            isAttacking = False 
        End If
    End Sub

    Private Sub UpdateMonsters()
        For Each m In enemies
            m.MoveTowards(hero)
            If m.IsCollidingWith(hero) Then
                hero.Health -= 1
                If hero.Health <= 0 Then hero.IsDead = True
            End If
        Next
    End Sub

    Private Sub SpawnMonster()
        enemies.Add(New Monster(random.Next(0, 750), random.Next(0, 550)))
    End Sub

    Private Sub SpawnCoin()
        coins.Add(New Coin(random.Next(0, 750), random.Next(0, 550)))
    End Sub

    ' --- الجرافيكس (رسم أشكال مميزة وشبه مجسمة) ---
    Private Sub Form1_Paint(sender As Object, e As PaintEventArgs) Handles MyBase.Paint
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

        ' رسم الأرضية
        g.Clear(Color.FromArgb(40, 40, 40))

        ' 1. رسم العملات (دوائر ذهبية متوهجة)
        For Each c In coins
            g.FillEllipse(Brushes.Gold, c.Bounds)
            g.DrawEllipse(Pens.Orange, c.Bounds)
        Next

        ' 2. رسم الوحش (مربع أحمر بحواف حادة وعين شريرة)
        For Each m In enemies
            ' ظل الوحش لإعطاء عمق
            g.FillRectangle(Brushes.Black, m.X + 3, m.Y + 3, m.Width, m.Height)
            ' جسد الوحش
            g.FillRectangle(Brushes.DarkRed, m.Bounds)
            g.DrawRectangle(Pens.Red, CInt(m.X), CInt(m.Y), m.Width, m.Height)
            ' عين الوحش
            g.FillRectangle(Brushes.Yellow, m.X + 10, m.Y + 10, 10, 5)
        Next

        ' 3. رسم البطل (دائرة زرقاء مجسمة كأنها كرة)
        ' ظل البطل
        g.FillEllipse(Brushes.Black, hero.X + 3, hero.Y + 3, hero.Width, hero.Height)
        ' جسد البطل
        g.FillEllipse(Brushes.DodgerBlue, hero.Bounds)
        ' لمعان بسيط لإعطاء إحساس الكرة (3D)
        g.FillEllipse(Brushes.LightSkyBlue, hero.X + 5, hero.Y + 5, 10, 10)

        ' رسم دائرة الهجوم
        If hero.AttackCooldown > 20 Then
            Dim attackRing As New Rectangle(CInt(hero.X) - 20, CInt(hero.Y) - 20, hero.Width + 40, hero.Height + 40)
            g.DrawEllipse(New Pen(Color.Cyan, 3), attackRing)
        End If

        ' رسم واجهة المستخدم (HUD)
        Dim font As New Font("Arial", 16, FontStyle.Bold)
        g.DrawString($"النقاط: {hero.Score}", font, Brushes.Gold, 10, 10)
        g.DrawString($"الصحة: {hero.Health}", font, Brushes.LightGreen, 10, 40)
    End Sub

    ' --- أزرار التحكم ---
    Private Sub Form1_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.W, Keys.Up : moveUp = True
            Case Keys.S, Keys.Down : moveDown = True
            Case Keys.A, Keys.Left : moveLeft = True
            Case Keys.D, Keys.Right : moveRight = True
            Case Keys.Space : isAttacking = True
        End Select
    End Sub

    Private Sub Form1_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
        Select Case e.KeyCode
            Case Keys.W, Keys.Up : moveUp = False
            Case Keys.S, Keys.Down : moveDown = False
            Case Keys.A, Keys.Left : moveLeft = False
            Case Keys.D, Keys.Right : moveRight = False
            Case Keys.Space : isAttacking = False
        End Select
    End Sub
End Class