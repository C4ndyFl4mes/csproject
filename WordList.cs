namespace csproject;

public class WordList
{
    private List<string> _wordList = [];

    public WordList()
    {
        WordListService wordListService = new(@"./words.json");
        _wordList = (List<string>)wordListService.GetWords();
    }

    public void Write()
    {
        for(int i = 0; i < _wordList.Count(); i++)
        {
            if (i != 0 && i % 8 == 0)
            {
                Console.Write("\n");
            }
            Console.Write("{0, -18}",$"{_wordList[i]}");
        }
    }
}