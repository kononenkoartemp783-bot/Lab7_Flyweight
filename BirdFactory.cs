using System.Collections.Generic;
using System.Drawing;

namespace Lab7_Flyweight
{
    public class BirdFactory
    {
        private readonly Dictionary<string, BirdType> _birdTypes = new Dictionary<string, BirdType>();

        public int CachedTypesCount => _birdTypes.Count;

        public BirdType GetBirdType(string speciesName)
        {
            if (!_birdTypes.ContainsKey(speciesName))
            {
                switch (speciesName)
                {
                    case "Ластівка":
                        _birdTypes[speciesName] = new BirdType("Ластівка", Color.DarkBlue, 18, 5);
                        break;
                    case "Горобець":
                        _birdTypes[speciesName] = new BirdType("Горобець", Color.SaddleBrown, 14, 3);
                        break;
                    case "Орел":
                        _birdTypes[speciesName] = new BirdType("Орел", Color.Black, 34, 4);
                        break;
                    case "Чайка":
                        _birdTypes[speciesName] = new BirdType("Чайка", Color.WhiteSmoke, 24, 4);
                        break;
                    default:
                        _birdTypes[speciesName] = new BirdType(speciesName, Color.DarkSlateGray, 16, 3);
                        break;
                }
            }

            return _birdTypes[speciesName];
        }
    }
}