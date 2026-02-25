namespace Events
{
    class FileProcessor
    {
        // Define the event
        public event EventHandler<FileProcessedEventArgs> FileProcessed;

        public void ProcessFile(string fileName)
        {
            Console.WriteLine($"Processing {fileName}...");

            // Simulate work
            Thread.Sleep(1000);

            // Raise the event
            OnFileProcessed(fileName);
        }

        protected virtual void OnFileProcessed(string fileName)
        {
            FileProcessed?.Invoke(
                this,
                new FileProcessedEventArgs { FileName = fileName }
            );
        }
    }
}
