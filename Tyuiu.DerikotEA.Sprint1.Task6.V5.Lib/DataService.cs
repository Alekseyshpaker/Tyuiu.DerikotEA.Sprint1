using tyuiu.cources.programming.interfaces.Sprint1;

namespace Tyuiu.DerikotEA.Sprint1.Task6.V5.Lib
{
    public class DataService : ISprint1Task6V5
    {
        public string CheckSymmetricalWords(string value)
        {
            char[] separators = new char[] { ' ', ',', '.', '!', '?', ':', ';', '-', '\t', '\n', '\r' };
            string[] words = value.Split(separators, StringSplitOptions.RemoveEmptyEntries);
            List<string> result = new List<string>();

            foreach (string word in words)
            {
                string lower = word.ToLower();
                char[] arr = lower.ToCharArray();
                Array.Reverse(arr);
                string reversed = new string(arr);

                if (lower == reversed)
                {
                    result.Add(word);
                }
            }

            return string.Join(" ", result);
        }
    }
}
