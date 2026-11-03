// Question 3: String Processing with Pattern Matching (Exp 10)
open System
open System.Text.RegularExpressions

// Task 1: Reverse a string and check if it is a palindrome
let checkPalindrome (s: string) =
    let reversed = s |> Seq.toList |> List.rev |> List.toArray |> String
    let isPal = String.Equals(s, reversed, StringComparison.OrdinalIgnoreCase)
    (reversed, isPal)

// Task 2: Transform string based on character types
// - convert to uppercase if entirely alphabetic
// - double if entirely numeric
// - leave unchanged if mixed
let isAllAlpha (s: string) =
    s.Length > 0 && s |> Seq.forall Char.IsLetter

let isAllNumeric (s: string) =
    s.Length > 0 && s |> Seq.forall Char.IsDigit

let transformString (s: string) =
    match s with
    | s when isAllAlpha s ->
        s.ToUpper()
    | s when isAllNumeric s ->
        match Int64.TryParse(s) with
        | (true, n) -> string (n * 2L)
        | _ -> s + s
    | _ ->
        s

// Task 3: Validate email address format using Regex library & pattern matching
let validateEmail (email: string) =
    let pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$"
    match Regex.IsMatch(email, pattern) with
    | true -> "Valid Email"
    | false -> "Invalid Email"

[<EntryPoint>]
let main argv =
    Console.WriteLine("================================================================")
    Console.WriteLine("       EXPERIMENT 10: STRING PROCESSING WITH PATTERN MATCHING   ")
    Console.WriteLine("================================================================")

    // (1) Demonstrate Task 1: Reverse and Palindrome Check (at least 3 test inputs)
    Console.WriteLine("\n[Task 1: Reverse & Palindrome Check]")
    let palindromeTests = [ "racecar"; "madam"; "hello"; "Step on no pets" ]
    palindromeTests
    |> List.iter (fun str ->
        let (rev, isPal) = checkPalindrome str
        let palResult = if isPal then "PALINDROME" else "NOT a palindrome"
        Console.WriteLine(sprintf "  Input: \"%s\" -> Reversed: \"%s\" [%s]" str rev palResult)
    )

    // (2) Demonstrate Task 2: String Transformation (at least 3 test inputs)
    Console.WriteLine("\n[Task 2: String Transformation]")
    let transformTests = [ "functional"; "125"; "hello123"; "UPPER" ]
    transformTests
    |> List.iter (fun str ->
        let transformed = transformString str
        Console.WriteLine(sprintf "  Input: \"%s\" -> Transformed: \"%s\"" str transformed)
    )

    // (3) Demonstrate Task 3: Email Validation (at least 3 test inputs)
    Console.WriteLine("\n[Task 3: Email Address Validation]")
    let emailTests = [ "student@university.edu"; "user.name@gmail.com"; "invalid-email@com"; "plainaddress" ]
    emailTests
    |> List.iter (fun email ->
        let status = validateEmail email
        Console.WriteLine(sprintf "  Input: \"%-25s\" -> %s" email status)
    )

    0

