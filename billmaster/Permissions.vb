''' <summary>
''' What each role may do. Change the rules here, in one place.
'''   Admin   : everything, and sees every user's data
'''   Manager : own data, can delete, can open Reports
'''   Staff   : own data, create and edit only
''' </summary>
Public Module Permissions

    Private Function CurrentRole() As String
        Return If(Auth.CurrentUser Is Nothing, "", Auth.CurrentUser.Role)
    End Function

    Public Function CanSeeAllData() As Boolean
        Return CurrentRole() = "Admin"
    End Function

    Public Function CanViewReports() As Boolean
        Dim r = CurrentRole()
        Return r = "Admin" OrElse r = "Manager"
    End Function

    Public Function CanOpenSubscription() As Boolean
        Return CurrentRole() = "Admin"
    End Function

    Public Function CanOpenSettings() As Boolean
        Return CurrentRole() = "Admin"
    End Function

    Public Function CanDelete() As Boolean
        Dim r = CurrentRole()
        Return r = "Admin" OrElse r = "Manager"
    End Function

End Module