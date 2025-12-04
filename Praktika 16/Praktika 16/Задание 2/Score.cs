using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praktika_16
{
    class Score
    {
        private Dictionary<string, int> scores;

        public Score()
        {
            scores = new Dictionary<string, int>
            {
                ["Математика"] = 0,
                ["Русский"] = 0,
                ["Физика"] = 0
            };
        }
        public int this[string subject]
        {
            get
            {
                if (scores.ContainsKey(subject))
                    return scores[subject];
                return 0;
            }
            set
            {
                if (scores.ContainsKey(subject))
                    scores[subject] = value;
            }
        }

        public override string ToString()
        {
            return $"Математика: {scores["Математика"]}, Русский: {scores["Русский"]}, Физика: {scores["Физика"]}";
        }
    }
}
