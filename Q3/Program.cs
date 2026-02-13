using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Q3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string fileExt = ".doc";

            //string fileType;

            //switch (fileExt)
            //{
            //    case ".pdf":
            //        fileType="PDF Documment";
            //        break;
            //    case ".docx":
            //    case ".doc":
            //        fileType="Word Documment";
            //        break;
            //    case ".xlsx":
            //    case ".xls":
            //        fileType="Excel Spreadsheet";
            //        break;
            //    case ".jpg":
            //    case ".png":
            //    case ".gif":
            //        fileType="Image File";
            //        break;
            //    default:
            //        fileType = "Unknown";
            //        break;
            //}
            string fileType = fileExt switch
            {
                ".pdf" => "PDF Documment",
                ".docx" => "Word Documment",
                ".doc" => "Word Documment",
                ".xlsx" => "Excel Spreadsheet",
                ".xls" => "Excel Spreadsheet",
                ".jpg" => "Image File",
                ".png" => "Image File",
                ".gif" => "Image File",
                _ => "Unknown"
            };


            Console.WriteLine(fileType);

        }
    }
}
