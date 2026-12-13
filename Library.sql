CREATE DATABASE LibraryDB;
USE LibraryDB;
-- =========================================
-- 1. ADMIN
-- =========================================

CREATE TABLE Admin
(
    Admin_ID INT CONSTRAINT pk_Admin PRIMARY KEY,
    Username VARCHAR(50) NOT NULL UNIQUE,
    Password VARCHAR(100) NOT NULL
)
-- =========================================
-- 2. BOOK
-- =========================================

CREATE TABLE Book
(
    Book_ID INT CONSTRAINT pk_Book PRIMARY KEY,
    ISBN VARCHAR(20) NOT NULL UNIQUE,
    Admin_ID INT NOT NULL,
    Title VARCHAR(150) NOT NULL,
    Author VARCHAR(100) NOT NULL,
    Category VARCHAR(100) NOT NULL,
    Quantity INT NOT NULL CHECK (Quantity >= 0),

    CONSTRAINT fk_Book_Admin
        FOREIGN KEY (Admin_ID)
        REFERENCES Admin(Admin_ID)
)
-- =========================================
-- 3. MEMBER
-- =========================================

CREATE TABLE Member
(
    Member_ID INT CONSTRAINT pk_Member PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    Email VARCHAR(100) NOT NULL UNIQUE,
    Phone VARCHAR(20),
    Address VARCHAR(200)
)
-- =========================================
-- 4. ISSUE
-- =========================================

CREATE TABLE Issue
(
    Issue_ID INT CONSTRAINT pk_Issue PRIMARY KEY,
    Book_ID INT NOT NULL,
    Member_ID INT NOT NULL,
    Issue_Date DATE NOT NULL,
    Due_Date DATE NOT NULL,

    CONSTRAINT fk_Issue_Book
        FOREIGN KEY (Book_ID)
        REFERENCES Book(Book_ID),

    CONSTRAINT fk_Issue_Member
        FOREIGN KEY (Member_ID)
        REFERENCES Member(Member_ID),

    CHECK (Due_Date >= Issue_Date)
)
-- =========================================
-- 5. RETURN BOOK
-- =========================================

CREATE TABLE Return_Book
(
    Return_ID INT CONSTRAINT pk_Return PRIMARY KEY,
    Issue_ID INT NOT NULL,
    Return_Date DATE NOT NULL,

    CONSTRAINT fk_Return_Issue
        FOREIGN KEY (Issue_ID)
        REFERENCES Issue(Issue_ID)
)
-- =========================================
-- INSERT ADMIN
-- =========================================

INSERT INTO Admin
VALUES
(1, 'admin1', '12345');
-- =========================================
-- INSERT BOOK
-- =========================================

INSERT INTO Book
VALUES
(1, '9780131103627', 1, 'The C Programming Language', 'Brian Kernighan', 'Programming', 5);

INSERT INTO Book
VALUES
(2, '9780132350884', 1, 'Clean Code', 'Robert C. Martin', 'Programming', 4);

INSERT INTO Book
VALUES
(3, '9780262033848', 1, 'Introduction to Algorithms', 'Thomas H. Cormen', 'Algorithms', 3);

INSERT INTO Book
VALUES
(4, '9780134685991', 1, 'Effective Java', 'Joshua Bloch', 'Programming', 6);

INSERT INTO Book
VALUES
(5, '9781491950296', 1, 'Learning SQL', 'Alan Beaulieu', 'Database', 7);

INSERT INTO Book
VALUES
(6, '9780596009205', 1, 'Head First Java', 'Kathy Sierra', 'Java', 4);
------------------------
INSERT INTO Book
VALUES
(7, '9780261452848', 1, 'Introduction to Python', 'Harry', 'Programming', 3);

INSERT INTO Book
VALUES
(8, '9721546815896', 1, 'Mass communications', 'James', 'Space', 6);

INSERT INTO Book
VALUES
(9, '9781545623562', 1, 'Calculas', 'Reacher', 'Math', 7);

INSERT INTO Book
VALUES
(10, '9714857859621', 1, 'Java Script', 'Ryan', 'Programming', 4);

-- =========================================
-- INSERT MEMBER
-- =========================================

INSERT INTO Member
VALUES
(1, 'Ali Khan', 'ali@gmail.com', '03001234567', 'Rawalpindi');

INSERT INTO Member
VALUES
(2, 'Ahmed Raza', 'ahmed@gmail.com', '03111234567', 'Islamabad');

INSERT INTO Member
VALUES
(3, 'Sara Ahmed', 'sara@gmail.com', '03221234567', 'Rawalpindi');

INSERT INTO Member
VALUES
(4, 'Hassan Ali', 'hassan@gmail.com', '03331234567', 'Islamabad');

INSERT INTO Member
VALUES
(5, 'Ayesha Malik', 'ayesha@gmail.com', '03441234567', 'Lahore');
------------------

INSERT INTO Member
VALUES
(6, 'Basit Mughal', 'basit@gmail.com', '03355124562', 'Rawalpindi');

INSERT INTO Member
VALUES
(7, 'Bilal Ghani', 'bilal@gmail.com', '03154896524', 'Kashmir');

INSERT INTO Member
VALUES
(8, 'Subhan Khan', 'subhan@gmail.com', '03366448899', 'Rawalpindi');

INSERT INTO Member
VALUES
(9, 'Rana Sanaullah', 'rana@gmail.com', '03441234567', 'Chakwal');

INSERT INTO Member
VALUES
(10, 'Usman Malik', 'usman@gmail.com', '03355478126', 'Karachi');

-- =========================================
-- INSERT ISSUE
-- =========================================

INSERT INTO Issue
VALUES
(1, 1, 1, '2026-09-01', '2026-09-15');

INSERT INTO Issue
VALUES
(2, 2, 2, '2026-09-03', '2026-09-17');

INSERT INTO Issue
VALUES
(3, 3, 3, '2026-09-05', '2026-09-19');

INSERT INTO Issue
VALUES
(4, 5, 9, '2026-09-10', '2026-09-24');

INSERT INTO Issue
VALUES
(5, 6, 5, '2026-09-12', '2026-09-26');
---------------
INSERT INTO Issue
VALUES
(6, 7, 6, '2026-09-09', '2026-09-16');
INSERT INTO Issue
VALUES
(7, 8, 4, '2026-09-02', '2026-09-08');
INSERT INTO Issue
VALUES
(8, 9, 7, '2026-09-06', '2026-09-12');
INSERT INTO Issue
VALUES
(9, 10, 8, '2026-09-03', '2026-09-09');
INSERT INTO Issue
VALUES
(10, 4, 10, '2026-09-15', '2026-09-28');

-- =========================================
-- INSERT RETURN BOOK
-- =========================================

INSERT INTO Return_Book
VALUES
(1, 1, '2026-09-14');

INSERT INTO Return_Book
VALUES
(2, 2, '2026-09-16');

INSERT INTO Return_Book
VALUES
(3, 3, '2026-09-18');
-- =========================================
-- CHECK TABLES
-- =========================================

SELECT * FROM Admin;
SELECT * FROM Book;
SELECT * FROM Member;
SELECT * FROM Issue;
SELECT * FROM Return_Book;

-- ==========================================
alter PROC AddMember
    @id INT,
    @name VARCHAR(20),
    @email VARCHAR(20),
    @phone VARCHAR(20),
    @address VARCHAR(200)
AS
BEGIN

    -- Name and category cannot be NULL
    IF @name IS NULL OR @email IS NULL or @phone is null or @address is null
    BEGIN
        PRINT 'Name and category are required';
        RETURN;
    END

    if 

    -- Stock cannot be negative
    IF @stock < 0
    BEGIN
        PRINT 'Stock must be positive';
        RETURN;
    END

    -- Price must be greater than 0
    IF @price <= 0
    BEGIN
        PRINT 'Price must be greater than 0';
        RETURN;
    END

    INSERT INTO productt
    VALUES (@id, @name, @cate, @price, @stock, 0);

END
EXEC insertinProd 20, 'toffee', 'sweet', 100, -3, 0;
select * from productt
--//////////////////////////////////////////////////--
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

CREATE TRIGGER trg_PreventDuplicateReturn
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
--////////////////////////////////
 
USE LibraryDB

/* 1. SCALAR-VALUED FUNCTIONS */

/* 1. Total books issued by member */
ALTER FUNCTION fn_TotalBooksIssued(@Member_ID INT)
RETURNS INT
AS
BEGIN
DECLARE @TOTAL INT
SELECT @TOTAL = COUNT(*) FROM Issue WHERE Member_ID = @Member_ID
RETURN @TOTAL
END

/* 2. Available quantity of book */
alter FUNCTION dbo.fn_AvailableQuantity(@Book_ID INT)
RETURNS INT
AS
BEGIN
DECLARE @QUANTITY INT
SELECT @QUANTITY = Quantity FROM Book WHERE Book_ID = @Book_ID
RETURN ISNULL(@QUANTITY, 0)
END

/* 3. Days overdue */
CREATE FUNCTION dbo.fn_DaysOverdue(@Issue_ID INT, @Today DATE)
RETURNS INT
AS
BEGIN
DECLARE @DAYS INT

IF NOT EXISTS (SELECT * FROM Issue WHERE Issue_ID = @Issue_ID)
RETURN 0

IF EXISTS (SELECT * FROM Return_Book WHERE Issue_ID = @Issue_ID)
RETURN 0

SELECT @DAYS = DATEDIFF(DAY, Due_Date, @Today)
FROM Issue
WHERE Issue_ID = @Issue_ID AND Due_Date < @Today

RETURN ISNULL(@DAYS, 0)
END

/* 4. Total issues of a member */
CREATE FUNCTION dbo.fn_TotalIssues(@Member_ID INT)
RETURNS INT
AS
BEGIN
DECLARE @TOTAL INT
SELECT @TOTAL = COUNT(*) FROM Issue WHERE Member_ID = @Member_ID
RETURN @TOTAL
END


/* 2. INLINE TABLE VALUED FUNCTIONS */

/* 5. Books by category */
CREATE FUNCTION fn_BooksByCategory(@Category VARCHAR(100))
RETURNS TABLE
AS
RETURN
(
SELECT * FROM Book WHERE Category=@Category
)

 
/* 6. Member book details */
CREATE FUNCTION fn_MemberBookDetails(@Member_ID INT)
RETURNS TABLE
AS
RETURN
(
SELECT M.Member_ID, M.Name, B.Title, I.Issue_Date, I.Due_Date
FROM Member M
INNER JOIN Issue I ON M.Member_ID = I.Member_ID
INNER JOIN Book B ON I.Book_ID = B.Book_ID
WHERE M.Member_ID = @Member_ID
)

/* 7. Books by quantity */
alter FUNCTION fn_BooksByQuantity(@Quantity INT)
RETURNS TABLE
AS
RETURN
(
SELECT * FROM Book WHERE Quantity = @Quantity
)

/* 3. MULTI STATEMENT TABLE VALUED FUNCTIONS */

/* 8. Member details */
CREATE FUNCTION fn_MemberDetails(@Member_ID INT)
RETURNS @Result TABLE
(
Member_ID INT,
Name VARCHAR(100),
Email VARCHAR(100),
Phone VARCHAR(20)
)
AS
BEGIN
INSERT INTO @Result SELECT Member_ID, Name, Email, Phone FROM Member
WHERE Member_ID = @Member_ID

RETURN
END

/* 9. Books with low quantity */
CREATE FUNCTION fn_LowQuantityBooks(@Quantity INT)
RETURNS @Result TABLE
(
Book_ID INT,
Title VARCHAR(150),
Quantity INT
)
AS
BEGIN
INSERT INTO @Result
SELECT Book_ID, Title, Quantity FROM Book WHERE Quantity <= @Quantity

RETURN
END

/* 10. Books by category count */
CREATE FUNCTION fn_BooksByCategoryCount(@MinimumBooks INT)
RETURNS @Result TABLE
(
Category VARCHAR(100),
TotalBooks INT
)
AS
BEGIN
INSERT INTO @Result SELECT Category, COUNT(*) FROM Book GROUP BY Category HAVING COUNT(*) >= @MinimumBooks

RETURN
END

/* TESTING  */

/* 1. Total books issued by member */
SELECT dbo.fn_TotalBooksIssued(1) AS Total_Books_Issued

/* 2. Available quantity of Book 1 */
SELECT dbo.fn_AvailableQuantity(1) AS Available_Quantity

/* 3. Days overdue for Issue 4 */
SELECT dbo.fn_DaysOverdue(4,'2026-10-15') AS Days_Overdue

/* 4. Total issues of Member 9 */
SELECT dbo.fn_TotalIssues(9) AS Total_Issues

/* 5. Programming books */
SELECT * FROM dbo.fn_BooksByCategory('Programming')

/* 6. Current books of Member 9 */
SELECT * FROM dbo.fn_MemberBookDetails(1)
select * from book
/* 7. Books by Quantity */
SELECT * FROM dbo.fn_BooksByQuantity(2)

/* 8. Member details */
SELECT * FROM dbo.fn_MemberDetails(1)

/* 9. Books with low quantity */
SELECT * FROM dbo.fn_LowQuantityBooks(5)

/* 10. Books by category count */
SELECT * FROM dbo.fn_BooksByCategoryCount(2)

--//////////////////////////////////////////////////
 
USE LibraryDB

/* 1. ADD MEMBER */
CREATE PROCEDURE AddMember
@Member_ID INT,
@Name VARCHAR(100),
@Email VARCHAR(100),
@Phone VARCHAR(20),
@Address VARCHAR(200)
AS
BEGIN
IF EXISTS (SELECT * FROM Member WHERE Member_ID=@Member_ID)
BEGIN
PRINT 'Member ID already exists.'
RETURN
END
IF EXISTS (SELECT * FROM Member WHERE Email=@Email)
BEGIN
PRINT 'Email already exists.'
RETURN
END
IF @Name='' OR @Email=''
BEGIN
PRINT 'Name and Email are required.'
RETURN
END
INSERT INTO Member VALUES (@Member_ID,@Name,@Email,@Phone,@Address)
PRINT 'Member added successfully.'
END

/* 2. UPDATE MEMBER */
CREATE   PROCEDURE UpdateMember
@Member_ID INT,
@Name VARCHAR(100),
@Email VARCHAR(100),
@Phone VARCHAR(20),
@Address VARCHAR(200)
AS
BEGIN
IF NOT EXISTS (SELECT * FROM Member WHERE Member_ID=@Member_ID)
BEGIN
PRINT 'Member does not exist.'
RETURN
END
IF EXISTS (SELECT * FROM Member WHERE Email=@Email AND Member_ID<>@Member_ID)
BEGIN
PRINT 'Email already belongs to another member.'
RETURN
END
UPDATE Member
SET Name=@Name,Email=@Email,Phone=@Phone,Address=@Address
WHERE Member_ID=@Member_ID
PRINT 'Member updated successfully.'
END

/* 3. DELETE MEMBER */
CREATE   PROCEDURE DeleteMember
@Member_ID INT
AS
BEGIN
IF NOT EXISTS (SELECT * FROM Member WHERE Member_ID=@Member_ID)
BEGIN
PRINT 'Member does not exist.'
RETURN
END
IF EXISTS (SELECT * FROM Issue WHERE Member_ID=@Member_ID)
BEGIN
PRINT 'Member cannot be deleted because issue record exists.'
RETURN
END
DELETE FROM Member WHERE Member_ID=@Member_ID
PRINT 'Member deleted successfully.'
END

/* 4. ADD BOOK */
CREATE  PROCEDURE AddBook
@Book_ID INT,
@ISBN VARCHAR(20),
@Admin_ID INT,
@Title VARCHAR(150),
@Author VARCHAR(100),
@Category VARCHAR(100),
@Quantity INT
AS
BEGIN
IF EXISTS (SELECT * FROM Book WHERE Book_ID=@Book_ID)
BEGIN
PRINT 'Book ID already exists.'
RETURN
END
IF EXISTS (SELECT * FROM Book WHERE ISBN=@ISBN)
BEGIN
PRINT 'ISBN already exists.'
RETURN
END
IF NOT EXISTS (SELECT * FROM Admin WHERE Admin_ID=@Admin_ID)
BEGIN
PRINT 'Admin does not exist.'
RETURN
END
IF @Quantity<0
BEGIN
PRINT 'Quantity cannot be negative.'
RETURN
END
IF @Title='' OR @Author='' OR @Category=''
BEGIN
PRINT 'Title, Author and Category are required.'
RETURN
END
INSERT INTO Book VALUES (@Book_ID,@ISBN,@Admin_ID,@Title,@Author,@Category,@Quantity)
PRINT 'Book added successfully.'
END

/* 5. UPDATE BOOK QUANTITY */
CREATE PROCEDURE UpdateBookQuantity
@Book_ID INT,
@Quantity INT
AS
BEGIN
IF NOT EXISTS (SELECT * FROM Book WHERE Book_ID=@Book_ID)
BEGIN
PRINT 'Book does not exist.'
RETURN
END
IF @Quantity<0
BEGIN
PRINT 'Quantity cannot be negative.'
RETURN
END
UPDATE Book SET Quantity=@Quantity WHERE Book_ID=@Book_ID
PRINT 'Book quantity updated successfully.'
END

/* 6. ISSUE BOOK */
CREATE  PROCEDURE IssueBook
@Issue_ID INT,
@Book_ID INT,
@Member_ID INT,
@Issue_Date DATE,
@Due_Date DATE
AS
BEGIN
IF EXISTS (SELECT * FROM Issue WHERE Issue_ID=@Issue_ID)
BEGIN
PRINT 'Issue ID already exists.'
RETURN
END
IF NOT EXISTS (SELECT * FROM Book WHERE Book_ID=@Book_ID)
BEGIN
PRINT 'Book does not exist.'
RETURN
END
IF NOT EXISTS (SELECT * FROM Member WHERE Member_ID=@Member_ID)
BEGIN
PRINT 'Member does not exist.'
RETURN
END
IF @Due_Date<@Issue_Date
BEGIN
PRINT 'Due date cannot be before issue date.'
RETURN
END
IF NOT EXISTS (SELECT * FROM Book WHERE Book_ID=@Book_ID AND Quantity>0)
BEGIN
PRINT 'Book is not available.'
RETURN
END
INSERT INTO Issue VALUES (@Issue_ID,@Book_ID,@Member_ID,@Issue_Date,@Due_Date)
UPDATE Book SET Quantity=Quantity-1 WHERE Book_ID=@Book_ID
PRINT 'Book issued successfully.'
END

/* 7. RETURN BOOK */
CREATE   PROCEDURE ReturnBook
@Return_ID INT,
@Issue_ID INT,
@Return_Date DATE
AS
BEGIN
DECLARE @Book_ID INT
IF EXISTS (SELECT * FROM Return_Book WHERE Return_ID=@Return_ID)
BEGIN
PRINT 'Return ID already exists.'
RETURN
END
IF NOT EXISTS (SELECT * FROM Issue WHERE Issue_ID=@Issue_ID)
BEGIN
PRINT 'Issue record does not exist.'
RETURN
END
IF EXISTS (SELECT * FROM Return_Book WHERE Issue_ID=@Issue_ID)
BEGIN
PRINT 'This book has already been returned.'
RETURN
END
IF @Return_Date<(SELECT Issue_Date FROM Issue WHERE Issue_ID=@Issue_ID)
BEGIN
PRINT 'Return date cannot be before issue date.'
RETURN
END
SELECT @Book_ID=Book_ID FROM Issue WHERE Issue_ID=@Issue_ID
INSERT INTO Return_Book VALUES (@Return_ID,@Issue_ID,@Return_Date)

UPDATE Book SET Quantity=Quantity+1 WHERE Book_ID=@Book_ID
PRINT 'Book returned successfully.'
END

/* 8. GET MEMBER ISSUE HISTORY */
ALTER PROCEDURE MemberIssueHistory
@Member_ID INT
AS
BEGIN
IF NOT EXISTS (SELECT * FROM Issue WHERE Member_ID=@Member_ID)
BEGIN
PRINT 'INVALID MEMBER'
RETURN
END
SELECT * FROM Issue WHERE Member_ID=@Member_ID
END

/* 9. GET OVERDUE BOOKS */
ALTER  PROCEDURE OverdueBooks
AS
BEGIN
IF  NOT EXISTS (SELECT * FROM Issue WHERE Due_Date<GETDATE())
BEGIN
PRINT 'NO RECORDS'
RETURN
END
SELECT * FROM Issue
WHERE Due_Date<GETDATE()
END

/* 10. SHOW AVAILABLE BOOKS */
ALTER  PROCEDURE AvailableBooks
AS
BEGIN
IF  EXISTS (SELECT * FROM BOOK WHERE QUANTITY=0)
BEGIN
PRINT 'NOT AVALAIBLE'
RETURN
END
SELECT * FROM Book WHERE Quantity>0
END

-- TESTING 

-- 1. Add member 
EXEC AddMember 11,'KASHIF','KASHIF@gmail.com','03000000000','Rawalpindi'

-- 2. Update member 
EXEC UpdateMember 11,'KASHIF','KASHIF@gmail.com','03111111111','Islamabad'
SELECT * FROM Member
-- 3. Add book 
EXEC AddBook 11,'9780000000011',1,'Database Testing','Test Author','Database',3

-- 4. Update book quantity 
EXEC UpdateBookQuantity 11,5

-- 5. Issue book 
EXEC IssueBook 11,11,11,'2026-10-01','2026-10-15'

-- 6. Return book 
EXEC ReturnBook 4,5,'2026-10-10'
SELECT * FROM Issue
SELECT * FROM Return_Book

-- 8. Member history 
EXEC MemberIssueHistory 1

-- 9. Overdue books 
EXEC OverdueBooks

-- 10. Available books 
EXEC AvailableBooks

-- 11. Invalid quantity test 
EXEC UpdateBookQuantity 11,-5

-- 12. Invalid member   
EXEC MemberIssueHistory 99

-- 13. Invalid duplicate email  
EXEC AddMember 12,'ali','ali@gmail.com','03000000000','Lahore'
select * from Member