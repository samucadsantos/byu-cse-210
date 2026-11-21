// Exceeding requirements:
// 1. The program keeps a small library of scriptures and picks one at random
//    each time it starts, instead of always showing the same one. The library
//    mixes single verses (Proverbs 3:5 style) and verse ranges (Proverbs 3:5-6
//    style), using both Reference constructors.
// 2. HideRandomWords only chooses from words that are still visible, so every
//    press of Enter hides new words and the scripture is fully hidden in a
//    predictable number of rounds.
// 3. Hidden words keep their punctuation: only letters and digits are replaced by
//    underscores (for example "world," is shown as "_____,").

class Program
{
    static void Main(string[] args)
    {
        const int wordsPerRound = 3;

        List<Scripture> library = CreateLibrary();
        Random random = new Random();
        Scripture scripture = library[random.Next(library.Count)];

        while (true)
        {
            Console.Clear();
            Console.WriteLine(scripture.GetDisplayText());
            Console.WriteLine();

            if (scripture.IsCompletelyHidden())
            {
                break;
            }

            Console.WriteLine("Press enter to continue or type 'quit' to finish:");
            string input = Console.ReadLine();

            if (input == null || input.Trim().ToLower() == "quit")
            {
                break;
            }

            scripture.HideRandomWords(wordsPerRound);
        }
    }

    static List<Scripture> CreateLibrary()
    {
        List<Scripture> library = new List<Scripture>();

        library.Add(new Scripture(
            new Reference("Proverbs", 3, 5, 6),
            "Trust in the Lord with all thine heart; and lean not unto thine own understanding. " +
            "In all thy ways acknowledge him, and he shall direct thy paths."));

        library.Add(new Scripture(
            new Reference("John", 3, 16),
            "For God so loved the world, that he gave his only begotten Son, " +
            "that whosoever believeth in him should not perish, but have everlasting life."));

        library.Add(new Scripture(
            new Reference("Philippians", 4, 13),
            "I can do all things through Christ which strengtheneth me."));

        library.Add(new Scripture(
            new Reference("2 Nephi", 2, 25),
            "Adam fell that men might be; and men are, that they might have joy."));

        library.Add(new Scripture(
            new Reference("Moroni", 10, 4, 5),
            "And when ye shall receive these things, I would exhort you that ye would ask God, " +
            "the Eternal Father, in the name of Christ, if these things are not true; " +
            "and if ye shall ask with a sincere heart, with real intent, having faith in Christ, " +
            "he will manifest the truth of it unto you, by the power of the Holy Ghost. " +
            "And by the power of the Holy Ghost ye may know the truth of all things."));

        return library;
    }
}
