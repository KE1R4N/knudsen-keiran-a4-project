using System;
using System.Collections.Generic;
using System.Text;

namespace MohawkGame2D
{
    public class Vampire
    {
        public float x;
        public float y;
        float vampireRadius = 20;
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
            Draw.Circle(x + 800, y, vampireRadius);


        }


    }
}
