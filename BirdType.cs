using System.Drawing;

namespace Lab7_Flyweight
{
    // Легковаговик: зберігає спільні властивості для всіх птахів одного виду
    public class BirdType
    {
        public string SpeciesName { get; }
        public Color BirdColor { get; }
        public int WingSpan { get; }
        public int BaseSpeed { get; }

        public BirdType(string speciesName, Color birdColor, int wingSpan, int baseSpeed)
        {
            SpeciesName = speciesName;
            BirdColor = birdColor;
            WingSpan = wingSpan;
            BaseSpeed = baseSpeed;
        }

        // Малюємо силует птаха (галочка в польоті) у заданих координатах
        public void Draw(Graphics g, float x, float y, float flapOffset)
        {
            using (Pen pen = new Pen(BirdColor, 2.5f))
            {
                float halfSpan = WingSpan / 2f;
                // Ліве та праве крило з невеликим змахом
                g.DrawLine(pen, x - halfSpan, y - flapOffset, x, y);
                g.DrawLine(pen, x, y, x + halfSpan, y - flapOffset);
            }
        }
    }
}