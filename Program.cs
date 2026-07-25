using System.Text;
using static System.Reflection.Metadata.BlobBuilder;

namespace Assi1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Q1
            /*string title = "clean code";
              string upperTitle = title.ToUpper();
              Console.WriteLine($"Original title: {title}");
              Console.WriteLine($"Upper title: {upperTitle}");*/
            #endregion


            #region Q2
            /*string one = "clean code";
              string two = "clean code";
              bool same = ReferenceEquals(one, two);
              Console.WriteLine(same);*/   //true
            #endregion


            #region Q3,Q4
            /*StringBuilder sb = new StringBuilder();
              sb.Append("Book list");
              sb.Append("- Uptated");

              sb.Replace("Book list","library");
              Console.WriteLine(sb);*/   //library- Uptated

            #endregion


            #region Q5,Q6,Q7
            /*string Title = "clean code";
              int pages =464;
              string sentence = "Book: " + Title + ", Pages: " + pages;
              Console.WriteLine(sentence);*/

            /*  string Title = "clean code";
              int pages = 464;
              string sentence =$"Book: {Title} , Pages : {pages}";
              Console.WriteLine(sentence);*/

            /*string Title = "clean code";
              int pages = 464;
              string sentence =string.Format("Book: {0} , Pages: {1}" , Title , pages);
              Console.WriteLine(sentence);*/

            #endregion


            #region Q8,Q9,Q10,Q11
            /*   int i = 464;
               if (i>300)
               {
                   Console.WriteLine("long Book");
               }
               else
               {
                   Console.WriteLine("short Book");
               }*/


            /*  int pages = 464;
              bool isAvailable = true;
              if (pages > 300 && isAvailable)
              {
                  Console.WriteLine("You can borrow this book");
              }*/

            /*  string titleSwitch = "Refactoring";
              switch (titleSwitch)
              {
                  case "Clean Code":
                      Console.WriteLine("Great choice!");
                      break;
                  case "Refactoring":
                      Console.WriteLine("Nice pick!");
                      break;
                  default:
                      Console.WriteLine("Never heard of it");
                      break;
              }*/

            /*int pages = 464;

            string sizeLabel = pages > 300 ? "Long Book" : "short book";

              Console.WriteLine(sizeLabel);*/




            #endregion


            #region Q12,Q13,Q14,Q15,Q16
            /*string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };
                for (int i = 0; i < books.Length; i++)
                {
                    Console.WriteLine($"{i + 1}. {books[i]}");
                }*/


            /*string[] books = ["Clean Code", "The Pragmatic Programmer", "Refactoring"];
                int index = 0;

                while (index < books.Length)
                {
                    Console.WriteLine(books[index]);
                    index++;
                }*/


            /*string[] books = ["Clean Code", "The Pragmatic Programmer", "Refactoring"];
               int count = 0;
               do
               {
                   Console.WriteLine("Checking book...");
                   count++;
               } while (count < books.Length);*/

            /* string[] books = ["Clean Code", "The Pragmatic Programmer", "Refactoring"];
               foreach (string book in books)
               {
                   Console.WriteLine(book);
               }*/

            /* string[] books = ["Clean Code", "The Pragmatic Programmer", "Refactoring"];
              foreach (string book in books)
              {
                  if (book == "Refactoring")
                  {
                      break;
                  }
                  Console.WriteLine(book);
              }*/

            /*string[] books = ["Clean Code", "The Pragmatic Programmer", "Refactoring"];
              foreach (string book in books)
              {
                  if (book == "The Pragmatic Programmer")
                  {
                      continue;
                  }
                  Console.WriteLine(book);
              }*/

            string[] books = ["Clean Code", "The Pragmatic Programmer", "Refactoring"];
               PrintFirstBook(books); 


               string[] emptyArray = new string[0];
               PrintFirstBook(emptyArray); 

               Console.ReadLine(); 
           }


           static void PrintFirstBook(string[] bookArray)
           {
               if (bookArray == null || bookArray.Length == 0)
               {
                   return; 
               }

               Console.WriteLine(bookArray[0]);
           }


            #endregion
        }
        }
    

