Imports System.IO

Module Module1
    Sub Main()
        Console.Title = "Student Grade Analyzer - VB.NET"
        Console.ForegroundColor = ConsoleColor.Cyan
        Console.WriteLine("==========================================")
        Console.WriteLine("   STUDENT GRADE ANALYZER v1.0")
        Console.WriteLine("==========================================")
        Console.ResetColor()

        Dim filePath As String = "grades.txt"
        ProcessGrades(filePath)

        Console.WriteLine(vbCrLf & "Tekan sembarang tombol untuk keluar...")
        Console.ReadKey()
    End Sub

    Sub ProcessGrades(filePath As String)
        Try
            If Not File.Exists(filePath) Then
                Console.ForegroundColor = ConsoleColor.Red
                Console.WriteLine($"Error: File '{filePath}' tidak ditemukan!")
                Console.WriteLine("Buat file 'grades.txt' dengan format: Nama,Nilai")
                Console.ResetColor()
                Return
            End If

            Dim lines As String() = File.ReadAllLines(filePath)
            Dim totalScore As Double = 0
            Dim validCount As Integer = 0
            Dim passedCount As Integer = 0
            Dim failedCount As Integer = 0

            Console.WriteLine(vbCrLf & "Hasil Analisis Nilai:")
            Console.WriteLine(New String("-", 40))

            For Each line As String In lines
                If String.IsNullOrWhiteSpace(line) OrElse line.StartsWith("'") Then Continue For

                Dim parts As String() = line.Split(","c)
                If parts.Length < 2 Then
                    Console.WriteLine($"[Peringatan] Format tidak valid: {line}")
                    Continue For
                End If

                Dim studentName As String = parts(0).Trim()
                Dim score As Double

                If Not Double.TryParse(parts(1).Trim(), score) Then
                    Console.WriteLine($"[Peringatan] Nilai tidak valid untuk {studentName}: {parts(1)}")
                    Continue For
                End If

                Dim grade As String
                If score >= 90 Then
                    grade = "A"
                ElseIf score >= 80 Then
                    grade = "B"
                ElseIf score >= 70 Then
                    grade = "C"
                ElseIf score >= 60 Then
                    grade = "D"
                Else
                    grade = "E"
                End If

                Dim status As String
                If score >= 75 Then
                    status = "LULUS"
                    passedCount += 1
                Else
                    status = "TIDAK LULUS"
                    failedCount += 1
                End If

                Console.ForegroundColor = If(status = "LULUS", ConsoleColor.Green, ConsoleColor.Red)
                Console.WriteLine($"{studentName,-20} | {score,5:F1} | Grade: {grade} | {status}")
                Console.ResetColor()

                totalScore += score
                validCount += 1
            Next

            Console.WriteLine(New String("-", 40))
            If validCount > 0 Then
                Dim average As Double = totalScore / validCount
                Console.ForegroundColor = ConsoleColor.Yellow
                Console.WriteLine($"Rata-rata Kelas       : {average:F2}")
                Console.WriteLine($"Jumlah Siswa          : {validCount}")
                Console.WriteLine($"Lulus                 : {passedCount} ({passedCount / validCount * 100:F1}%)")
                Console.WriteLine($"Tidak Lulus           : {failedCount} ({failedCount / validCount * 100:F1}%)")
                Console.ResetColor()

                Console.Write("Rekomendasi           : ")
                If average >= 85 Then
                    Console.ForegroundColor = ConsoleColor.Green
                    Console.WriteLine("Kinerja kelas sangat baik!")
                ElseIf average >= 75 Then
                    Console.ForegroundColor = ConsoleColor.DarkYellow
                    Console.WriteLine("Kinerja kelas baik, perlu peningkatan minor.")
                Else
                    Console.ForegroundColor = ConsoleColor.Red
                    Console.WriteLine("Perlu intervensi pengajaran untuk peningkatan nilai.")
                End If
                Console.ResetColor()
            Else
                Console.ForegroundColor = ConsoleColor.Red
                Console.WriteLine("Tidak ada data valid untuk dianalisis!")
                Console.ResetColor()
            End If

        Catch ex As Exception
            Console.ForegroundColor = ConsoleColor.Red
            Console.WriteLine($"Terjadi kesalahan: {ex.Message}")
            Console.ResetColor()
        End Try
    End Sub
End Module