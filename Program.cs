namespace EnhancedAvlBookCatalog;

internal sealed class Book
{
    public Book(string title, string author, int year)
    {
        Title = title;
        Author = author;
        Year = year;
    }

    public string Title { get; }
    public string Author { get; }
    public int Year { get; }
}

internal sealed class AvlNode
{
    public AvlNode(Book book)
    {
        Book = book;
        Height = 1;
    }

    public Book Book { get; }
    public AvlNode? Left { get; set; }
    public AvlNode? Right { get; set; }
    public int Height { get; set; }
}

internal sealed class AvlTree
{
    public AvlNode? Root { get; private set; }

    public void Insert(Book book)
    {
        Root = InsertNode(Root, book);
    }

    public bool ContainsYear(int year)
    {
        AvlNode? current = Root;

        while (current is not null)
        {
            if (year == current.Book.Year)
            {
                return true;
            }

            current = year < current.Book.Year ? current.Left : current.Right;
        }

        return false;
    }

    public Book? GetMostRecentBook()
    {
        AvlNode? current = Root;

        if (current is null)
        {
            return null;
        }

        while (current.Right is not null)
        {
            current = current.Right;
        }

        return current.Book;
    }

    public int Count()
    {
        return Count(Root);
    }

    public void PrintTitlesInOrder()
    {
        PrintTitlesInOrder(Root);
    }

    private static AvlNode InsertNode(AvlNode? node, Book book)
    {
        if (node is null)
        {
            return new AvlNode(book);
        }

        if (book.Year < node.Book.Year)
        {
            node.Left = InsertNode(node.Left, book);
        }
        else if (book.Year > node.Book.Year)
        {
            node.Right = InsertNode(node.Right, book);
        }
        else
        {
            return node;
        }

        node.Height = 1 + Math.Max(GetHeight(node.Left), GetHeight(node.Right));
        int balance = GetBalance(node);

        if (balance > 1 && book.Year < node.Left!.Book.Year)
        {
            return RotateRight(node);
        }

        if (balance < -1 && book.Year > node.Right!.Book.Year)
        {
            return RotateLeft(node);
        }

        if (balance > 1 && book.Year > node.Left!.Book.Year)
        {
            node.Left = RotateLeft(node.Left);
            return RotateRight(node);
        }

        if (balance < -1 && book.Year < node.Right!.Book.Year)
        {
            node.Right = RotateRight(node.Right);
            return RotateLeft(node);
        }

        return node;
    }

    private static int GetHeight(AvlNode? node)
    {
        return node?.Height ?? 0;
    }

    private static int GetBalance(AvlNode? node)
    {
        return node is null ? 0 : GetHeight(node.Left) - GetHeight(node.Right);
    }

    private static AvlNode RotateRight(AvlNode node)
    {
        AvlNode newRoot = node.Left!;
        AvlNode? transferNode = newRoot.Right;

        newRoot.Right = node;
        node.Left = transferNode;

        node.Height = 1 + Math.Max(GetHeight(node.Left), GetHeight(node.Right));
        newRoot.Height = 1 + Math.Max(GetHeight(newRoot.Left), GetHeight(newRoot.Right));

        return newRoot;
    }

    private static AvlNode RotateLeft(AvlNode node)
    {
        AvlNode newRoot = node.Right!;
        AvlNode? transferNode = newRoot.Left;

        newRoot.Left = node;
        node.Right = transferNode;

        node.Height = 1 + Math.Max(GetHeight(node.Left), GetHeight(node.Right));
        newRoot.Height = 1 + Math.Max(GetHeight(newRoot.Left), GetHeight(newRoot.Right));

        return newRoot;
    }

    private static int Count(AvlNode? node)
    {
        return node is null ? 0 : 1 + Count(node.Left) + Count(node.Right);
    }

    private static void PrintTitlesInOrder(AvlNode? node)
    {
        if (node is null)
        {
            return;
        }

        PrintTitlesInOrder(node.Left);
        Console.WriteLine(node.Book.Title);
        PrintTitlesInOrder(node.Right);
    }
}

internal static class Program
{
    private static void Main()
    {
        AvlTree tree = new();

        Book[] books =
        [
            new("The Silent Patient", "Alex Michaelides", 2019),
            new("The Great Gatsby", "F. Scott Fitzgerald", 1925),
            new("To Kill a Mockingbird", "Harper Lee", 1960),
            new("Purple Hibiscus", "Chimamanda Ngozi Adichie", 2003)
        ];

        foreach (Book book in books)
        {
            tree.Insert(book);
        }

        Console.WriteLine("Book titles sorted by year:");
        tree.PrintTitlesInOrder();

        Console.WriteLine($"\nContains book from 1960: {tree.ContainsYear(1960)}");
        Console.WriteLine($"Total books: {tree.Count()}");

        Book? mostRecent = tree.GetMostRecentBook();
        Console.WriteLine($"Most recent book: {mostRecent?.Title ?? "No books available"}");
    }
}
