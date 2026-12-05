using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Runtime.InteropServices;
using Inventor;
using File = System.IO.File;
using Path = System.IO.Path;



namespace ParamBatch
{
    internal static class Program
    {
        [STAThread]
        private static int Main(string[] args)
        {
            if (args.Length < 3)
            {
                Console.WriteLine("Usage: ParaBatch <template.ipt> <data.csv> <outputFolder>");
                return 1;
            }
            string templatePath = args[0];
            string csvPath = args[1];
            string outDir = args[2];

            if (!File.Exists(templatePath)) 
            { 
                Console.WriteLine("Template not found: " + templatePath); 
                return 1; 
            }
            if (!File.Exists(csvPath)) 
            { 
                Console.WriteLine("CSV not found: " + csvPath); 
                return 1; 
            }
            Directory.CreateDirectory(outDir);

            List<string[]> rows = ReadCsv(csvPath);
            if (rows.Count < 2)
            {
                Console.WriteLine("CSV has no data rows.");
                return 1;
            }
            string[] headers = rows[0];

            Application inv = null;
            bool startByUs = false;
            var log = new List<string> { "PartNumber,Results,Message" };
            try
            {
                inv = GetInventor(out startByUs);
                inv.SilentOperation = true;
                for (int r = 1; r < rows.Count; r++)
                {
                    string[] row = rows[r];
                    string partNumber = row.Length > 0 ? row[0].Trim() : "";
                    if (partNumber == "") continue;

                    Document doc = null;
                    try
                    {
                        doc = inv.Documents.Open(templatePath, false);
                        Parameters pars = GetParameters(doc);

                        for (int c = 1; c < headers.Length && c < row.Length; c++)
                        {
                            string name = headers[c].Trim();
                            string value = row[c].Trim();
                            if (name == "" || value == "")continue;
                            Parameter p;
                            try { p = pars[name]; }
                            catch { throw new Exception("Parameter not found: " + name); }

                            p.Expression = value;
                        }
                        doc.Update();

                        string outPath = Path.Combine(outDir, partNumber + Path.GetExtension(templatePath));
                        doc.SaveAs(outPath, true);

                        log.Add(partNumber + ",OK," + outPath);
                        Console.WriteLine("OK  " + partNumber);
                    }
                    catch (Exception ex)
                    {
                        log.Add(partNumber + ",Fail," + ex.Message.Replace(",",";"));
                        Console.WriteLine("Fail  " + partNumber + " " + ex.Message);
                    }
                    finally
                    {
                        if (doc != null)
                        {
                            doc.Close(true);
                            Marshal.ReleaseComObject(doc);
                        }
                    }
                }
            }
            finally
            {
                if (inv != null)
                {
                    inv.SilentOperation = false;
                    if (startByUs) inv.Quit();
                    Marshal.ReleaseComObject(inv);
                }
            }
            string logPath = Path.Combine(outDir, "ParamBatch_log_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv");
            File.WriteAllLines(logPath, log);
            Console.WriteLine("Log: " + logPath);
            return 0 ;
        }

        private static Application GetInventor (out bool startByUs)
        {
            try
            {
                startByUs = false;
                return (Application)Marshal.GetActiveObject("Inventor.Application");
            }
            catch (COMException)
            {
                startByUs = true;
                Type t = Type.GetTypeFromProgID("Inventor.Application");
                var app = (Application)Activator.CreateInstance(t);
                app.Visible = false;
                return app;
            }
        }
        private static Parameters GetParameters(Document doc)
        {
            var part = doc as PartDocument;
            if (part != null) return part.ComponentDefinition.Parameters;
            var asm = doc as AssemblyDocument;
            if (asm != null) return asm.ComponentDefinition.Parameters;
            throw new Exception("Template must be a part (.ipt) or assembly (.iam)");
        }

        private static List<string[]> ReadCsv(string path)
        {
            var rows = new List<string[]>();
            foreach (string line in File.ReadAllLines(path))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                rows.Add(line.Split(','));
            }
            return rows;
        }
    }      
}