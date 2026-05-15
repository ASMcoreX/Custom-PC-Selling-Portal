Imports System.Windows.Forms

' The Program module is the very first starting point of our application.
Module Program
    ' The STAThread attribute is required for Windows Forms applications to work properly properly.
    <STAThread()>
    Sub Main()
        ' These settings make the application look modern and scale well on high-resolution screens.
        Application.SetHighDpiMode(HighDpiMode.SystemAware)
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        
        ' This opens the first screen when the application starts.
        ' Here, we are telling it to start with the Login Screen (LoginForm).
        Application.Run(New LoginForm())
    End Sub
End Module
