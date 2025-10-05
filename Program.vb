Module Program
    Sub Main()
        ' Input bilangan dari user
        Console.Write("Masukkan bilangan pertama: ")
        Dim a As Integer = Convert.ToInt32(Console.ReadLine())

        Console.Write("Masukkan bilangan kedua: ")
        Dim b As Integer = Convert.ToInt32(Console.ReadLine())

        ' Operasi dengan syarat hasil tidak boleh minus (pakai Math.Max)
        Dim penjumlahan As Integer = Math.Max(a + b, 0)
        Dim perkalian As Integer = Math.Max(a * b, 0)

        Dim pembagian As String
        Dim modulus As String

        If b <> 0 Then
            ' pembagian bisa dibuat float agar lebih jelas
            Dim hasilBagi As Double = a / b
            pembagian = Math.Max(hasilBagi, 0).ToString()

            Dim hasilMod As Integer = a Mod b
            modulus = Math.Max(hasilMod, 0).ToString()
        Else
            pembagian = "Tidak bisa dibagi dengan 0"
            modulus = "Tidak bisa modulus dengan 0"
        End If

        ' Output
        Console.WriteLine(vbCrLf & "Hasil Operasi:")
        Console.WriteLine("Penjumlahan: " & penjumlahan)
        Console.WriteLine("Perkalian  : " & perkalian)
        Console.WriteLine("Pembagian  : " & pembagian)
        Console.WriteLine("Modulus    : " & modulus)

        Console.ReadLine()
    End Sub
End Module
