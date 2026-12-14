using System;
using System.Runtime.InteropServices;

////??? PROC JSOU TY FUNKCE S MAPOU Y,X A NE X,Y KAMO TO VYMYSLEL NAKEJ SMOULA
///
/// ne realne me zajima proc jsou ty promenny deklarovany x y ale ve funkcich jsou argumenty y x
/// jestli to ma nejakej duvod nebo jestli je to na zmateni blbecku
///
///
/// public class Pos
// {
//     public int X, Y;
//
//     public Pos()
//     {
//         X = 0;
//         Y = 0;
//     }
//
//     public Pos(int iy, int ix)
//     {
//         X = ix;
//         Y = iy;
//     }
// }
///
///
/// note:
/// muzu pouzit public funkci CheckForAvailability();
///
/// note2:
/// nepouzil jsem ji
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
///
/// ####################
/// tohle zadani me hrozne bavilo cekal jsem ze to budeme muset delat od zakladu ale tohle je mnohem zajimavejsi doufamze dostanu cokoladu moc jsem se snazil
/// teda az na argumenty ve funkcich (y, x) to je ultimatni bs
///
/// oukej uz jsem si to vyhledal a dava to smysl my bad ale nikde jsem to nevidel jeste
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

            ////Console.WriteLine(map); //I can use this to write the game board to the //Console each round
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
            map.Shoot(r.Next(0,map.Size), r.Next(0,map.Size)); // map.Shoot(Y,X) will shoot at the given [Y,X] position

            ////Console.WriteLine(map); //I can use this to write the game board to the //Console each round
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
            rx = r.Next(0,map.Size);
            ry = r.Next(0,map.Size);
            } while(!CanIShootHere(rx, ry, map));

            map.Shoot(ry, rx); // map.Shoot(Y,X) will shoot at the given [Y,X] position

            ////Console.WriteLine(map); //I can use this to write the game board to the //Console each round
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
        int[,] adjTiles = { { 67, 67 }, { 0, -1 }, { 0, 1 }, { 1, 0 }, { -1, 0 } };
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
            lastHit = new Pos(0, 0);
            originalHit = new Pos(0, 0);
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

            //Console.WriteLine("searching: " + searching);
            //Console.WriteLine("reverse: " + reverse);
            //Console.WriteLine("current direction: " + currentDirection);
            //Console.WriteLine("move number: " + map.ShotCounter);
            //Console.WriteLine(map);
            //Console.WriteLine();

        }

        private void RandomHunt(Map map)
        {
            int rx;
            int ry;
            //dokud nenajdes volny misto hledej kam strilet
            do
            {
                rx = r.Next(0, map.Size);
                ry = r.Next(0, map.Size);
            } while (!CanIShootHere(rx, ry, map));

            Result resultOfShot = map.Shoot(ry, rx);
            //strilim dokud lod nepotopim jelikoz uz neni kam minout lod musi byt dycky potopena
            //

            if (resultOfShot == Result.Hit)
            {
                // i uz vim kam mam strilet takze nehledej ale eliminuj
                searching = false;
                // save the shot position
                originalHit.X = rx;
                originalHit.Y = ry;
                currentDirection = 0;
                //Console.WriteLine("#### HIT ####");
                //Console.WriteLine("Originalhit: " + originalHit.X + ' ' + originalHit.Y);
            }
            else if ((int)resultOfShot > 1)
            {
                // potopil jsem lod takze skibidi a muzu pokracovat v hledani
                searching = true;
                currentDirection = 0;
                //Console.WriteLine("#### SUNK ####");
            }
        }


        private void getDirection(Map map)   // Excelentne tohle funguje
        {

            //Console.WriteLine("get direction");

            //cycle through adj tiles until i can shoot
            //
            int adjCycle = 0;
            int x;
            int y;

            //checkni vsechny directions kdyz najdes neco volneho tak strilej
            do
            {
                adjCycle++;
                //Console.WriteLine("adjacent cycle: " + adjCycle);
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

            //Console.WriteLine("kam chci strilet: " + x + ' ' + y);

            // shoot and if i hit then note the direction and continue
            // if i dont hit nothing happens and i keep shooting around

            Result resultOfShot = map.Shoot(y, x);

            if (resultOfShot == Result.Hit)
            {
                currentDirection = adjCycle;
                lastHit.X = x;
                lastHit.Y = y;
                searching = false;
                //Console.WriteLine("#### HIT ####");
            }
            else if ((int)resultOfShot > 1)
            {
                // potopil jsem lod takze skibidi a muzu pokracovat v hledani
                searching = true;
                //Console.WriteLine("#### SUNK ####");
            }

            //Console.WriteLine("Originalhit: " + originalHit.X + ' ' + originalHit.Y);
        }


        private void SeekAndDestroy(Map map)
        {

            // v tehle funkci se opakuje totozny blok kodu ale uz se mi to nechce prepisovat a funguje to (˶>⩊<˶)

            //kdyz nevim kam mam strilet tak najdi vedlejsi policko ktery bude odpovidat
            //Console.WriteLine("seek and destroy");


            int x = lastHit.X + adjTiles[currentDirection, 0];
            int y = lastHit.Y + adjTiles[currentDirection, 1];

            //Console.WriteLine("Originalhit: " + originalHit.X + ' ' + originalHit.Y);
            //Console.WriteLine("Lasthit: " + lastHit.X + ' ' + lastHit.Y);
            //Console.WriteLine("where i want to shoot: " + x + ' ' + y);

            if (x == lastHit.X && y == lastHit.Y)
            {
                throw new Exception("strilis na stejny misto blbecku!");
                return;
            }

            Result resultOfShot;

            //////////

            //pokud je v danem smeru kam strilet tak strilej

            if (CanIShootHere(x, y, map))
            {
                //Console.WriteLine("jo kamo muzes vystrelit na " + x + ' ' + y);
                //vystrelim a pokud jsem trefil tak zapis posledni trefu a nic nedelej
                resultOfShot = map.Shoot(y, x);
                if (resultOfShot == Result.Hit)
                {
                    lastHit.X = x;
                    lastHit.Y = y;
                    //Console.WriteLine("#### HIT ####");
                }
                else if (resultOfShot == Result.Miss)
                {
                    if (reverse)
                    {
                        searching = true;
                        reverse = false;
                        //Console.WriteLine("netrefil ses ale uz se nemuzes otocit");
                    }
                    else
                    {
                        reverseDirection();
                        //Console.WriteLine("haha debil netrefil se");
                    }
                }
                else if ((int)resultOfShot > 1)
                {
                    // potopil jsem lod takze skibidi a muzu pokracovat v hledani
                    searching = true;
                    reverse = false;
                    //Console.WriteLine("#### SUNK ####");
                }
                return;
            }

            // if (reverse)
            // {
            //     //Console.WriteLine("uz jsi se jednou otocil a nemuzes strilet dal tak se na to vyser a hledej dal");
            //     searching = true;
            //     reverse = false;
            //     //RandomHunt(map);  //pravdepodobne v nejakem kole nevystrelim
            // }
            //
            //
            //
            // ༼;´༎ຶ ۝ ༎ຶ༽

            //Console.WriteLine("nemuzes pokracovat ve smeru tak to votoc a strilej dal");
            reverseDirection();
            // //Console.WriteLine("Originalhit: " + originalHit.X + ' ' + originalHit.Y);
            // //Console.WriteLine("Lasthit: " + lastHit.X + ' ' + lastHit.Y);
            // i tried it at home and now my home is on fire
            // currentDirection = currentDirection == (int)Direction.Up ? (int)Direction.Down : (int)Direction.Up;
            // currentDirection = currentDirection == (int)Direction.Left ? (int)Direction.Right : (int)Direction.Left;


            x = lastHit.X + adjTiles[currentDirection, 0];
            y = lastHit.Y + adjTiles[currentDirection, 1];

            if (CanIShootHere(x, y, map))
            {
                //Console.WriteLine("jo kamo muzes vystrelit na " + x + ' ' + y);
                resultOfShot = map.Shoot(y, x);
                //strilim dokud lod nepotopim jelikoz uz neni kam minout lod musi byt dycky potopena
                if (resultOfShot == Result.Hit)
                {
                    lastHit.X = x;
                    lastHit.Y = y;
                    //Console.WriteLine("#### HIT ####");
                }
                else if (resultOfShot == Result.Miss)
                {
                    if (reverse)
                    {
                        //Console.WriteLine("netrefil ses ale uz se nemuzes otocit");
                        searching = true;
                        reverse = false;
                    }
                    else
                    {
                        reverseDirection();
                        //Console.WriteLine("haha debil netrefil se");
                    }
                }
                else if ((int)resultOfShot > 1)
                {
                    // potopil jsem lod takze skibidi a muzu pokracovat v hledani
                    searching = true;
                    reverse = false;
                    //Console.WriteLine("#### SUNK ####");
                }
            }
            else
            {
                searching = true;
                //Console.WriteLine("nemuzes strilet ani jednim smerem, hledej dal");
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


        private void reverseDirection()
        {
            //Console.WriteLine("reverse direction");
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
    }


    //This strategy should shoot the same as LinearStrategy, but only shoot every other tile
    //
    //
    // tohle byl uplne breeze oproti tomu co jsem si vymyslel predtim T_T
    public class DitheredStrategy : IStrategy
    {
        bool searching;
        int[,] adjTiles = { { 67, 67 }, { 0, -1 }, { 0, 1 }, { 1, 0 }, { -1, 0 } };
        ////////                        UP     DOWN    RIGHT    LEFT
        //Pos pSearch;
        List<Pos> hitStack;
        int huntIndex;
        Random r;
        public void Initialize()
        {
            //pSearch = new Pos();
            huntIndex = 0;
            hitStack = new List<Pos>();
            searching = true;
            r = new Random();
        }

        public void MakeAMove(Map map)
        {
            if (searching)
                parityHunt(map);
            else
                SeekAndDestroy(map);


            //Console.WriteLine("searching: " + searching);
            //Console.WriteLine("move number: " + map.ShotCounter);
            printHitStack();
            //Console.WriteLine(map);
            //Console.WriteLine();
        }

        private void parityHunt(Map map)
        {
            int rx = 0;
            int ry = 0;
            bool xyIsGood = false;

            while (!xyIsGood)
            {
                rx = r.Next(0, map.Size);
                ry = r.Next(0, map.Size);
                if (CanIShootHere(rx, ry, map) && ((rx % 2 == 0 && ry % 2 == 0) || ((rx % 2 == 1 && ry % 2 == 1))))
                {
                    xyIsGood = true;
                }

            }

            Result resultOfShot = map.Shoot(ry, rx);

            if (resultOfShot != Result.Miss)
            {
                // i uz vim kam mam strilet takze nehledej ale eliminuj
                searching = false;
                hitStack.Add(new Pos(ry, rx));
                //Console.WriteLine("#### HIT ####");
            }
        }

        private void SeekAndDestroy(Map map)
        {

            //Console.WriteLine("seek and destroy");
            //Console.WriteLine("hunt index: " + huntIndex);
            //Console.WriteLine("hit stack count: " + hitStack.Count);
            int adjCycle = 0;
            int x;
            int y;

            //checkni vsechny directions kdyz najdes neco volneho tak strilej
            do
            {
                adjCycle++;
                //Console.WriteLine("adjacent cycle: " + adjCycle);
                if (adjCycle > 4)
                {
                    //kdyz uz nemam kam strilet zacni hledat dal
                    if (huntIndex == hitStack.Count - 1)
                    {
                        //Console.WriteLine("zkontroloval jsi vsechny dostupne targety hledej dal");
                        searching = true;
                        parityHunt(map);
                    }
                    else
                    {
                        //Console.WriteLine("policko prozkoumano jedem dal");
                        huntIndex++;
                        SeekAndDestroy(map);
                    }
                    return;
                }
                x = hitStack[huntIndex].X + adjTiles[adjCycle, 0];
                y = hitStack[huntIndex].Y + adjTiles[adjCycle, 1];
            }
            while (!CanIShootHere(x, y, map));

            Result resultOfShot = map.Shoot(y, x);

            if (resultOfShot > Result.Miss)
            {
                //Console.WriteLine("#### HIT ####");
                hitStack.Add(new Pos(y, x));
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

        private Result Shoot(int x, int y, Map map)
        {
            return map.Shoot(y, x);
        }

        private void printHitStack()
        {
            foreach (Pos p in hitStack)
            {
                //Console.WriteLine("hitstack: " + p.X + ' ' + p.Y);
            }
        }
    }

    //Do whatever
    //
    //
    // basically parity hunt a ten muj target algoritmus ve kterym hledam jen v jednom smeru
    //
    public class CustomStrategy : IStrategy
    {
        int currentDirection; /// if 0 then unknown
        int[,] adjTiles = { { 67, 67 }, { 0, -1 }, { 0, 1 }, { 1, 0 }, { -1, 0 } };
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
            lastHit = new Pos(0, 0);
            originalHit = new Pos(0, 0);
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

            //Console.WriteLine("searching: " + searching);
            //Console.WriteLine("reverse: " + reverse);
            //Console.WriteLine("current direction: " + currentDirection);
            //Console.WriteLine("move number: " + map.ShotCounter);
            //Console.WriteLine(map);
            //Console.WriteLine();

        }

        private void RandomHunt(Map map)
        {

            int rx = 0;
            int ry = 0;
            bool xyIsGood = false;
            int loopCount = 0;

            while (!xyIsGood)
            {
                rx = r.Next(0, map.Size);
                ry = r.Next(0, map.Size);
                if (CanIShootHere(rx, ry, map))
                {
                    if (loopCount < map.Size * map.Size)
                    {
                        if ((rx % 2 == 0 && ry % 2 == 0) || (rx % 2 == 1 && ry % 2 == 1))
                        {
                            xyIsGood = true;
                        }
                    }
                    else
                    {
                        xyIsGood = true;
                    }
                }
                loopCount++;
            }

            Result resultOfShot = map.Shoot(ry, rx);
            //strilim dokud lod nepotopim jelikoz uz neni kam minout lod musi byt dycky potopena
            //

            if (resultOfShot == Result.Hit)
            {
                // i uz vim kam mam strilet takze nehledej ale eliminuj
                searching = false;
                // save the shot position
                originalHit.X = rx;
                originalHit.Y = ry;
                currentDirection = 0;
                ////Console.WriteLine("#### HIT ####");
                ////Console.WriteLine("Originalhit: " + originalHit.X + ' ' + originalHit.Y);
            }
            else if ((int)resultOfShot > 1)
            {
                // potopil jsem lod takze skibidi a muzu pokracovat v hledani
                searching = true;
                currentDirection = 0;
                ////Console.WriteLine("#### SUNK ####");
            }
        }


        private void getDirection(Map map)   // Excelentne tohle funguje
        {

            ////Console.WriteLine("get direction");

            //cycle through adj tiles until i can shoot
            //
            int adjCycle = 0;
            int x;
            int y;

            //checkni vsechny directions kdyz najdes neco volneho tak strilej
            do
            {
                adjCycle++;
                //Console.WriteLine("adjacent cycle: " + adjCycle);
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

            //Console.WriteLine("kam chci strilet: " + x + ' ' + y);

            // shoot and if i hit then note the direction and continue
            // if i dont hit nothing happens and i keep shooting around

            Result resultOfShot = map.Shoot(y, x);

            if (resultOfShot == Result.Hit)
            {
                currentDirection = adjCycle;
                lastHit.X = x;
                lastHit.Y = y;
                searching = false;
                //Console.WriteLine("#### HIT ####");
            }
            else if ((int)resultOfShot > 1)
            {
                // potopil jsem lod takze skibidi a muzu pokracovat v hledani
                searching = true;
                //Console.WriteLine("#### SUNK ####");
            }

            //Console.WriteLine("Originalhit: " + originalHit.X + ' ' + originalHit.Y);
        }


        private void SeekAndDestroy(Map map)
        {

            // v tehle funkci se opakuje totozny blok kodu ale uz se mi to nechce prepisovat a funguje to (˶>⩊<˶)

            //kdyz nevim kam mam strilet tak najdi vedlejsi policko ktery bude odpovidat
            //Console.WriteLine("seek and destroy");


            int x = lastHit.X + adjTiles[currentDirection, 0];
            int y = lastHit.Y + adjTiles[currentDirection, 1];

            //Console.WriteLine("Originalhit: " + originalHit.X + ' ' + originalHit.Y);
            //Console.WriteLine("Lasthit: " + lastHit.X + ' ' + lastHit.Y);
            //Console.WriteLine("where i want to shoot: " + x + ' ' + y);

            if (x == lastHit.X && y == lastHit.Y)
            {
                throw new Exception("strilis na stejny misto blbecku!");
                return;
            }

            Result resultOfShot;

            //////////

            //pokud je v danem smeru kam strilet tak strilej

            if (CanIShootHere(x, y, map))
            {
                //Console.WriteLine("jo kamo muzes vystrelit na " + x + ' ' + y);
                //vystrelim a pokud jsem trefil tak zapis posledni trefu a nic nedelej
                resultOfShot = map.Shoot(y, x);
                if (resultOfShot == Result.Hit)
                {
                    lastHit.X = x;
                    lastHit.Y = y;
                    //Console.WriteLine("#### HIT ####");
                }
                else if (resultOfShot == Result.Miss)
                {
                    if (reverse)
                    {
                        searching = true;
                        reverse = false;
                        //Console.WriteLine("netrefil ses ale uz se nemuzes otocit");
                    }
                    else
                    {
                        reverseDirection();
                        //Console.WriteLine("haha debil netrefil se");
                    }
                }
                else if ((int)resultOfShot > 1)
                {
                    // potopil jsem lod takze skibidi a muzu pokracovat v hledani
                    searching = true;
                    reverse = false;
                    //Console.WriteLine("#### SUNK ####");
                }
                return;
            }

            // if (reverse)
            // {
            //     //Console.WriteLine("uz jsi se jednou otocil a nemuzes strilet dal tak se na to vyser a hledej dal");
            //     searching = true;
            //     reverse = false;
            //     //RandomHunt(map);  //pravdepodobne v nejakem kole nevystrelim
            // }
            //
            //
            //
            // ༼;´༎ຶ ۝ ༎ຶ༽

            //Console.WriteLine("nemuzes pokracovat ve smeru tak to votoc a strilej dal");
            reverseDirection();
            // //Console.WriteLine("Originalhit: " + originalHit.X + ' ' + originalHit.Y);
            // //Console.WriteLine("Lasthit: " + lastHit.X + ' ' + lastHit.Y);
            // i tried it at home and now my home is on fire
            // currentDirection = currentDirection == (int)Direction.Up ? (int)Direction.Down : (int)Direction.Up;
            // currentDirection = currentDirection == (int)Direction.Left ? (int)Direction.Right : (int)Direction.Left;


            x = lastHit.X + adjTiles[currentDirection, 0];
            y = lastHit.Y + adjTiles[currentDirection, 1];

            if (CanIShootHere(x, y, map))
            {
                //Console.WriteLine("jo kamo muzes vystrelit na " + x + ' ' + y);
                resultOfShot = map.Shoot(y, x);
                //strilim dokud lod nepotopim jelikoz uz neni kam minout lod musi byt dycky potopena
                if (resultOfShot == Result.Hit)
                {
                    lastHit.X = x;
                    lastHit.Y = y;
                    //Console.WriteLine("#### HIT ####");
                }
                else if (resultOfShot == Result.Miss)
                {
                    if (reverse)
                    {
                        //Console.WriteLine("netrefil ses ale uz se nemuzes otocit");
                        searching = true;
                        reverse = false;
                    }
                    else
                    {
                        reverseDirection();
                        //Console.WriteLine("haha debil netrefil se");
                    }
                }
                else if ((int)resultOfShot > 1)
                {
                    // potopil jsem lod takze skibidi a muzu pokracovat v hledani
                    searching = true;
                    reverse = false;
                    //Console.WriteLine("#### SUNK ####");
                }
            }
            else
            {
                searching = true;
                //Console.WriteLine("nemuzes strilet ani jednim smerem, hledej dal");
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


        private void reverseDirection()
        {
            //Console.WriteLine("reverse direction");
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
    }

    public class GeminiStrategy : IStrategy
    {
        // Matches GameLogic.cs: Destroyer=3 (2), Submarine=4 (3), Cruiser=5 (3), Battleship=6 (4), Carrier=7 (5)
        private static readonly int[] ShipLengths = { 2, 3, 3, 4, 5 };

        private bool[] _shipAlive;
        private int[,] _state;   // 0 = Unknown, 1 = Miss / Confirmed Sunk, 2 = Active Hit
        private int[,] _scores;
        private int _size;
        private int _unresolvedHits;
        private bool _boardInitialized;

        public void Initialize()
        {
            _shipAlive = new bool[ShipLengths.Length];
            for (int i = 0; i < _shipAlive.Length; i++)
                _shipAlive[i] = true;

            _unresolvedHits = 0;
            _boardInitialized = false;
        }

        public void MakeAMove(Map map)
        {
            if (!_boardInitialized || _size != map.Size)
            {
                _size = map.Size;
                _state = new int[_size, _size];
                _scores = new int[_size, _size];
                _boardInitialized = true;
            }

            bool targetMode = _unresolvedHits > 0;
            ComputeProbabilityGrid(targetMode);

            int bestY = -1;
            int bestX = -1;
            int bestScore = -1;

            for (int y = 0; y < _size; y++)
            {
                for (int x = 0; x < _size; x++)
                {
                    if (_state[y, x] == 0 && _scores[y, x] > bestScore)
                    {
                        bestScore = _scores[y, x];
                        bestY = y;
                        bestX = x;
                    }
                }
            }

            // Fallback: if Target Mode produced no valid placement, re-score in Hunt Mode
            if (bestScore <= 0 && targetMode)
            {
                ComputeProbabilityGrid(false);
                bestScore = -1;
                for (int y = 0; y < _size; y++)
                {
                    for (int x = 0; x < _size; x++)
                    {
                        if (_state[y, x] == 0 && _scores[y, x] > bestScore)
                        {
                            bestScore = _scores[y, x];
                            bestY = y;
                            bestX = x;
                        }
                    }
                }
            }

            // Final safety fallback to guarantee a legal shot
            if (bestY == -1)
            {
                for (int y = 0; y < _size && bestY == -1; y++)
                {
                    for (int x = 0; x < _size; x++)
                    {
                        if (_state[y, x] == 0)
                        {
                            bestY = y;
                            bestX = x;
                            break;
                        }
                    }
                }
            }

            Result result = map.Shoot(bestY, bestX);

            if (result == Result.Miss)
            {
                _state[bestY, bestX] = 1;
            }
            else if (result == Result.Hit)
            {
                _state[bestY, bestX] = 2;
                _unresolvedHits++;
            }
            else
            {
                // Sunk a ship: enum values 3..7 map to indices 0..4
                int shipIndex = (int)result - 3;
                _shipAlive[shipIndex] = false;

                _state[bestY, bestX] = 2;
                _unresolvedHits++;
                _unresolvedHits -= ShipLengths[shipIndex];

                // If no unresolved hits remain, every active hit on the board belongs to a sunk ship
                if (_unresolvedHits <= 0)
                {
                    _unresolvedHits = 0;
                    for (int y = 0; y < _size; y++)
                    {
                        for (int x = 0; x < _size; x++)
                        {
                            if (_state[y, x] == 2)
                                _state[y, x] = 1;
                        }
                    }
                }
            }
        }

        private void ComputeProbabilityGrid(bool targetMode)
        {
            for (int y = 0; y < _size; y++)
            {
                for (int x = 0; x < _size; x++)
                    _scores[y, x] = 0;
            }

            for (int s = 0; s < ShipLengths.Length; s++)
            {
                if (!_shipAlive[s])
                    continue;

                int len = ShipLengths[s];
                if (len > _size)
                    continue;

                // Horizontal placements
                for (int y = 0; y < _size; y++)
                {
                    for (int x = 0; x <= _size - len; x++)
                    {
                        int activeHits = 0;
                        bool valid = true;

                        for (int k = 0; k < len; k++)
                        {
                            int cell = _state[y, x + k];
                            if (cell == 1)
                            {
                                valid = false;
                                break;
                            }
                            if (cell == 2)
                                activeHits++;
                        }

                        if (!valid || (targetMode && activeHits == 0))
                            continue;

                        int weight = targetMode ? (activeHits * activeHits) : 1;
                        for (int k = 0; k < len; k++)
                        {
                            if (_state[y, x + k] == 0)
                                _scores[y, x + k] += weight;
                        }
                    }
                }

                // Vertical placements
                for (int x = 0; x < _size; x++)
                {
                    for (int y = 0; y <= _size - len; y++)
                    {
                        int activeHits = 0;
                        bool valid = true;

                        for (int k = 0; k < len; k++)
                        {
                            int cell = _state[y + k, x];
                            if (cell == 1)
                            {
                                valid = false;
                                break;
                            }
                            if (cell == 2)
                                activeHits++;
                        }

                        if (!valid || (targetMode && activeHits == 0))
                            continue;

                        int weight = targetMode ? (activeHits * activeHits) : 1;
                        for (int k = 0; k < len; k++)
                        {
                            if (_state[y + k, x] == 0)
                                _scores[y + k, x] += weight;
                        }
                    }
                }
            }
        }
    }


    /// <summary>
    /// Builds many random fleets that agree with everything learned so far, then shoots the square
    /// that is occupied most often (plus a small bonus for shots whose answer tells us more).
    /// Uses only what Map.Shoot returns. Works for maps up to 11x11.
    /// </summary>
    public class ClaudeStrategy : IStrategy
    {
        private const int Ships = 5;
        // Same order as Map: ship i is reported as Result (i + 3).
        private static readonly int[] Lengths = { 2, 3, 3, 4, 5 };
        private const double InfoWeight = 0.1;
        private const double EnumerateBelow = 5000; // check every fleet once about this few remain

        /// <summary>A set of cells (up to 128), one bit each.</summary>
        private struct Bits
        {
            public ulong Lo, Hi;
            public void Set(int c) { if (c < 64) Lo |= 1UL << c; else Hi |= 1UL << (c - 64); }
            public bool Has(int c) { return ((c < 64 ? Lo >> c : Hi >> (c - 64)) & 1UL) != 0; }
            public bool Empty { get { return (Lo | Hi) == 0; } }
            public bool Overlaps(Bits o) { return ((Lo & o.Lo) | (Hi & o.Hi)) != 0; }
            public Bits Or(Bits o) { return new Bits { Lo = Lo | o.Lo, Hi = Hi | o.Hi }; }
            public Bits Without(Bits o) { return new Bits { Lo = Lo & ~o.Lo, Hi = Hi & ~o.Hi }; }
        }

        private sealed class Placement
        {
            public int Ship;
            public int[] Cells;
            public Bits Mask;
            public double Prior; // how likely Map's generator is to choose this position
        }

        private readonly int _samples;
        private readonly bool _useGeneratorBias;
        private readonly Random _random = new Random(12345);

        // Board tables, rebuilt only if the size changes
        private int _size;
        private List<Placement>[] _all;
        private List<Placement>[] _candidates;
        private List<Placement>[,] _covering; // [ship, cell]

        // What we know about the current game
        private Bits _shot, _miss, _hit;
        private readonly bool[] _sunk = new bool[Ships];
        private readonly int[] _sinkCell = new int[Ships];
        private readonly Bits[] _hitsAtSink = new Bits[Ships];

        // Scratch space for one turn
        private readonly bool[] _used = new bool[Ships];
        private readonly Placement[] _chosen = new Placement[Ships];
        private Placement[][] _options;
        private double[] _occupied;
        private double[,] _sinks;
        private double _total;
        private int _nodes;

        public ClaudeStrategy(int samples = 200, bool useGeneratorBias = true)
        {
            _samples = samples;
            _useGeneratorBias = useGeneratorBias;
        }

        public void Initialize()
        {
            _shot = new Bits();
            _miss = new Bits();
            _hit = new Bits();
            Array.Clear(_sunk, 0, Ships);
        }

        public void MakeAMove(Map map)
        {
            if (map.Size != _size)
                BuildTables(map);

            int cell = ChooseCell();
            Result result = map.Shoot(cell / _size, cell % _size);

            _shot.Set(cell);
            if (result == Result.Miss)
            {
                _miss.Set(cell);
                return;
            }

            _hit.Set(cell);
            if (result != Result.Hit)
            {
                int ship = (int)result - (int)Result.SinkDestroyer;
                _sunk[ship] = true;
                _sinkCell[ship] = cell;
                _hitsAtSink[ship] = _hit; // the whole ship lies within these squares
            }
        }

        private void BuildTables(Map map)
        {
            if (map.Size > 11)
                throw new NotSupportedException("ProbabilityStrategy supports maps up to 11x11.");
            _size = map.Size;
            int cells = _size * _size;
            _all = new List<Placement>[Ships];
            _candidates = new List<Placement>[Ships];
            _covering = new List<Placement>[Ships, cells];
            _occupied = new double[cells];
            _sinks = new double[cells, Ships];
            int most = 0;

            for (int s = 0; s < Ships; s++)
            {
                _all[s] = new List<Placement>();
                _candidates[s] = new List<Placement>();
                for (int c = 0; c < cells; c++)
                    _covering[s, c] = new List<Placement>();

                int length = Lengths[s];
                for (int horizontal = 0; horizontal < 2; horizontal++)
                {
                    int dy = horizontal == 1 ? 0 : 1, dx = horizontal;
                    for (int y = 0; y + dy * (length - 1) < _size; y++)
                    for (int x = 0; x + dx * (length - 1) < _size; x++)
                    {
                        var p = new Placement { Ship = s, Cells = new int[length] };
                        for (int i = 0; i < length; i++)
                        {
                            p.Cells[i] = (y + dy * i) * _size + x + dx * i;
                            p.Mask.Set(p.Cells[i]);
                        }

                        // Map picks an end square, then one of the directions that fit from it.
                        p.Prior = _useGeneratorBias
                            ? 1.0 / Directions(y, x, length) +
                                1.0 / Directions(y + dy * (length - 1), x + dx * (length - 1), length)
                            : 1.0;
                        _all[s].Add(p);
                    }
                }

                most += _all[s].Count;
            }

            _options = new Placement[Ships][];
            for (int d = 0; d < Ships; d++)
                _options[d] = new Placement[most];
        }

        private int Directions(int y, int x, int length)
        {
            int reach = length - 1, count = 0;
            if (y - reach >= 0) count++;
            if (y + reach < _size) count++;
            if (x - reach >= 0) count++;
            if (x + reach < _size) count++;
            return count;
        }

        /// <summary>Keeps only the placements that are still possible for each ship.</summary>
        private void FilterPlacements()
        {
            int cells = _size * _size;
            for (int s = 0; s < Ships; s++)
            {
                _candidates[s].Clear();
                for (int c = 0; c < cells; c++)
                    _covering[s, c].Clear();

                foreach (Placement p in _all[s])
                {
                    bool possible = _sunk[s]
                        ? p.Mask.Without(_hitsAtSink[s]).Empty && p.Mask.Has(_sinkCell[s])
                        : !p.Mask.Overlaps(_miss) && !p.Mask.Without(_hit).Empty; // afloat: some square unhit
                    if (!possible)
                        continue;
                    _candidates[s].Add(p);
                    foreach (int c in p.Cells)
                        _covering[s, c].Add(p);
                }
            }
        }

        /// <summary>
        /// Lists the legal next placements. Every complete fleet is reached by exactly one path:
        /// sunk ships first, then whatever covers the first unexplained hit, then the rest.
        /// </summary>
        private int ListOptions(Bits occupied, Placement[] result)
        {
            int forced = -1, count = 0;
            for (int s = 0; s < Ships; s++)
                if (!_used[s] && _sunk[s])
                {
                    forced = s;
                    break;
                }

            Bits open = _hit.Without(occupied);
            if (forced < 0 && !open.Empty)
            {
                int cell = 0;
                while (!open.Has(cell))
                    cell++;
                for (int s = 0; s < Ships; s++)
                {
                    if (_used[s])
                        continue;
                    foreach (Placement p in _covering[s, cell])
                        if (!p.Mask.Overlaps(occupied))
                            result[count++] = p;
                }
            }
            else
            {
                for (int s = 0; forced < 0; s++)
                    if (!_used[s])
                        forced = s;
                foreach (Placement p in _candidates[forced])
                    if (!p.Mask.Overlaps(occupied))
                        result[count++] = p;
            }

            return count;
        }

        /// <summary>Adds the fleet in _chosen to the statistics.</summary>
        private void Tally(double weight)
        {
            _total += weight;
            for (int s = 0; s < Ships; s++)
            {
                if (_sunk[s])
                    continue;
                int unhit = 0, last = 0;
                foreach (int c in _chosen[s].Cells)
                    if (!_hit.Has(c))
                    {
                        _occupied[c] += weight;
                        unhit++;
                        last = c;
                    }

                if (unhit == 1)
                    _sinks[last, s] += weight;
            }
        }

        private void ClearTally()
        {
            _total = 0;
            Array.Clear(_occupied, 0, _occupied.Length);
            Array.Clear(_sinks, 0, _sinks.Length);
        }

        /// <summary>One random fleet. Returns how many fleets it stands for (0 = dead end).</summary>
        private double Sample()
        {
            var occupied = new Bits();
            double fleets = 1, prior = 1;
            Array.Clear(_used, 0, Ships);
            for (int depth = 0; depth < Ships; depth++)
            {
                int count = ListOptions(occupied, _options[0]);
                if (count == 0)
                    return 0;
                Placement p = _options[0][_random.Next(count)];
                _used[p.Ship] = true;
                _chosen[p.Ship] = p;
                occupied = occupied.Or(p.Mask);
                fleets *= count;
                prior *= p.Prior;
            }

            if (!_hit.Without(occupied).Empty)
                return 0;
            Tally(fleets * prior);
            return fleets;
        }

        /// <summary>Goes through every possible fleet. Returns false if it runs out of budget.</summary>
        private bool Enumerate(int depth, Bits occupied, double prior, int budget)
        {
            if (depth == Ships)
            {
                if (_hit.Without(occupied).Empty)
                    Tally(prior);
                return true;
            }

            if (++_nodes > budget)
                return false;
            int count = ListOptions(occupied, _options[depth]);
            for (int i = 0; i < count; i++)
            {
                Placement p = _options[depth][i];
                _used[p.Ship] = true;
                _chosen[p.Ship] = p;
                bool complete = Enumerate(depth + 1, occupied.Or(p.Mask), prior * p.Prior, budget);
                _used[p.Ship] = false;
                if (!complete)
                    return false;
            }

            return true;
        }

        private void EnumerateAll(int budget, out bool complete)
        {
            ClearTally();
            Array.Clear(_used, 0, Ships);
            _nodes = 0;
            complete = Enumerate(0, new Bits(), 1, budget);
        }

        private void Estimate()
        {
            ClearTally();
            double fleets = 0;
            for (int i = 0; i < _samples; i++)
                fleets += Sample();

            if (fleets / _samples >= EnumerateBelow)
                return;

            bool complete;
            EnumerateAll(100000, out complete);
            if (complete)
                return;

            // Over budget: sample again, or search without a limit if sampling finds nothing.
            ClearTally();
            for (int i = 0; i < _samples; i++)
                Sample();
            if (_total == 0)
                EnumerateAll(int.MaxValue, out complete);
        }

        private int ChooseCell()
        {
            FilterPlacements();
            Estimate();

            int best = -1;
            double bestScore = double.NegativeInfinity;
            for (int c = 0; c < _size * _size; c++)
            {
                if (_shot.Has(c))
                    continue;

                double score = 0;
                if (_total > 0)
                {
                    double hitChance = _occupied[c] / _total, plainHit = hitChance, information = 0;
                    for (int s = 0; s < Ships; s++)
                    {
                        double sinkChance = _sinks[c, s] / _total;
                        information += Entropy(sinkChance);
                        plainHit -= sinkChance;
                    }

                    information += Entropy(1 - hitChance) + Entropy(plainHit);
                    score = hitChance + InfoWeight * information;
                }

                score += _random.NextDouble() * 1e-6; // break ties
                if (score > bestScore)
                {
                    bestScore = score;
                    best = c;
                }
            }

            return best;
        }

        private static double Entropy(double p)
        {
            return p > 1e-12 ? -p * Math.Log(p, 2) : 0;
        }
    }

}
