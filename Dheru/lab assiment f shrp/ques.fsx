
#r "nuget: Microsoft.Data.Sqlite"

open System
open Microsoft.Data.Sqlite

type Book = {
    Id: int
    Title: string
    Author: string
    Price: float
    IsAvailable: bool

let connectionString = "Data Source=library.db"

let initializeDatabase () =
    async {
        use conn = new SqliteConnection(connectionString)
        do! conn.OpenAsync() |> Async.AwaitTask

        use cmd = conn.CreateCommand()

        cmd.CommandText <-
            """CREATE TABLE IF NOT EXISTS Books (
                Id INTEGER PRIMARY KEY,
                Title TEXT NOT NULL,
                Author TEXT NOT NULL,
                Price REAL NOT NULL,
                IsAvailable INTEGER NOT NULL
            )"""

        let! _ = cmd.ExecuteNonQueryAsync() |> Async.AwaitTask
        return ()
    }

let addBook (book: Book) =
    async {
        if book.Id <= 0 || String.IsNullOrWhiteSpace(book.Title)
           || String.IsNullOrWhiteSpace(book.Author)
           || book.Price < 0.0 then
            return Error "Invalid book details"

        else
            use conn = new SqliteConnection(connectionString)
            do! conn.OpenAsync() |> Async.AwaitTask

            use cmd = conn.CreateCommand()

            cmd.CommandText <-
                """INSERT OR IGNORE INTO Books
                   VALUES (@id, @title, @author, @price, @available)"""

            cmd.Parameters.AddWithValue("@id", book.Id) |> ignore
            cmd.Parameters.AddWithValue("@title", book.Title) |> ignore
            cmd.Parameters.AddWithValue("@author", book.Author) |> ignore
            cmd.Parameters.AddWithValue("@price", book.Price) |> ignore
            cmd.Parameters.AddWithValue("@available",
                if book.IsAvailable then 1 else 0) |> ignore

            let! rows = cmd.ExecuteNonQueryAsync() |> Async.AwaitTask

            if rows = 0 then
                return Error "Book ID already exists"
            else
                return Ok rows

/
let updateBook id newTitle newPrice =
    async {
        use conn = new SqliteConnection(connectionString)
        do! conn.OpenAsync() |> Async.AwaitTask

        use cmd = conn.CreateCommand()

        cmd.CommandText <-
            "UPDATE Books SET Title=@title, Price=@price WHERE Id=@id"

        cmd.Parameters.AddWithValue("@title", newTitle) |> ignore
        cmd.Parameters.AddWithValue("@price", newPrice) |> ignore
        cmd.Parameters.AddWithValue("@id", id) |> ignore

        let! rows = cmd.ExecuteNonQueryAsync() |> Async.AwaitTask

        if rows = 0 then
            return Error "Book not found"
        else
            return Ok rows
    }


let deleteBook id =
    async {
        use conn = new SqliteConnection(connectionString)
        do! conn.OpenAsync() |> Async.AwaitTask

        use cmd = conn.CreateCommand()
        cmd.CommandText <- "DELETE FROM Books WHERE Id=@id"

        cmd.Parameters.AddWithValue("@id", id) |> ignore

        let! rows = cmd.ExecuteNonQueryAsync() |> Async.AwaitTask

        if rows = 0 then
            return Error "Book not found"
        else
            return Ok rows
    
let availableBooks books =
    books
    |> List.filter (fun book -> book.IsAvailable)

let getBookPrices books =
    books
    |> List.map (fun book -> book.Price)
    let book1 = {
        Id = 1
        Title = "Go Programming"
        Author = "John"
        Price = 500.0
        IsAvailable = true
    }

    let book2 = {
        Id = 2
        Title = "Python Programming"
        Author = "David"
        Price = 300.0
        IsAvailable = false
    }

  
