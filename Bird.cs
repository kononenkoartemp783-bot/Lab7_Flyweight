using System.Drawing;

namespace Lab7_Flyweight
{
    // Контекст: містить унікальні координати птаха та посилання на спільний BirdType
    public class Bird
    {
        public float X { get; set; }
        public float Y { get; set; }
        private readonly BirdType _type;
        private float _wingPhase;

        public Bird(float x, float y, BirdType type, float initialPhase)
        {
            X = x;
            Y = y;
            _type = type;
            _wingPhase = initialPhase;
        }

        public void Fly(int skyWidth)
        {
            X += _type.BaseSpeed;
            _wingPhase += 0.3f;

            // Якщо птах вилетів за правий край неба - повертаємо зліва
            if (X > skyWidth + 20)
            {
                X = -20;
            }
        }

        public void Draw(Graphics g)
        {
            float flap = (float)System.Math.Sin(_wingPhase) * 6f;
            _type.Draw(g, X, Y, flap);
        }
    }
}