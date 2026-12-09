Imports MySql.Data.MySqlClient

Public Module Db

    ' Move this to My.Settings or App.config before you ship the app
    Private Const ConnStr As String =
    "Server=localhost;Port=3306;Database=billmaster;" &
    "Uid=billmaster_app;Pwd=BillMaster#2026;" &
    "SslMode=Disabled;AllowPublicKeyRetrieval=True;"
    Public Function GetConnection() As MySqlConnection
        Return New MySqlConnection(ConnStr)
    End Function

    ''' <summary>Quick check you can call at startup or from a test button.</summary>
    Public Function TestConnection(ByRef errorMessage As String) As Boolean
        Try
            Using cn = GetConnection()
                cn.Open()
            End Using
            Return True
        Catch ex As MySqlException
            errorMessage = ex.Message
            Return False
        End Try
    End Function

End Module