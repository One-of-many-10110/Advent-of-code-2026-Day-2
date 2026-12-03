Imports System

Module Program
    Sub Main(Args As String())
        Dim Inp as String = GetInput()
        Console.WriteLine($"The total distance traveled was {GetDistance(BuildLongestPath(GetFreq(Inp), Inp.Length))}")
    End Sub

    Function BuildLongestPath(Freq as Dictionary(Of String, integer), Len as integer) as String
        Dim Translator() as string =  {"r","o","y","g","b","v"}, CurrentSymbol as integer = 1, NewPath as string = ""
        For I as integer = 1 to Len - 1
            Do until Freq.Values(CurrentSymbol - 1) <> 0
                CurrentSymbol -= 1
                If CurrentSymbol = 0
                    CurrentSymbol = 6
                End If
            Loop
            NewPath &= Translator(CurrentSymbol - 1)
            Freq(Translator(CurrentSymbol - 1)) -= 1
        Next
        Return NewPath
    End Function

    Function GetDistance(Inp as string) as integer
        Dim Translator as New Dictionary(Of String, Integer) From {{"r",1},{"o",2},{"y",3},{"g",4},{"b",5},{"v",6}}, Distance as integer, CurrentSymbol as integer = 1, Difference as integer
        For each Waypoint as string in Inp
            If Translator.Keys.Contains(Waypoint)
                Difference = Translator(Waypoint) - CurrentSymbol
                If Difference <= 0 Then
                    Difference = 6 + Difference
                End If
                Distance += Difference
                CurrentSymbol = Translator(Waypoint)
            End if
        Next
        Return Distance
    End Function

    Function GetFreq(Inp as string) as Dictionary(Of String, Integer)
        Dim Freq as New Dictionary (Of String, integer) From {{"r",0},{"o",0},{"y",0},{"g",0},{"b",0},{"v",0}}
        For each Waypoint in Inp
            If Freq.Keys.Contains(Waypoint)
                Freq(Waypoint) += 1
            End if
        Next
        Return Freq
    End Function

    Function GetInput() as String
        Return Io.File.ReadallText(IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory + "../../../", "Input.txt"))
    End Function
End Module