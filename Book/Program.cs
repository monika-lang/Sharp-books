namespace Book
{
	internal class Program
	{
		static void SystemPause()
		{
			Console.WriteLine("Press any key to continue . . .");
			Console.ReadKey();
		}
		static void Main(string[] args)
		{
			BookManager books = new();

			bool running = true;

			while (running)
			{
				Console.Clear();
				Console.WriteLine(@"1. Create Book and add it to the Book Manager
2. Delete last book
3. Remove specific book
4. Describe the book and see if it is in the Book Manager
5. Print out all Books
6. Print specific Book
7. Exit");
				int selection = Convert.ToInt32(Console.ReadLine());
				if (selection == 1)
				{
					Console.Clear();
					books += books.CreateBook();
					Console.WriteLine("Book created and added!");
					SystemPause();
				}
				else if (selection == 2)
				{
					Console.Clear();
					books--;
					Console.WriteLine("Last Book Removed.");
					SystemPause();
				}
				else if (selection == 3)
				{
					Console.Clear();
					Console.WriteLine("You have to give the exact info of the book you want to delete.");
					bool bad = false;
					try
					{
						books -= books.CreateBook();
					}
					catch (BookIsNotExist ex)
					{
						Console.WriteLine(ex.Message);
						bad = true;
					}
					if (!bad)
					{
						Console.WriteLine("Book Removed.");
					}
					SystemPause();
				}
				else if (selection == 4)
				{
					Console.Clear();
					Console.WriteLine("You have to give the exact info of the book you want to find.");
					if (books.FindBook(books.CreateBook()))
					{
						Console.WriteLine("Book found!");
					}
					else
					{
						Console.WriteLine("Book is not there..");
					}
					SystemPause();
				}
				else if (selection == 5)
				{
					Console.Clear();
					Console.WriteLine(books);
					SystemPause();
				}
				else if (selection == 6)
				{
					Console.Clear();
					bool print = false;
					while (!print)
					{
						try
						{
							Console.Clear();
							Console.WriteLine($"Enter a number from (1-{books.Length}): ");
							int index = Convert.ToInt32(Console.ReadLine());
							Console.WriteLine(books[--index]);
							print = true;
						}
						catch (IndexOutOfRangeException ex)
						{
							Console.Clear();
							Console.WriteLine(ex.Message);
							SystemPause();
						}
					}
					SystemPause();


				}
				else if (selection == 7)
				{
					Console.Clear();
					Console.WriteLine("Thanks for using this program.");
					running = false;
					SystemPause();
				}
				else
				{
					Console.Clear();
                    Console.WriteLine("Out of range selection lad.");
					SystemPause();
				}
			}
		}
	}
}
