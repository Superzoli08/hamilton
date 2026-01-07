using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Hamilton
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StreamReader sr = new StreamReader("drivers.csv", Encoding.UTF8);
            List<string> lines = new List<string>();
            sr.ReadLine();
            while (!sr.EndOfStream)
            {
                lines.Add(sr.ReadLine());
            }
            sr.Close();
            Console.WriteLine($"3. feladat: {lines.Count()}");
            Console.Write("4. feladat");
            foreach(string line in lines )
            {
                string[] tmp = line.Split(';');
                if (tmp[3] == "GLO")
                {
                    Console.WriteLine(tmp[0]);
                    break;
                }
            }
            Console.WriteLine("5. feladat: ");
            foreach (string line in lines)
            {
                string[] tmp = line.Split(';');
                string[] szulDatum = tmp[1].Split('-');

                if (szulDatum[1] == "01" && szulDatum[2] == "01")
                {
                    Console.WriteLine($"\t{tmp[0]} ({szulDatum[0]}. {szulDatum[1]}. {szulDatum[2]}.)");
                }
            }

            Console.WriteLine("6. feladat: Kérek egy rövidítést: ");
            string code = string.Empty;
            do
            {
                code = Console.ReadLine().ToUpper();
            } while (code == string.Empty);
            string keresetPilota = pilotatKeres(code, lines);

            if (keresetPilota == string.Empty)
            {
                Console.WriteLine("Nem található a keresett pilóta.");
            }
            else
            {
                string[] tmp = keresetPilota.Split(';');
                Console.WriteLine($"\tnév:\t\t\t{tmp[0]}");
                Console.WriteLine($"\tnemzetiség::\t\t{tmp[1]}");
                Console.WriteLine($"\tszületési dátum:\t{tmp[2]}");
            }

        }

        static string pilotatKeres(string code, List<string>pilotak)
        {
            foreach (string line in pilotak)
            {
                string[] tmp = line.Split(';');
                if (tmp[3] == code)
                {
                    return line;
                }
            }

            return string.Empty;
        }
    }
}
