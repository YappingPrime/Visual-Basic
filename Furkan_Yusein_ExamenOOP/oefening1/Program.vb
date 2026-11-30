Imports System

Public Class SortedDeck
    Protected intCurrentSuit As Integer
    Protected intCurrentValue As Integer

    Public Sub New()
        Me.intCurrentSuit = 0
        Me.intCurrentValue = 0
    End Sub
    Public Sub ShowNextCard()
        Dim suits As String() = {"Harten", "Ruiten", "Schoppen", "Klaveren"}
        Dim values As String() = {"2", "3", "4", "5", "6", "7", "8", "9", "10", "Boer", "Dame", "Heer", "Aas", "2", "3", "4", "5", "6", "7", "8", "9", "10", "Boer", "Dame", "Heer", "Aas", "2", "3", "4", "5", "6", "7", "8", "9", "10", "Boer", "Dame", "Heer", "Aas", "2", "3", "4", "5", "6", "7", "8", "9", "10", "Boer", "Dame", "Heer", "Aas"}
        Console.WriteLine(values(intCurrentValue) & " van " & suits(Int(intCurrentValue / 13)))
        IncrementCard()

    End Sub

    Private Function IncrementCard()
        intCurrentValue += 1
        Return intCurrentValue
    End Function

End Class
Module Program
    Sub Main(args As String())
        Dim myDeck As New SortedDeck()

        Console.WriteLine("De getrokken kaarten zijn:")
        For i As Integer = 1 To 53
            myDeck.ShowNextCard()
        Next
    End Sub
End Module
