// Include the namespaces (code libraries) you need below.
using Raylib_cs;
using System;
using System.Numerics;

// The namespace your code is in.
namespace MohawkGame2D
{
    /// <summary>
    ///     Your game code goes inside this class!
    /// </summary>
    public class Game
    {
        Hero hero = new Hero();
        Zombie zombie = new Zombie();

        Vampire vampire = new Vampire();

        Zombie[] zombies;
        Vampire[] vampires;
        float heroRadius = 20;
        float zombieRadius = 20;
        float vampireRadius = 20;

        bool isCollidingZH = false;
        bool isCollidingVH = false;
        bool gameOver = false;
        public void Setup()
        {
            Window.SetSize(800, 600);
            Window.SetTitle("Creature Feature");

            zombies = new Zombie[5];

            for (int i = 0; i < zombies.Length; i++)
            {
                zombies[i] = new Zombie();
                zombies[i].Setup();

            }

            vampires = new Vampire[5];

            for (int i = 0; i < vampires.Length; i++)
            {
                vampires[i] = new Vampire();
                vampires[i].Setup();

            }


        }
     
        public void Lose()
        {
            if (gameOver == true)
            {

                Draw.SetFillColor("#5e131a");
                Draw.Rectangle(0, 0, Window.Width, Window.Height);
                //text doesn't work
                //Graphics.DrawString("Game Over!", 400, 300, 40);

            }
        }
        

        public void Update()
        {
            Window.ClearBackground("#1f304a");

            //might do gravestones
            //for (int i = 0; i < 3; i++)
            //{
            //    int x = i * 60;
            //    Draw.SetFillColor(Color.Gray);
            //    Draw.Rectangle(x + 100, 300, 50, 70);
            //}


            Draw.SetLineSize(0);
            Draw.SetFillColor("#332e22");
            Draw.Rectangle(0, 350, Window.Width, 350);

            Draw.SetFillColor("#ebeffa");
            Draw.Circle(650, 50, 70);


            hero.Update();


            for (int i = 0; i < zombies.Length; i++)
            {
                zombies[i].Update();
            }

            for (int i = 0; i < vampires.Length; i++)
            {
                vampires[i].Update();
            }

            //collision detection

            for (int i = 0; i < zombies.Length; i++)
            {
                float distance = Vector2.Distance(hero.position, new Vector2(zombies[i].x, zombies[i].y));

                float sumOfRadii = zombieRadius + heroRadius;
                if (distance < sumOfRadii)
                {
                    isCollidingZH = true;
                    gameOver = true;
                }
                else
                {
                    isCollidingZH = false;
                }

            }
            for (int i = 0; i < vampires.Length; i++)
            {
                float distance = Vector2.Distance(hero.position, new Vector2(vampires[i].x, vampires[i].y));

                float sumOfRadii = vampireRadius + heroRadius;
                if (distance < sumOfRadii)
                {
                    isCollidingVH = true;
                    gameOver = true;
                }
                else
                {
                    isCollidingVH = false;
                }

            }

            Lose();
            // ^this worked, added Dec 7th 10:30pm to show loss screen permanently, but there is an issue with the collision.
            // it detects too early when the enemies aren't even touching the player.

            hero.Win();
            



            //if (isCollidingZH == true)
            //{
            //    Draw.SetFillColor("#5e131a");
            //    Draw.Rectangle(0, 0, Window.Width, Window.Height);

            //}


        }

        //void GameOver()
        //{
        //    if (isCollidingZH == true)
        //    {
        //        gameOver = true;
        //        Draw.SetFillColor("#5e131a");
        //        Draw.Rectangle(0, 0, Window.Width, Window.Height);

        //    }
        //    if(isCollidingVH == true)
        //    {
        //        gameOver = true;
        //        Draw.SetFillColor("#5e131a");
        //        Draw.Rectangle(0,0, Window.Width, Window.Height);

        //    }
        //}

    }
}
