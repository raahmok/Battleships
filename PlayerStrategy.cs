using System;

////??? PROC JSOU TY FUNKCE S MAPOU Y,X A NE X,Y KAMO TO VYMYSLEL NAKEJ SMOULA
///
///
/// note:
/// muzu pouzit public funkci CheckForAvailability();
///
///
/// //Don't try this at home.
//     _data[y + (selectedDirection == Direction.Up ? -s : (selectedDirection == Direction.Down ? s : 0)),
//         x + (selectedDirection == Direction.Right
//             ? s
//             : (selectedDirection == Direction.Left ? -s : 0))] = (TileData)(i + 3);
// }

///    /\ lol
///
///
///

namespace ProgramovaciUloha
{
    public interface IStrategy
    {
        void Initialize();
        void MakeAMove(Map map);
    }

    public class ExampleStrategy : IStrategy
    {
        int myVariable;

        // Every strategy is initialized at the beginning of each game
        public void Initialize()
        {
            myVariable = 3;
        }

        //This is the method that will be called every time you have to make a move.
        public void MakeAMove(Map map)
        {
            if (CanIShootHere(myVariable, map))
            {
                map.Shoot(myVariable, myVariable); // map.Shoot(Y,X) will shoot at the given [Y,X] position
            }

            //Console.WriteLine(map); //I can use this to write the game board to the console each round
        }

        // You can and should create helping methods
        private bool CanIShootHere(int num, Map map)
        {
            // map.Look(Y,X) will give me either Tile.miss or Tile.hit or Tile.unkown
            if (map.Look(myVariable, myVariable) == Tile.Unknown)
                return true;
            else
                return false;
        }
    }

    //This strategy should shoot randomly.
    public class RandomStrategy : IStrategy
    {
        Random r;
        public void Initialize()
        {
            //todo:
            r = new Random();
        }

        public void MakeAMove(Map map)
        {
            //todo:
            map.Shoot(r.Next(0,10), r.Next(0,10)); // map.Shoot(Y,X) will shoot at the given [Y,X] position

            //Console.WriteLine(map); //I can use this to write the game board to the console each round
        }
    }

    //This strategy should shoot randomly, but only where it hasn't shot at before.
    public class NoDuplicateRandomStrategy : IStrategy
    {
        Random r;
        int rx;
        int ry;
        public void Initialize()
        {
            //todo:
            r = new Random();
            rx = 0;
            ry = 0;
        }

        public void MakeAMove(Map map)
        {
            //todo:

            do
            {
            rx = r.Next(0,10);
            ry = r.Next(0,10);
            } while(!CanIShootHere(rx, ry, map));

            map.Shoot(ry, rx); // map.Shoot(Y,X) will shoot at the given [Y,X] position

            //Console.WriteLine(map); //I can use this to write the game board to the console each round
        }

        private bool CanIShootHere(int rx, int ry, Map map)
        {
            // map.Look(Y,X) will give me either Tile.miss or Tile.hit or Tile.unkown
            if (map.Look(ry, rx) == Tile.Unknown)
                return true;
            else
                return false;
        }
    }

    //This strategy should sequentially shoot at every tile starting (for example) at the top left corner, going to the right and then the next row.
    public class LinearStrategy : IStrategy
    {
        int x;
        int y;
        public void Initialize()
        {
            x = 0;
            y = 0;
        }

        public void MakeAMove(Map map)
        {

            map.Shoot(y, x); // map.Shoot(Y,X) will shoot at the given [Y,X] position
            if(x < map.Size - 1)
            {
                x++;
            }
            else
            {
                x = 0;
                y++;
            }
        }
    }

    //This strategy should shoot randomly, but when it hits a ship, it should be shooting (hunting) near that hit until it sinks a ship.
    public class NoDuplicateRandomHuntingStrategy : IStrategy
    {
        // if(nemam kam strilet)
        // {
        //      hledej kam strilet  #done
        // }
        // jinakwwww
        // {
        //      if(nevim kudy){
        //          hledej kudy
        //      }
        //       jinak
        //      {
        //          strilej tim smerem
        //          kdyz dojdes na konec nemas potopeno
        //          vrat se na puvodni pozici a strilej opacnym smerem
        //          jinak mas potopeno a hledej dal
        //       }
        // }


        //pokud se stane ze nahodou strelim na policko a nemuzu strelit na jiny policko tak se na to vyser a proste nahodne srilej dal

        //priklad

        //[ ][ ][ ][ ][ ][ ][ ][ ][ ][ ]
        //[ ][ ][ ][ ][ ][ ][ ][ ][ ][ ]
        //[ ][ ][ ][ ][ ][ ][ ][ ][ ][ ]
        //[ ][ ][ ][ ][ ][ ][ ][ ][ ][ ]
        //[ ][ ][ ][6][ ][ ][ ][ ][ ][ ]
        //[ ][ ][ ][6][7][7][7][7][7][ ]
        //[ ][ ][ ][6][ ][ ][ ][ ][ ][ ]
        //[ ][ ][ ][6][ ][ ][ ][ ][ ][ ]
        //[ ][ ][ ][ ][ ][ ][ ][ ][ ][ ]
        //[ ][ ][ ][ ][ ][ ][ ][ ][ ][ ]


        //[ ][ ][ ][ ][ ][ ][ ][ ][ ][ ]
        //[ ][ ][ ][ ][ ][ ][ ][ ][ ][ ]
        //[ ][ ][ ][ ][ ][ ][ ][ ][ ][ ]
        //[ ][ ][ ][ ][ ][ ][ ][ ][ ][ ]
        //[ ][ ][ ][6][ ][ ][ ][ ][ ][ ]
        //[ ][ ][ ][x][x][x][x][x][x][ ]
        //[ ][ ][ ][6][ ][ ][ ][ ][ ][ ]
        //[ ][ ][ ][6][ ][ ][ ][ ][ ][ ]
        //[ ][ ][ ][ ][ ][ ][ ][ ][ ][ ]
        //[ ][ ][ ][ ][ ][ ][ ][ ][ ][ ]

        //pokud trefim lod cislo 7 a omylem trefim i jedno z policek cisla 6 tak pak budou oddeliny a bude to delat bordel
        // takze kdyz treba trefim potom tu jednu sestku nahore tak mam 2 moznosti
        //budto po trefeni osamoceneho policka prestat zabijet a nahodne hledat dal
        //a nebo hledat v danem smeru dokud nenajdu policko na ktere je mozne strilet

        //otec abraham mel sedum synu
        //jednoho nutil programovat algoritmy strategie lodnich bitev a stal jsem z nej furry femboy

        /// note: jeste co bych mohl udelat je ze si budu zapisovat vsechny hity ktery jeste nesunknuly pokud nahodou se trefil do jiny lodi nez ve ktery jsem zacal a tu pak dorazit
        /// nevadi to je budouci problem

        //private Vector<Pos>AdjTiles;
        int currentDirection; /// if 0 then unknown
        int[,] adjTiles  = {{67,67}, {0, -1}, {0, 1}, {1, 0}, {-1, 0}};
        ////////                        UP     DOWN    RIGHT    LEFT
        Random r;
        bool searching;  //rika jestli zrovna nahodne strilim nebo jestli mam target na ktery strilet
        bool reverse;  //promena ktera rika jestli uz jsem jednou otocil smer, brani zacykleni
        Pos lastHit;   //pozice posledni uspesne strely
        Pos originalHit;   //pozice pocatecni uspesne strely

        public void Initialize()
        {
            r = new Random();
            searching = true;
            reverse = false;
            lastHit = new Pos(0,0);
            originalHit = new Pos(0,0);
            currentDirection = 0;
        }

        public void MakeAMove(Map map)
        {
            //if i dont know where is a ship shoot randomly
            if (searching)
            {
                RandomHunt(map);
            }
            else if (currentDirection == 0)  //now i know the starting point but dont know where to shoot
            {
                getDirection(map);
            }
            else //if i know whereabouts of a ship shoot until its destroyed
            {
                SeekAndDestroy(map);
            }

            if(67==69)
            {
                SeekAndDestroy2(map);
            }

            Console.WriteLine("searching: " + searching);
            Console.WriteLine("reverse: " + reverse);
            Console.WriteLine("current direction: " + currentDirection);
            Console.WriteLine("move number: " + map.ShotCounter);
            Console.WriteLine(map);
            Console.WriteLine();

        }

        private void RandomHunt(Map map)
        {
            int rx;
            int ry;
            //dokud nenajdes volny misto hledej kam strilet
            do
            {
                rx = r.Next(0,map.Size);
                ry = r.Next(0,map.Size);
            } while(!CanIShootHere(rx, ry, map));

            Result resultOfShot = map.Shoot(ry, rx);
            //strilim dokud lod nepotopim jelikoz uz neni kam minout lod musi byt dycky potopena
            //

            if(resultOfShot == Result.Hit)
            {
                // i uz vim kam mam strilet takze nehledej ale eliminuj
                searching = false;
                // save the shot position
                originalHit.X = rx;
                originalHit.Y = ry;
                currentDirection = 0;
                Console.WriteLine("#### HIT ####");
                Console.WriteLine("Originalhit: " + originalHit.X + ' ' + originalHit.Y);
            }
            else if((int)resultOfShot > 1)
            {
                // potopil jsem lod takze skibidi a muzu pokracovat v hledani
                searching = true;
                currentDirection = 0;
                Console.WriteLine("#### SUNK ####");
            }
        }


        private void getDirection(Map map)   // Excelentne tohle funguje
        {

            Console.WriteLine("get direction");

            //cycle through adj tiles until i can shoot
            //
            int adjCycle = 0;
            int x;
            int y;

            //checkni vsechny directions kdyz najdes neco volneho tak strilej
            do
            {
                adjCycle++;
                Console.WriteLine("adjacent cycle: " + adjCycle);
                if (adjCycle > 4)
                {
                    searching = true;
                    RandomHunt(map);
                    return;
                }
                x = originalHit.X + adjTiles[adjCycle, 0];
                y = originalHit.Y + adjTiles[adjCycle, 1];
            }
            while (!CanIShootHere(x, y, map));

            Console.WriteLine("kam chci strilet: " + x + ' ' + y);

            // shoot and if i hit then note the direction and continue
            // if i dont hit nothing happens and i keep shooting around

            Result resultOfShot = map.Shoot(y, x);

            if (resultOfShot == Result.Hit)
            {
                currentDirection = adjCycle;
                lastHit.X = x;
                lastHit.Y = y;
                searching = false;
                Console.WriteLine("#### HIT ####");
            }
            else if ((int)resultOfShot > 1)
            {
                // potopil jsem lod takze skibidi a muzu pokracovat v hledani
                searching = true;
                Console.WriteLine("#### SUNK ####");
            }

            Console.WriteLine("Originalhit: " + originalHit.X + ' ' + originalHit.Y);
        }


        private void SeekAndDestroy2(Map map)
        {
//             //podle posledniho hitu zjisti kam strilet
//             // pokud se netrefis nastav reverse
//             // pokud je tam obsazeno zkus to znovu na opacne strane
//             //
//             Console.WriteLine("seek and destroy");
//             Console.WriteLine("Originalhit: " + originalHit.X + ' ' + originalHit.Y);
//             Console.WriteLine("Lasthit: " + lastHit.X + ' ' + lastHit.Y);
//             Console.WriteLine("where i want to shoot: " + x + ' ' + y);
//
//             Result resultOfShot;
//
//             int x = lastHit.X + adjTiles[currentDirection, 0];
//             int y = lastHit.Y + adjTiles[currentDirection, 1];
//
//             if(CanIShootHere(x, y, map))
//             {
//
//             }
        }

        private void SeekAndDestroy(Map map)
        {
            //kdyz nevim kam mam strilet tak najdi vedlejsi policko ktery bude odpovidat
            Console.WriteLine("seek and destroy");


            int x = lastHit.X + adjTiles[currentDirection, 0];
            int y = lastHit.Y + adjTiles[currentDirection, 1];

            Console.WriteLine("Originalhit: " + originalHit.X + ' ' + originalHit.Y);
            Console.WriteLine("Lasthit: " + lastHit.X + ' ' + lastHit.Y);
            Console.WriteLine("where i want to shoot: " + x + ' ' + y);

            if(x == lastHit.X && y == lastHit.Y)
            {
                throw new Exception("strilis na stejny misto blbecku!");
                return;
            }

            Result resultOfShot;

            //////////

            //pokud je v danem smeru kam strilet tak strilej

            if (CanIShootHere(x, y, map))
            {
                Console.WriteLine("jo kamo muzes vystrelit na " + x + ' ' + y);
                //vystrelim a pokud jsem trefil tak zapis posledni trefu a nic nedelej
                resultOfShot = map.Shoot(y, x);
                if (resultOfShot == Result.Hit)
                {
                    lastHit.X = x;
                    lastHit.Y = y;
                    Console.WriteLine("#### HIT ####");
                }
                else if (resultOfShot == Result.Miss)
                {
                    if (reverse)
                    {
                        searching = true;
                        reverse = false;
                    }
                    else
                    {
                        reverseDirection();
                        Console.WriteLine("haha debil netrefil se");
                    }
                }
                else if ((int)resultOfShot > 1)
                {
                    // potopil jsem lod takze skibidi a muzu pokracovat v hledani
                    searching = true;
                    reverse = false;
                    Console.WriteLine("#### SUNK ####");
                }
                return;
            }

            // if (reverse)
            // {
            //     Console.WriteLine("uz jsi se jednou otocil a nemuzes strilet dal tak se na to vyser a hledej dal");
            //     searching = true;
            //     reverse = false;
            //     //RandomHunt(map);  //pravdepodobne v nejakem kole nevystrelim
            // }

            Console.WriteLine("nemuzes pokracovat ve smeru tak to votoc a strilej dal");
            reverseDirection();
            // Console.WriteLine("Originalhit: " + originalHit.X + ' ' + originalHit.Y);
            // Console.WriteLine("Lasthit: " + lastHit.X + ' ' + lastHit.Y);
            // i tried it at home and now my home is on fire
            // currentDirection = currentDirection == (int)Direction.Up ? (int)Direction.Down : (int)Direction.Up;
            // currentDirection = currentDirection == (int)Direction.Left ? (int)Direction.Right : (int)Direction.Left;


            x = lastHit.X + adjTiles[currentDirection, 0];
            y = lastHit.Y + adjTiles[currentDirection, 1];

            if (CanIShootHere(x, y, map))
            {
                Console.WriteLine("jo kamo muzes vystrelit na " + x + ' ' + y);
                resultOfShot = map.Shoot(y, x);
                //strilim dokud lod nepotopim jelikoz uz neni kam minout lod musi byt dycky potopena
                if (resultOfShot == Result.Hit)
                {
                    lastHit.X = x;
                    lastHit.Y = y;
                    Console.WriteLine("#### HIT ####");
                }
                else if (resultOfShot == Result.Miss)
                {
                    if (reverse)
                    {
                        Console.WriteLine("netrefil ses ale uz se nemuzes otocit");
                        searching = true;
                        reverse = false;
                    }
                    else
                    {
                        reverseDirection();
                        Console.WriteLine("haha debil netrefil se");
                    }
                }
                else if ((int)resultOfShot > 1)
                {
                    // potopil jsem lod takze skibidi a muzu pokracovat v hledani
                    searching = true;
                    reverse = false;
                    Console.WriteLine("#### SUNK ####");
                }
            }
            else
            {
                searching = true;
                RandomHunt(map);
            }
        }

        private bool CanIShootHere(int rx, int ry, Map map)
        {
            if (!map.WithinBounds(ry, rx))
                return false;
            if (map.Look(ry, rx) != Tile.Unknown)
                return false;
            else
                return true;
        }
//
//         private Result ShootWithCheck(int x, int y, Map map)
//         {
//             Result r = map.Shoot(y, x);
//
//             if (r == Result.Hit)
//             {
//
//             }
//         }


        private void reverseDirection()
        {
            Console.WriteLine("reverse direction");
            //lod neni potopena ale pokracuje na druhe strane takze obratit smer a strilet na druhou stranu
            lastHit.X = originalHit.X;
            lastHit.Y = originalHit.Y;
            reverse = true;
            // currentDirection = currentDirection == (int)Direction.Up ? (int)Direction.Down : (int)Direction.Up;
            // currentDirection = currentDirection== (int)Direction.Left ? (int)Direction.Right : (int)Direction.Left;
            switch (currentDirection)
            {
                case (int)Direction.Up:
                    currentDirection = (int)Direction.Down;
                    break;
                case (int)Direction.Down:
                    currentDirection = (int)Direction.Up;
                    break;
                case (int)Direction.Left:
                    currentDirection = (int)Direction.Right;
                    break;
                case (int)Direction.Right:
                    currentDirection = (int)Direction.Left;
                    break;
            }
        }


        // private bool CanIShootHere(Pos pos, Map map)
        // {
        //     if (map.Look(pos.y, pos.x) == Tile.Unknown)
        //         return true;
        //     else
        //         return false;
        // }
    }


    //This strategy should shoot the same as LinearStrategy, but only shoot every other tile
    public class DitheredStrategy : IStrategy
    {
        bool searching;
        int[,] adjTiles  = {{67,67}, {0, -1}, {0, 1}, {1, 0}, {-1, 0}};
        ////////                        UP     DOWN    RIGHT    LEFT
        Pos pSearch;
        List<Pos> hitStack;
        int huntIndex;
        public void Initialize()
        {
            pSearch = new Pos();
            huntIndex = 0;
            hitStack = new List<Pos>();
            searching = true;
        }

        public void MakeAMove(Map map)
        {
            if(searching)
                paritySearch(map);
            else
                stackHunt(map);


            Console.WriteLine("searching: " + searching);
            Console.WriteLine(map);
            Console.WriteLine();
        }

        private void paritySearch(Map map)
        {
            Result resultOfShot = Shoot(pSearch.X, pSearch.Y, map);
            Pos hitPos = new Pos();

            if(resultOfShot == Result.Hit)
            {
                hitStack.Add(pSearch);
            }

            if(pSearch.X < map.Size-2)
            {
                pSearch.X += 2;
            }
            else
            {
                if(pSearch.Y == map.Size-1)
                {
                    searching = false;
                    printHitStack();
                    // map.Shoot(-1, -1);
                    return;
                }


                pSearch.Y += 1;
                pSearch.X = 0;
                if(pSearch.Y % 2 == 1)
                {
                    pSearch.X = 1;
                }
            }
        }

        private void stackHunt(Map map)
        {
            Pos hitPos = new Pos();
            Console.WriteLine("aktualni target: " + hitStack[huntIndex].X + ' ' + hitStack[huntIndex].Y);
            Console.WriteLine("huntIndex: " + huntIndex);
            //pro kazde policko ve stacku vystrel na vsechny ostatni pole, kdyz uz zadny nejsou, jdi dal
            for(int i = 1; i < 5; i++)
            {
                int xx = hitStack[huntIndex].X + adjTiles[i,0];
                int yy = hitStack[huntIndex].Y + adjTiles[i,1];
                if(CanIShootHere(xx, yy, map))
                {
                    Console.WriteLine("jo kamo muzes vystrelit na " + xx + ' ' + yy);
                    if(Shoot(xx, yy, map) == Result.Hit)
                    {
                        Console.WriteLine("husty trefil ses mega popici");
                        hitPos.X = xx;
                        hitPos.Y = yy;
                        hitStack.Add(hitPos);
                    }
                    printHitStack();
                    return;
                }
            }

            huntIndex++;
            stackHunt(map);
        }

        private bool CanIShootHere(int x, int y, Map map)
        {
            if (map.Look(y, x) == Tile.Unknown && map.WithinBounds(y, x))
            {
                Console.WriteLine("jo kamo muzes vystrelit na " + x + ' ' + y);
                return true;
            }
            else
            {
                return false;
            }
        }

        private Result Shoot(int x, int y, Map map)
        {
            return map.Shoot(y, x);
        }

        private void printHitStack()
        {
            foreach(Pos p in hitStack)
            {
                Console.WriteLine("hitstack: " + p.X + ' ' + p.Y);
            }
        }
    }

    //Do whatever
    public class CustomStrategy : IStrategy
    {
        public void Initialize()
        {
            //todo:
        }

        public void MakeAMove(Map map)
        {
            //todo:
        }
    }
}
