// Include the namespaces (code libraries) you need below.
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
                if(distance < sumOfRadii)
                {
                    isCollidingZH = true;
                }
                else
                {
                    isCollidingZH = false;
                }
                
            }


            if (isCollidingZH == true)
                //game over
        }

        //collision if new function
        //public void DetectCollisionZH(Zombie[] zombies , Hero hero)
        //{
        //    for (int i = 0; i < zombies.Length; i++)
        //    {
        //        float distance = Vector2.Distance(hero.position, zombies[i].position);
        //        float sumOfRadii = zombieRadius + heroRadius;

               
        //    }
        //}

    }

}
