Imports MySql.Data.MySqlClient

' This class helps our application connect to the MySQL database easily
Public Class DatabaseHelper
    ' The ConnectionString holds the details needed to connect to the database securely.
    ' Server: where the database lives ('localhost' means this same computer)
    ' Database: the name of our specific database
    ' Uid & Pwd: the username and password to access the database
    Private Shared ReadOnly ConnectionString As String = "Server=localhost;Database=CustomPCPortalDB;Uid=root;Pwd=tiger;"

    ' This function creates and returns a new connection using the string above.
    ' Other parts of the program will call this when they need to read or save data.
    Public Shared Function GetConnection() As MySqlConnection
        Return New MySqlConnection(ConnectionString)
    End Function
End Class
