namespace Koral.Common.Utilities
{
    /// <summary>
    /// Common utilities for the console
    /// </summary>
    public static class ConsoleUtils
    {
        /// <summary>
        /// Wrapper for WriteLine() with an optional new line at the end
        /// </summary>
        /// <param name="input"></param>
        /// <param name="newEndLine"></param>
        public static void Write(string input, bool newEndLine = true)
        {
            Console.WriteLine(input);
            if (newEndLine) Console.WriteLine();
        }

        /// <summary>
        /// Overwrites the last Console.Write()
        /// </summary>
        /// <param name="input"></param>
        /// <param name="newEndLine"></param>
        public static void Overwrite(string input, int newEndLine = 0)
        {
            int currentLineCursor = Console.CursorTop;
            Console.SetCursorPosition(0, Console.CursorTop);
            for (int i = 0; i < Console.WindowWidth; i++)
                Console.Write(" ");
            Console.SetCursorPosition(0, currentLineCursor);

            Console.Write(input);

            for (int i = 0; i < newEndLine; i++)
            {
                Console.WriteLine();
            }
        }

        /// <summary>
        /// Overwrites the last Console.Write()
        /// </summary>
        /// <param name="input"></param>
        public static void OverwriteBlock(List<string> input)
        {
            input = input.OrderBy(x => x).ToList();

            // Get the current position of the cursor
            int currentLineCursorTop = Console.CursorTop;

            for (int i = input.Count - 1; i >= 0; i--)
            {
                // Go to the beginning of the line of current line minus i
                Console.SetCursorPosition(0, Console.CursorTop - 1 - i);

                // Write to the line we are now on
                Console.Write(input[i]);

                // Return back to our original position
                Console.SetCursorPosition(0, currentLineCursorTop);
            }
        }

        /// <summary>
        /// Clears the current console line for overwriting
        /// </summary>
        public static void ClearLine()
        {
            int currentLineCursor = Console.CursorTop;
            Console.SetCursorPosition(0, Console.CursorTop);
            for (int i = 0; i < Console.WindowWidth; i++)
                Console.Write(" ");
            Console.SetCursorPosition(0, currentLineCursor);
        }
    }
}
