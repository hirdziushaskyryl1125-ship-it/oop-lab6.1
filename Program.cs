using System;
using System.IO;
using System.Text;
using System.Globalization;

namespace lab6._1
{
    class Program
    {
        static void Main(string[] args)
        {
            string projectPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));

            string numsPath = Path.Combine(projectPath, "nums");
            string reportPath = Path.Combine(projectPath, "report");

            string noFilePath = Path.Combine(reportPath, "no_file.txt");
            string badDataPath = Path.Combine(reportPath, "bad_data.txt");
            string overflowPath = Path.Combine(reportPath, "overflow.txt");

            try
            {
                Directory.CreateDirectory(reportPath);

                File.WriteAllText(noFilePath, "");
                File.WriteAllText(badDataPath, "");
                File.WriteAllText(overflowPath, "");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Cannot create report files: " + ex.Message);
                return;
            }

            StringBuilder noFile = new StringBuilder();
            StringBuilder badData = new StringBuilder();
            StringBuilder overflow = new StringBuilder();

            long sum = 0;
            int count = 0;

            for (int i = 10; i <= 29; i++)
            {
                string fileName = i + ".txt";
                string filePath = Path.Combine(numsPath, fileName);

                int firstNumber;
                int secondNumber;

                try
                {
                    using (StreamReader reader = new StreamReader(filePath))
                    {
                        string firstLine = reader.ReadLine();
                        string secondLine = reader.ReadLine();

                        firstNumber = int.Parse(firstLine, NumberStyles.Integer, CultureInfo.InvariantCulture);
                        secondNumber = int.Parse(secondLine, NumberStyles.Integer, CultureInfo.InvariantCulture);
                    }
                }
                catch (FileNotFoundException)
                {
                    noFile.AppendLine(fileName);
                    continue;
                }
                catch (DirectoryNotFoundException)
                {
                    noFile.AppendLine(fileName);
                    continue;
                }
                catch (FormatException)
                {
                    badData.AppendLine(fileName);
                    continue;
                }
                catch (OverflowException)
                {
                    badData.AppendLine(fileName);
                    continue;
                }
                catch (ArgumentNullException)
                {
                    badData.AppendLine(fileName);
                    continue;
                }

                try
                {
                    int product = checked(firstNumber * secondNumber);

                    sum += product;
                    count++;
                }
                catch (OverflowException)
                {
                    overflow.AppendLine(fileName);
                }
            }

            File.WriteAllText(noFilePath, noFile.ToString());
            File.WriteAllText(badDataPath, badData.ToString());
            File.WriteAllText(overflowPath, overflow.ToString());

            try
            {
                decimal average = (decimal)sum / count;

                Console.WriteLine("Average: " + average);
                Console.WriteLine("Successfully processed files: " + count);
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("No valid products found.");
            }

            Console.WriteLine("Reports saved successfully.");
        }
    }

}
