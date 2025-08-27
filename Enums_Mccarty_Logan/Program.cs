using System.IO;
namespace Enums_Mccarty_Logan
{

    enum Months
    {
        Jan = 1,
        Feb,
        Mar,
        Apr,
        May,
        Jun,
        Jul,
        Aug,
        Sep,
        Oct,
        Nov,
        Dec
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            //is the insterted bithday deytails so ithey will be displayed in the string mybirthdate in the console.
            int myBirthMonyh = (int)Months.Jan;
            int myBirthDay = 4;
            int myBirthYear = 2006;

            String myBirthDate = $"my birthday is on {myBirthMonyh}/{myBirthDay}/{myBirthYear}";

            //wiil daisplay the disierd text when it detects both of the myfile.txt
            File.WriteAllText("myFile.txt", "This is my text file!\n");
            Console.WriteLine(File.ReadAllText("myFile.txt"));

            File.AppendAllText("myFile.txt", "woohoo more text added to file!\n");
            Console.WriteLine(File.ReadAllText("myFile.txt"));

            if (!File.Exists("newFile.txt"))
            {
                File.Copy("myFile.txt", "newFile.txt");
            }
            else
            {
                File.Replace("newFile.txt", "myFile.txt", "backupFile.txt");
            }

            //ataches the Birthdate to the new File
            File.AppendAllText("newFile.txt", myBirthDate);
            Console.WriteLine(File.ReadAllText("newFile.txt"));
        }
    }
}
