Public Class Organisme
    Protected strNaam As String
    Protected dblLeeftijd As Double

    Public Sub New(strNaam As String, dblLeeftijd As Double)
        Me.strNaam = strNaam
        Me.dblLeeftijd = dblLeeftijd
    End Sub

    'Leeftid wordt omgezet'
    Public Sub LeeftijdOmzetting()
        If dblLeeftijd * 365 > 365 Then 'wordt nbiet omgezet als hij meer dan 1 jaar uod is, dit wordt afgeprint.'
            dblLeeftijd = dblLeeftijd
            Console.WriteLine(strNaam & " is zo oud (in jaren): " & dblLeeftijd)
        ElseIf 30 < (dblLeeftijd * 365) < 365 Then 'wordt omgezet naar weken als hij meer dan 30 dagen maar minder dan aan jaar oud is, dit wordt afgeprint. '
            dblLeeftijd = dblLeeftijd * 52
            Console.WriteLine(strNaam & " is zo oud (in weken): " & dblLeeftijd)
        ElseIf (dblLeeftijd * 365) > 30 Then ' wordt omgezet naar dagen als hij jonger is dan een maand, dit wordt afgeprint.'
            dblLeeftijd = dblLeeftijd * 365
            Console.WriteLine(strNaam & " is zo oud (in dagen): " & dblLeeftijd)

        End If
    End Sub
    Public Overridable Sub Groei()
        Console.WriteLine("")
    End Sub
End Class


Public Class Plant
    Inherits Organisme
    Protected dblHoogte As Double

    Public Sub New(strNaam As String, dblLeeftijd As Double, dblHoogte As Double)
        MyBase.New(strNaam, dblLeeftijd)
        Me.dblHoogte = dblHoogte
    End Sub

    Public Overrides Sub Groei() 'De functie groei wordt overgerided en de hoogte stijgt met 1mm, dit wordt afgeprint.'
        dblHoogte += 0.001
        Console.WriteLine(strNaam & "is gegroeid, het is nu: " & dblHoogte & " meter hoog.")
        LeeftijdOmzetting()
    End Sub

    Public Overridable Sub Fotosynthese() ' het plant doet aan fotosynthese, dit wordt afgeprint.'
        Console.WriteLine(strNaam & " is bezig met fotosynthese!")
    End Sub
End Class

Public Class Boom
    Inherits Plant
    Private strTypeBlad As String
    Public Sub New(strNaam As String, dblLeeftijd As Double, dblHoogte As Double, strTypeBlad As String)
        MyBase.New(strNaam, dblLeeftijd, dblHoogte)
        Me.strTypeBlad = strTypeBlad
    End Sub

    Public Overrides Sub Groei() 'De functie groei wordt overgerided en de hoogte stijgt met 2mm, dit wordt afgeprint.'
        dblHoogte += 0.002
        Console.WriteLine(strNaam & " is gegroeid met het type blad: " & strTypeBlad)
        Console.WriteLine("De nieuwe hoogte van de boom is: " & dblHoogte & " meter.")
        LeeftijdOmzetting()
    End Sub

End Class


Public Class Dier
    Inherits Organisme
    Protected strGeluidDier As String

    Public Sub New(strNaam As String, dblLeeftijd As Double, strGeluidDier As String)
        MyBase.New(strNaam, dblLeeftijd)
        Me.strGeluidDier = strGeluidDier
    End Sub

    Public Overrides Sub Groei() 'De functie groei wordt overgerided en het dier groeit op een unieke manier, dit wordt afgeprint.'
        Console.WriteLine(strNaam & " groeit op een unieke dierlijke manier")
        LeeftijdOmzetting()
    End Sub

    Public Overridable Sub MaakGeluid() 'Het dier maakt een geluid, dit wordt afgeprint.'
        Console.WriteLine(strGeluidDier)
    End Sub

End Class


Public Class Vogel 'De klasse vogel erft over van dier en krijgt een extra veld: spanwijdte van vleugels'
    Inherits Dier
    Private strSpanwijdteVmleugels As String

    Public Sub New(strNaam As String, dblLeeftijd As Double, strGeluidDier As String, strSpanwijdteVmleugels As String)
        MyBase.New(strNaam, dblLeeftijd, strGeluidDier)
        Me.strSpanwijdteVmleugels = strSpanwijdteVmleugels
    End Sub
End Class
Module Program
    Sub Main(args As String())
        'Volgende obj heeft deze velden: (Naam,Leeftijd,Hoogte)'
        Dim objBlauweKorenBloem As New Plant("Blauwe korenbloem", 0.1, 0.05 / 100)

        'Volgend object heeft volgende velden: (Naam, Leeftijd, Hoogte, Type van het blad)'
        Dim objEik As New Boom("Eik", 50, 15, "Eivormig")
        'Volgend object heeft volgende velden: (Naam, Leeftijd, Geluid)'
        Dim objAdelaar As New Vogel("Zeearend", 5, " Krijs", 2)

        objEik.Groei()
        objEik.Fotosynthese()
        Console.WriteLine("---")

        objBlauweKorenBloem.Groei()
        objBlauweKorenBloem.Fotosynthese()
        Console.WriteLine("---")

        objAdelaar.Groei()
        objAdelaar.MaakGeluid()
        Console.WriteLine("---")
    End Sub
End Module
