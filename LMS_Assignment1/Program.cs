var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
//1: Login and Registration: staff will be able to register and log in to the system.
app.MapPost("/staff-register", () => "Staff registration completed");
app.MapPost("/staff-login", () => "Staff login completed");

//2: Dashboard: A dashboard will be created for staff to view important information about books,
//borrowings, and readers.
app.MapGet("/dashboard", () => "Dashboard: 100Total books, 12 overdue, 19 Active readers");

//3: Manage books: Staff will be able to add, edit, and delete books. The system will also track book
//availability.
app.MapGet("/books", () => "Showing all list of books");
app.MapPost("/books", () => "The book was added");
app.MapPut("/books/{id}", (int id) => $"Book id {id} availability updated");
app.MapDelete("/books/{id}", (int id) => $"Book id {id} deleted");

//4: Manage borrowings: Staff will be able to create, modify, and cancel borrowings for readers. The
//system will track borrow dates, book details, and reader information
app.MapGet("/borrowings", () => "Showing all borrowing list");
app.MapPost("/borrowings", () => "New borrowing record created");
app.MapPut("/borrowings/{id}", (int id) => $"Borrowing record {id} modified");
app.MapDelete("/borrowings/{id}", (int id) => $"Borrowing record {id} canceled");

//5: Reader Management: Staff will be able to manage reader data, including adding new reader,
//editing existing ones, and deleting old ones
app.MapGet("/reders", () => "showing all readers");
app.MapPost("/readers", () => "New reader added");
app.MapPut("/readers/{id}", (int id) => $"Reader id {id} updated");
app.MapDelete("/readers/{id}", (int id) => $"Reader id {id} deleted");

//6: Reports: Staff will be able to generate reports based on various criteria, such as borrowing dates,
//book types, or reader demographics. 
app.MapGet("/reports", () => "Reports generated based on borrowing dates and readers demographics");

//7: Overdue: The system will automatically calculate the charges for overdue
app.MapGet("/overdue", () => "Overdue charges calculated for all late returns");

app.Run();

