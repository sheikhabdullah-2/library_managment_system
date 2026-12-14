use LibraryDB
select *from Book
select * from Issue
--//////////BOOK/////////////
-- 1. DISPLAY ALL BOOKS
CREATE OR ALTER PROCEDURE GetAllBooks
AS
BEGIN
    SELECT * FROM Book;
END;
GO

-- 2. ADD BOOK
CREATE OR ALTER PROCEDURE AddBook
    @BookID INT,
    @ISBN VARCHAR(50),
    @AdminID INT,
    @Title VARCHAR(100),
    @Author VARCHAR(100),
    @Category VARCHAR(50),
    @Quantity INT
AS
BEGIN
    IF EXISTS (SELECT 1 FROM Book WHERE Book_ID = @BookID)
    BEGIN
        PRINT 'Book ID already exists.';
        RETURN;
    END

    INSERT INTO Book
    (Book_ID, ISBN, Admin_ID, Title, Author, Category, Quantity)
    VALUES
    (@BookID, @ISBN, @AdminID, @Title, @Author, @Category, @Quantity);

    PRINT 'Book added successfully.';
END;


-- 3. UPDATE BOOK
CREATE OR ALTER PROCEDURE UpdateBook
    @BookID INT,
    @ISBN VARCHAR(50),
    @AdminID INT,
    @Title VARCHAR(100),
    @Author VARCHAR(100),
    @Category VARCHAR(50),
    @Quantity INT
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM Book WHERE Book_ID = @BookID)
    BEGIN
        PRINT 'Book ID not found.';
        RETURN;
    END

    UPDATE Book
    SET ISBN = @ISBN,
        Admin_ID = @AdminID,
        Title = @Title,
        Author = @Author,
        Category = @Category,
        Quantity = @Quantity
    WHERE Book_ID = @BookID;

    PRINT 'Book updated successfully.';
END;


-- 4. DELETE BOOK
CREATE OR ALTER PROCEDURE DeleteBook
    @BookID INT
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM Book WHERE Book_ID = @BookID)
    BEGIN
        PRINT 'Book ID not found.';
        RETURN;
    END

    DELETE FROM Book
    WHERE Book_ID = @BookID;

    PRINT 'Book deleted successfully.';
END;

-- 5. SEARCH BOOK
CREATE OR ALTER PROCEDURE SearchBook
    @Search VARCHAR(100)
AS
BEGIN
    SELECT *
    FROM Book
    WHERE Title LIKE '%' + @Search + '%'
       OR ISBN LIKE '%' + @Search + '%'
       OR Author LIKE '%' + @Search + '%';
END;
--////////////////MEMBER////////////
-- 1. Get All Members
CREATE OR ALTER PROCEDURE GetAllMembers
AS
BEGIN
    SELECT * FROM Member;
END;
GO

-- 2. Add Member
CREATE OR ALTER PROCEDURE AddMember
    @ID INT,
    @Name VARCHAR(100),
    @Email VARCHAR(100),
    @Phone VARCHAR(20),
    @Address VARCHAR(200)
AS
BEGIN
    IF EXISTS (SELECT 1 FROM Member WHERE Member_ID = @ID)
    BEGIN
        RAISERROR('Member ID already exists!', 16, 1);
        RETURN;
    END

    INSERT INTO Member
    (Member_ID, Name, Email, Phone, Address)
    VALUES
    (@ID, @Name, @Email, @Phone, @Address);

    PRINT 'Member Added Successfully!';
END;
GO
-- 3. Update Member
CREATE OR ALTER PROCEDURE UpdateMember
    @ID INT,
    @Name VARCHAR(100),
    @Email VARCHAR(100),
    @Phone VARCHAR(20),
    @Address VARCHAR(200)
AS
BEGIN
    UPDATE Member
    SET Name = @Name,
        Email = @Email,
        Phone = @Phone,
        Address = @Address
    WHERE Member_ID = @ID;

    IF @@ROWCOUNT = 0
        THROW 50002, 'Member ID not found!', 1;
END;
GO

-- 4. Delete Member
CREATE OR ALTER PROCEDURE DeleteMember
    @ID INT
AS
BEGIN
    DELETE FROM Member
    WHERE Member_ID = @ID;

    IF @@ROWCOUNT = 0
        THROW 50003, 'Member ID not found!', 1;
END;
go
-- 5. Search Member
CREATE OR ALTER PROCEDURE SearchMember
    @Search VARCHAR(100)
AS
BEGIN
    SELECT *
    FROM Member
    WHERE Name LIKE '%' + @Search + '%'
       OR Email LIKE '%' + @Search + '%'
       OR Phone LIKE '%' + @Search + '%';
END;
--/////////////////RETURNBOOK//////
GO

-- 1. Load Issue IDs
CREATE OR ALTER PROCEDURE GetIssueIDs
AS
BEGIN
    SELECT Issue_ID FROM Issue;
END;
GO

--2.  add return book
CREATE OR ALTER PROCEDURE AddReturn
    @ReturnID INT,
    @IssueID INT,
    @ReturnDate DATE
AS
BEGIN
    IF EXISTS (
        SELECT 1 FROM Return_Book
        WHERE Return_ID = @ReturnID
    )
    BEGIN
        RAISERROR('Return ID already exists!', 16, 1);
        RETURN;
    END

    IF NOT EXISTS (
        SELECT 1 FROM Issue
        WHERE Issue_ID = @IssueID
    )
    BEGIN
        RAISERROR('Issue ID not found!', 16, 1);
        RETURN;
    END

    IF EXISTS (
        SELECT 1 FROM Return_Book
        WHERE Issue_ID = @IssueID
    )
    BEGIN
        RAISERROR('This book has already been returned!', 16, 1);
        RETURN;
    END

    INSERT INTO Return_Book
    (Return_ID, Issue_ID, Return_Date)
    VALUES
    (@ReturnID, @IssueID, @ReturnDate);
END;
GO

--3. GetAllReturns
CREATE OR ALTER PROCEDURE GetAllReturns
AS
BEGIN
    SELECT * FROM Return_Book;
END;

--//////////////issue book////////////
go
-- 1. Get Book IDs
CREATE OR ALTER PROCEDURE GetBookIDs
AS
BEGIN
    SELECT Book_ID
    FROM Book
    WHERE Quantity > 0;
END;
GO

-- 2. Get Member IDs
CREATE OR ALTER PROCEDURE GetMemberIDs
AS
BEGIN
    SELECT Member_ID
    FROM Member;
END;
GO

-- 3. Add Issue
CREATE OR ALTER PROCEDURE AddIssue
    @IssueID INT,
    @BookID INT,
    @MemberID INT,
    @IssueDate DATE,
    @DueDate DATE
AS
BEGIN
    IF EXISTS (SELECT 1 FROM Issue WHERE Issue_ID = @IssueID)
    BEGIN
        RAISERROR('Issue ID already exists!', 16, 1);
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM Book WHERE Book_ID = @BookID)
    BEGIN
        RAISERROR('Book ID not found!', 16, 1);
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM Member WHERE Member_ID = @MemberID)
    BEGIN
        RAISERROR('Member ID not found!', 16, 1);
        RETURN;
    END

    IF (SELECT Quantity FROM Book WHERE Book_ID = @BookID) <= 0
    BEGIN
        RAISERROR('Book is not available!', 16, 1);
        RETURN;
    END

    IF @DueDate < @IssueDate
    BEGIN
        RAISERROR('Due Date cannot be before Issue Date!', 16, 1);
        RETURN;
    END

    INSERT INTO Issue
    (Issue_ID, Book_ID, Member_ID, Issue_Date, Due_Date)
    VALUES
    (@IssueID, @BookID, @MemberID, @IssueDate, @DueDate);

    UPDATE Book
    SET Quantity = Quantity - 1
    WHERE Book_ID = @BookID;
END;
GO

-- 4. Get All Issues
CREATE OR ALTER PROCEDURE GetAllIssues
AS
BEGIN
    SELECT * FROM Issue;
END;
--//////////////////////////triggers/////////////////////////////////////////////
--trigger issue book
CREATE TRIGGER trg_IssueBook
ON Issue
AFTER INSERT
AS
BEGIN
    UPDATE Book
    SET Quantity = Quantity - 1
    WHERE Book_ID IN
    (
        SELECT Book_ID FROM inserted
    );
END
--trigger return book
CREATE TRIGGER trg_ReturnBook
ON Return_Book
AFTER INSERT
AS
BEGIN
    UPDATE Book
    SET Quantity = Quantity + 1
    WHERE Book_ID IN
    (
        SELECT Issue.Book_ID
        FROM Issue
        INNER JOIN inserted
        ON Issue.Issue_ID = inserted.Issue_ID
    );
END
--/////////trigger prevent book
CREATE TRIGGER trg_PreventBookDelete
ON Book
INSTEAD OF DELETE
AS
BEGIN
    IF EXISTS
    (
        SELECT *
        FROM Issue
        INNER JOIN deleted
        ON Issue.Book_ID = deleted.Book_ID
    )
    BEGIN
        PRINT 'Cannot delete this book because it has issue history.';
        RETURN;
    END

    DELETE FROM Book
    WHERE Book_ID IN
    (
        SELECT Book_ID FROM deleted
    );
END
---////////////trigger prevent dublicate rreturn
CREATE TRIGGER trg_PreventDuplicateReturng
ON Return_Book
AFTER INSERT
AS
BEGIN
    IF EXISTS
    (
        SELECT Issue_ID
        FROM Return_Book
        GROUP BY Issue_ID
        HAVING COUNT(*) > 1
    )
    BEGIN
        PRINT 'This book has already been returned.';
        ROLLBACK TRANSACTION;
        RETURN;
    END
END