using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Book
{
	internal class Book
	{
		public string Title { get; set; } = string.Empty;
		public string Author { get; set; } = string.Empty;
		public int release_year { get; set; } = 0;

		public Book(string title, string author, int release_year)
		{
			this.Title = title;
			this.Author = author;
			this.release_year = release_year;
		}
		public Book() : this(string.Empty, string.Empty, 0) { }

		public static bool operator ==(Book left, Book right)
		{

            if (left.Title == right.Title && left.Author == right.Author && left.release_year == right.release_year) {
				return true;
			}
			return false;
		}

        public static bool operator !=(Book left, Book right)
        {

            if (left.Title == right.Title && left.Author == right.Author && left.release_year == right.release_year)
            {
                return false;
            }
            return true;
        }

        public override string ToString()
        {
			string result = string.Empty;
			result += $"Title: {Title}\n";
			result += $"Author: {Author}\n";
			result += $"Release year: {release_year}\n";
			return result;
        }
    }
}
