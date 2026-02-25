namespace Events
{
    internal class Program
    {
        static void Main()
        {
            var processor = new FileProcessor();

            // Subscribe to events
            processor.FileProcessed += LogFileProcessed;
            processor.FileProcessed += CountFilesProcessed;

            // Trigger work
            processor.ProcessFile("actors.csv");
            processor.ProcessFile("films.csv");

            Console.WriteLine("\nDone.");
        }

        static void LogFileProcessed(object sender, FileProcessedEventArgs e)
        {
            Console.WriteLine($"LOG: File processed: {e.FileName}");
        }

        static int _fileCount = 0;
        static void CountFilesProcessed(object sender, FileProcessedEventArgs e)
        {
            _fileCount++;
            Console.WriteLine($"COUNT: {_fileCount} file(s) processed so far");
        }
    }
}
