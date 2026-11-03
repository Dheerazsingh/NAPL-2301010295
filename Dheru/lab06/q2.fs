// Question 2: Checks whether a given integer is prime using a recursive/functional approach.
module Q2

open System

// Function to check if a number is prime using recursion and pattern matching
let isPrime n =
    match n with
    | n when n <= 1 -> false
    | 2 | 3 -> true
    | n when n % 2 = 0 -> false
    | _ ->
        let limit = int (sqrt (float n))
        let rec checkDivisor d =
            match d with
            | d when d > limit -> true
            | d when n % d = 0 -> false
            | _ -> checkDivisor (d + 2)
        checkDivisor 3

[<EntryPoint>]
let main argv =
    Console.WriteLine("==================================================")
    Console.WriteLine("    EXPERIMENT: PRIME NUMBER CHECKER (F#)        ")
    Console.WriteLine("==================================================")

    // Demonstrate with at least three sets of test inputs
    let testCases = [ 2; 17; 25; 29; 1; 49; 97; 100 ]

    Console.WriteLine("\n--- Testing with Multiple Inputs ---")
    testCases
    |> List.iter (fun num ->
        let status = if isPrime num then "PRIME" else "NOT PRIME"
        Console.WriteLine(sprintf "Input: %4d  -->  %s" num status)
    )

    // Interactive user testing
    Console.WriteLine("\n--- Interactive Input Test ---")
    Console.Write("Enter an integer to test: ")
    let input = Console.ReadLine()
    match Int32.TryParse(input) with
    | (true, value) ->
        let status = if isPrime value then "is a Prime number." else "is NOT a prime number."
        Console.WriteLine(sprintf "Result: %d %s" value status)
    | (false, _) ->
        Console.WriteLine("Invalid integer input.")

    0
