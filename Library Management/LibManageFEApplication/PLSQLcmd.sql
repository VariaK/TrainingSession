CREATE OR REPLACE FUNCTION add_book_with_copies(
    p_title VARCHAR,
    p_author VARCHAR,
    p_category_id INT,
    p_copy_count INT
)
RETURNS VOID
AS
$$
DECLARE
    new_book_id INT;
BEGIN

    -- INSERT BOOK

    INSERT INTO "Books"
    (
        "Title",
        "Author",
        "CategoryId"
    )
    VALUES
    (
        p_title,
        p_author,
        p_category_id
    )
    RETURNING "BookId"
    INTO new_book_id;

    -- INSERT COPIES

    FOR i IN 1..p_copy_count LOOP

        INSERT INTO "BookCopies"
        (
            "BookId",
            "Status",
            "AddedDate"
        )
        VALUES
        (
            new_book_id,
            0,
            CURRENT_TIMESTAMP
        );

    END LOOP;

END;
$$
LANGUAGE plpgsql;

-- =====================================================
-- FUNCTION 1: Calculate total unpaid fine for a member
-- =====================================================
CREATE OR REPLACE FUNCTION calculate_member_fine(p_member_id INT)
RETURNS DECIMAL
AS
$$
DECLARE
    total_fine DECIMAL;
BEGIN
    SELECT COALESCE(SUM(fp."AmountPaid"), 0)
    INTO total_fine
    FROM "FinePayments" fp
    WHERE fp."MemberId" = p_member_id
    AND fp."PaidStatus" = 0; -- FinePaymentStatus.Pending = 0
    
    RETURN total_fine;
END;
$$
LANGUAGE plpgsql;

-- =====================================================
-- FUNCTION 2: Get available books by category
-- =====================================================
CREATE OR REPLACE FUNCTION get_available_books_by_category(p_category_id INT)
RETURNS TABLE (
    book_id INT,
    title VARCHAR,
    author VARCHAR,
    available_copies BIGINT
)
AS
$$
BEGIN
    RETURN QUERY
    SELECT 
        b."BookId",
        b."Title",
        b."Author",
        COUNT(bc."CopyId") as available_copies
    FROM "Books" b
    LEFT JOIN "BookCopies" bc ON b."BookId" = bc."BookId" 
        AND bc."Status" = 0 -- BookCopyStatus.Available = 0
    WHERE b."CategoryId" = p_category_id
    GROUP BY b."BookId", b."Title", b."Author"
    HAVING COUNT(bc."CopyId") > 0;
END;
$$
LANGUAGE plpgsql;

-- =====================================================
-- FUNCTION 3: Get member borrowing summary
-- =====================================================
CREATE OR REPLACE FUNCTION get_member_borrowing_summary(p_member_id INT)
RETURNS TABLE (
    active_borrowings INT,
    returned_count INT,
    overdue_count INT,
    total_fine DECIMAL
)
AS
$$
DECLARE
    v_active INT;
    v_returned INT;
    v_overdue INT;
    v_fine DECIMAL;
BEGIN
    -- Count active borrowings
    SELECT COUNT(*)
    INTO v_active
    FROM "Borrowings"
    WHERE "MemberId" = p_member_id
    AND "Status" = 0; -- Borrowed
    
    -- Count returned borrowings
    SELECT COUNT(*)
    INTO v_returned
    FROM "Borrowings"
    WHERE "MemberId" = p_member_id
    AND "Status" = 1; -- Returned
    
    -- Count overdue borrowings
    SELECT COUNT(*)
    INTO v_overdue
    FROM "Borrowings"
    WHERE "MemberId" = p_member_id
    AND "Status" = 0 -- Borrowed
    AND "DueDate" < CURRENT_TIMESTAMP;
    
    -- Calculate total fine
    SELECT COALESCE(SUM("FineAmount"), 0)
    INTO v_fine
    FROM "Borrowings"
    WHERE "MemberId" = p_member_id
    AND "FineAmount" > 0;
    
    RETURN QUERY SELECT v_active, v_returned, v_overdue, v_fine;
END;
$$
LANGUAGE plpgsql;