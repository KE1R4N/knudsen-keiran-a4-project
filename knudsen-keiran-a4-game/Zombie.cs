using System;
using System.Collections.Generic;
using System.Text;

namespace MohawkGame2D
{
    public class Zombie
    {
        float x;
        float y;
        float radius = 20;
        float speed = 50;

        public void Setup()
        {
            y = Random.Float(350,600);
            x = Random.Float(-8, 700);
        }

        public void Update()
        {
            x -= Time.DeltaTime * speed;

            Draw.SetFillColor(Color.Green);
            Draw.Circle(x + 800, y, radius);
        }


    }
}
