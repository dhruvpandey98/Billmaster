Imports System.Security.Cryptography
Imports System.Text
Imports MySql.Data.MySqlClient

''' <summary>The signed-in user.</summary>
Public Class AppUser
    Public Property Id As Integer
    Public Property Username As String
    Public Property FullName As String
    Public Property Role As String

    ' Text shown under the name in the dashboard header
    Public ReadOnly Property RoleLabel As String
        Get
            Select Case Role
                Case "Admin" : Return "Administrator"
                Case "Manager" : Return "Manager"
                Case Else : Return "Staff"
            End Select
        End Get
    End Property
End Class

''' <summary>
''' Sign-in logic. Users are read from the MySQL "users" table.
''' </summary>
Public Module Auth

    Private Const MAX_ATTEMPTS As Integer = 5
    Private Const LOCK_SECONDS As Integer = 30

    Private _failedAttempts As Integer
    Private _lockedUntil As DateTime = DateTime.MinValue

    Public Property CurrentUser As AppUser

    Public ReadOnly Property IsLocked As Boolean
        Get
            Return DateTime.Now < _lockedUntil
        End Get
    End Property

    Public ReadOnly Property LockSecondsRemaining As Integer
        Get
            If Not IsLocked Then Return 0
            Return CInt(Math.Ceiling((_lockedUntil - DateTime.Now).TotalSeconds))
        End Get
    End Property

    Public Sub SignOut()
        CurrentUser = Nothing
    End Sub

    ''' <summary>Returns True on success. On failure, message explains why.</summary>
    Public Function TryLogin(username As String, password As String, ByRef message As String) As Boolean
        If IsLocked Then
            message = $"Too many attempts. Try again in {LockSecondsRemaining} seconds."
            Return False
        End If

        Dim storedHash As String = ""
        Dim user As AppUser = Nothing

        ' A database problem is not a wrong password, so it is reported
        ' on the login screen and does not count toward the lockout.
        Try
            user = FindUser(username, storedHash)
        Catch ex As MySqlException
            message = "Cannot reach the database: " & ex.Message
            Return False
        Catch ex As Exception
            message = "Unexpected error: " & ex.Message
            Return False
        End Try

        ' Same generic message for "no such user" and "wrong password"
        If user Is Nothing OrElse Not HashesMatch(Sha256Hex(password), storedHash) Then
            _failedAttempts += 1
            If _failedAttempts >= MAX_ATTEMPTS Then
                _failedAttempts = 0
                _lockedUntil = DateTime.Now.AddSeconds(LOCK_SECONDS)
                message = $"Too many attempts. Try again in {LOCK_SECONDS} seconds."
            Else
                message = "Incorrect username or password."
            End If
            Return False
        End If

        _failedAttempts = 0
        CurrentUser = user
        message = ""
        Return True
    End Function

    ' Looks the user up in MySQL. Returns Nothing if not found or inactive.
    Private Function FindUser(username As String, ByRef passwordHash As String) As AppUser
        passwordHash = ""

        Using cn = Db.GetConnection()
            cn.Open()
            Using cmd As New MySqlCommand(
                "SELECT UserID, Username, PasswordHash, FullName, Role " &
                "FROM Users WHERE Username = @u AND IsActive = 1 LIMIT 1", cn)

                cmd.Parameters.AddWithValue("@u", username)

                Using rd = cmd.ExecuteReader()
                    If Not rd.Read() Then Return Nothing
                    passwordHash = rd.GetString("PasswordHash")
                    Return New AppUser With {
                        .Id = rd.GetInt32("UserID"),
                        .Username = rd.GetString("Username"),
                        .FullName = rd.GetString("FullName"),
                        .Role = rd.GetString("Role")
                    }
                End Using
            End Using
        End Using
    End Function

    Private Function Sha256Hex(text As String) As String
        Using sha As SHA256 = SHA256.Create()
            Dim bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(If(text, "")))
            Dim sb As New StringBuilder(bytes.Length * 2)
            For Each b In bytes
                sb.Append(b.ToString("x2"))
            Next
            Return sb.ToString()
        End Using
    End Function

    ' Compares every character so timing does not reveal where the hashes differ
    Private Function HashesMatch(a As String, b As String) As Boolean
        If a Is Nothing OrElse b Is Nothing OrElse a.Length <> b.Length Then Return False
        Dim diff As Integer = 0
        For i = 0 To a.Length - 1
            diff = diff Or (Asc(Char.ToLowerInvariant(a(i))) Xor Asc(Char.ToLowerInvariant(b(i))))
        Next
        Return diff = 0
    End Function

End Module