
namespace BrokenWordsPlugin
{
    public static class WordExtension
    {
        public static string SafeConcatenateWordWithSpaces(this string target, string word)
        {
            return target + ((target.Length > 0 && word.Length > 0) ? " " : string.Empty) + word;
        }
    }

    public class BrokenWordBuilder
    {
        public int LineLength { get; protected set; }

        public string Input { get; protected set; }

        public List<string> Exceptions = new List<string>();

        public BrokenWordBuilder WithLength(int lineLength)
        {
            if(lineLength <= 0)
                Exceptions.Add("invalid length for lines, should be greater than 0");

            LineLength = lineLength;
            return this;
        }

        public BrokenWordBuilder WithInput(string input) {
            if (string.IsNullOrEmpty(input))
                Exceptions.Add("input should be a valid string");

            Input = input;
            return this;
        }

        public string Process()
        {
            if (Exceptions.Any())
                throw new ArgumentException(string.Join(';', Exceptions));

            var result = new List<string>();
            var lineCandidate = string.Empty;

            var words = Input.Split(' ');

            foreach (var word in words)
            {
                if (lineCandidate.SafeConcatenateWordWithSpaces(word).Length > LineLength)
                {
                    result.Add(lineCandidate);
                    lineCandidate = string.Empty;
                }

                lineCandidate = lineCandidate.SafeConcatenateWordWithSpaces(word);
            }

            result.Add(lineCandidate);

            return string.Join("\r\n", result);
        }
    }
}
