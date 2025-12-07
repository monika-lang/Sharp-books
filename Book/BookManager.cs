using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Book
{
    class BookIsNotExist : Exception
    {
        public BookIsNotExist(Book book) : base($"The book \"{book.Title}\" does not exist in there.") { }
    }
    internal class BookManager
	{
		private Book[] books;

		public int Length
		{
			get
			{
				return books.Length;
			}
		}
		public BookManager() {
			books = new Book[10] { new(), new(), new(), new(), new(), new(), new(), new(), new(), new() };
		}
		
		public BookManager(int size)
		{
			books = new Book[size];
			for (int i = 0; i < size; i++)
			{
				books[i] = new Book();
			}
		}

		public Book CreateBook()
		{
			bool created = false;
			string title = string.Empty;
			string author = string.Empty;
			int release_year = 0;

			while (!created)
			{
				try
				{
					Console.WriteLine("Enter the Title of the book: ");
					title = Console.ReadLine();
					if (title == string.Empty)
					{
						throw new ArgumentException("Empty string!");
					}
					Console.WriteLine("Enter the Author of the book: ");
					author = Console.ReadLine();
					if (author == string.Empty)
					{
						throw new ArgumentException("Empty string!");
					}
					Console.WriteLine("Enter the release year of the book: ");
					release_year = Convert.ToInt32(Console.ReadLine());
					if (release_year < 0 || release_year > 2025) 
					{
						throw new ArgumentOutOfRangeException("Year out of Range!");
					}
					created = true;
				}
				catch (ArgumentException ex)
				{
					Console.WriteLine(ex.Message);
				}
			}

			return new Book(title, author, release_year);
		}
		public static BookManager operator +(BookManager books, Book book)
		{
			BookManager temp = new(books.books.Length);
			if (books.books[books.books.Length - 1] != new Book())
			{
				temp = new(books.books.Length + 1);
			}
			
			int index = 0;
			for (int i = 0; i < books.books.Length; i++)
			{
				if (books.books[i] == new Book())
				{
					index = i;
					break;
				}

				temp.books[i] = books.books[i];
			}

			if (index == 0 && books.books[books.books.Length - 1] != new Book())
			{
				temp.books[books.books.Length] = book;
			}
			else
			{
				temp.books[index] = book;
			}
				
			return temp;
		}

		public static BookManager operator - (BookManager books, Book book)
		{
			bool exist = false;
			for (int i = 0; i < books.books.Length; ++i)
			{
				if (books[i] == book)
				{
					exist = true; break;
				}
			}
			if (!exist)
			{
				throw new BookIsNotExist(book);
			}
			BookManager temp = new BookManager(books.books.Length - 1);
			int delay = 0;
			for (int i = 0; i < books.books.Length; ++i) {
				if (books.books[i] == book)
				{
					delay++;
				}
				else
				{
					temp.books[i-delay] = books.books[i];
				}
			}
			return temp;
		}

		public Book this[int index]
		{
			get
			{
				if (index < 0 || index >= books.Length)
				{
					throw new IndexOutOfRangeException("Out of Range!");
				}
				return books[index];
			}
			set
			{
				if (index < 0 || index >= books.Length)
				{
					throw new IndexOutOfRangeException("Out of Range!");
				}
				books[index] = value;
			}
		}
		public static BookManager operator --(BookManager books)
		{
			Book[] temp = new Book[books.books.Length-1];
			for (int i = 0;i < temp.Length; i++)
			{
				temp[i] = books[i];
			}
			books.books = new Book[temp.Length];
			for (int i = 0; i < temp.Length; i++)
			{
				books[i] = temp[i];
			}
			return books;
		}

		public bool FindBook(Book book)
		{
			for (int i = 0; i < books.Length; i++)
			{
				if (books[i] == book)
				{
					return true;
				}
			}
			return false;
		}
		public override string ToString()
		{
			string result = string.Empty;

			for (int i = 0; i < books.Length; i++) { 
				if (books[i] != new Book())
				{
					result += $"{i + 1}.\n{books[i].ToString()}";
				}
			}

			return result;
		}
	}
}
