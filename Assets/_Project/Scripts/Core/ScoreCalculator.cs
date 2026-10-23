namespace Core
{
    public class ScoreCalculator
    {
        private readonly int _largeAsteroidPoints;
        private readonly int _mediumAsteroidPoints;
        private readonly int _smallAsteroidPoints;

        public ScoreCalculator(
            int largeAsteroidPoints,
            int mediumAsteroidPoints,
            int smallAsteroidPoints)
        {
            _largeAsteroidPoints = largeAsteroidPoints;
            _mediumAsteroidPoints = mediumAsteroidPoints;
            _smallAsteroidPoints = smallAsteroidPoints;
        }

        public int GetAsteroidPoints(AsteroidSize size)
        {
            return size switch
            {
                AsteroidSize.Large => _largeAsteroidPoints,
                AsteroidSize.Medium => _mediumAsteroidPoints,
                AsteroidSize.Small => _smallAsteroidPoints,
                _ => 0
            };
        }
    }
}
