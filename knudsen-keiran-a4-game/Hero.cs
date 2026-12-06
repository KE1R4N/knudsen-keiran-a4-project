using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace MohawkGame2D
{
    public class Hero
    {
        //Vector2 positionX = new Vector2(50);
        //Vector2 positionY = new Vector2(420);
        public Vector2 position = new Vector2(50, 420);
        float heroRadius = 20;
        public void Setup()
        {

        }

        public void Update()
        {
            Vector2 input = new Vector2(0 ,0);
                        

            if (Input.IsKeyboardKeyDown(KeyboardKey.Up) || Input.IsKeyboardKeyDown(KeyboardKey.W))
            {
                input.Y = -1;
            }
            if(Input.IsKeyboardKeyDown(KeyboardKey.Down) || Input.IsKeyboardKeyDown(KeyboardKey.S))
            {
                input.Y = 1;
            }

            if (Input.IsKeyboardKeyDown(KeyboardKey.Left) || Input.IsKeyboardKeyDown(KeyboardKey.A))
            {
                input.X = -1;
            }
            if (Input.IsKeyboardKeyDown(KeyboardKey.Right) || Input.IsKeyboardKeyDown(KeyboardKey.D))
            {
                input.X = 1;
            }


            if (position.Y < 350)
            {
                position.Y = 350;
            }

            if (position.Y > 600)
            {
                position.Y = 600;
            }

            if(position.X < 0)
            {
                position.X = 0;
            }

           
            //positionX = input.X * 150f * Time.DeltaTime;
            //positionY = input.Y * 150f * Time.DeltaTime;
            position += input * 150 * Time.DeltaTime;

            DrawHero();

        }

        public void Win()
        {
            if (position.X >= 800)
            {
                Draw.SetFillColor("#b6f59f");
                Draw.Rectangle(0, 0, Window.Width, Window.Height);
                //Draw.SetFillColor(Color.Black);
                //Draw.String("You Win!", 300, 250, 40);
            }
        }

        public void DrawHero()
        {

            Draw.SetFillColor(Color.Blue);
            Draw.Circle(position, heroRadius);
            //Draw.Rectangle(positionX, positionY, 40, 60);
        }
    }

}
