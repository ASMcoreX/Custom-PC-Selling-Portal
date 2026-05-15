' A Module acts like a global container holding data that can be accessed from anywhere in our program.
' We use this SessionManager to remember who is currently logged in.
Public Module SessionManager
    ' Stores the unique ID of the logged-in user
    Public CurrentUserID As Integer = 0
    
    ' Stores the role of the user (e.g., "Buyer" or "Seller")
    Public CurrentUserRole As String = ""
    
    ' Stores the name of the user to display it on the dashboard
    Public CurrentUserName As String = ""
End Module
