using System;
using System.Collections.Generic;
using System.Text;

namespace MohawkGame2D
{
    public class Vampire
    {
        float x;
        float y;
        float radius = 20;
        float speed = 70;

        public void Setup()
        {
            y = Random.Float(350, 600);
            x = Random.Float(-800, 790);
        }

        public void Update()
        {
            x -= Time.DeltaTime * speed;

            Draw.SetFillColor(Color.Red);
            Draw.Circle(x + 800, y, radius);


        }


    }
}
