using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lektion3_opg_3._1_mySolution
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Medarbejder> workers = new List<Medarbejder>();

            Mekaniker worker1 = new Mekaniker(
                "Jonas",
                new Addresse ("Skjernvej", "3"),
                new CprNr("2003-01-24", "212312312"),
                "A362",
                new DateTime(2024, 12, 01),
                8.50m
            );

            Synsmand worker2 = new Synsmand(
                "Simon",
                new Addresse("Fuglevej", "17"),
                new CprNr("1996-05-21", "123123123"),
                "B31",
                new DateTime(2007, 07, 04),
                12.50m,
                5
            );

            VaerkFoerer worker3 = new VaerkFoerer(
                "Alfred",
                new Addresse("Spættevej", "12"),
                new CprNr("2001-12-03", "65655775"),
                "C312",
                new DateTime(2012, 07, 18),
                15.50m,
                new DateTime(2018, 08, 04),
                12.50m
            );


            workers.Add(worker1);
            workers.Add(worker2);
            workers.Add(worker3);

            foreach (var worker in workers)
            {
                Console.WriteLine(worker.ToString());
            }

            var workerCollection = new MedarbejderList<CprNr, Medarbejder>();

            workerCollection.AddElement(worker1.CprNr, worker1);
            workerCollection.AddElement(worker2.CprNr, worker2);

            Console.WriteLine(workerCollection.Size());
            Console.WriteLine(workerCollection.GetElement(worker1.CprNr));

            var firmaCollection = new MedarbejderList<int, Firma>();

            Firma f1 = new Firma("BilService A/S", new Addresse("Industrivej", "5"));
            Firma f2 = new Firma("AutoFix ApS", new Addresse("Firmavej", "1"));

            firmaCollection.AddElement(1, f1);
            firmaCollection.AddElement(2, f2);

            Console.WriteLine(firmaCollection.Size());
            Console.WriteLine(firmaCollection.GetElement(1).Name);



            Time t1, t2;
            t1 = new Time("08:30:00");
            t2 = t1;
            t2.Hour = t2.Hour + 2;
            Console.Write(t1.ToString());
            Console.Write(t2.ToString());

        }

    }
}

