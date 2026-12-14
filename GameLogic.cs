using System;
using System.Collections.Generic;


namespace ProgramovaciUloha
{
    public enum Direction
    {
        Up = 1,
        Down = 2,
        Right = 3,
        Left = 4
    }

    /// <summary>
    /// Types of tiles that a strategy can use. Unknown can be either empty, or any of the ships.
    /// </summary>
    public enum Tile
    {
        Unknown = 0,
        Miss = 1,
        Hit = 2
    }

    /// <summary>
    /// All the possible results from firing at a tile. Starting at 3 and higher are all the ships you might be sinking.
    /// </summary>
    public enum Result
    {
        Miss = 0,
        Hit = 1,
        SinkDestroyer = 3,
        SinkSubmarine = 4,
        SinkCruiser = 5,
        SinkBattleship = 6,
        SinkCarrier = 7
    }

    public class Player
    {
        private IStrategy _strategy;
        private Map _map;

        public Player()
        {
        }

        public Player(IStrategy s)
        {
            _strategy = s;
        }

        public void ChangeStrategy(IStrategy s)
        {
            _strategy = s;
        }

        private void InitNewGame(Map m)
        {
            _map = m;
            _strategy.Initialize();
        }

        private void Play()
        {
            int c = _map.ShotCounter;
            _map.NextTurn();
            _strategy.MakeAMove(_map);
            if (c == _map.ShotCounter)
                throw new Exception("You didn't shoot in this round!");
        }

        /// <summary>
        /// Has the player run some N number of games with it's current strategy.
        /// </summary>
        /// <param name="numberOfGames">How many games to simulate</param>
        /// <param name="gameLogAmount">How many games do you want to print BEFORE/AFTER states to the console</param>
        /// <param name="mapSize">How big should the played map be</param>
        /// <returns></returns>
        public float TestStrategy(int numberOfGames, int gameLogAmount, int mapSize)
        {
            if (_strategy.GetType() == typeof(ExampleStrategy))
            {
                _strategy.MakeAMove(new Map(0, mapSize));
                return float.NaN;
            }

            int moveCounter = 0;

            for (int i = 0; i < numberOfGames; i++)
            {
                Map m = new Map(i, mapSize);

                InitNewGame(m);

                do
                {
                    Play();
                } while (!m.Finished);

                moveCounter += m.ShotCounter;

                if (i < gameLogAmount)
                {
                    Console.WriteLine(new Map(i, mapSize));
                    Console.WriteLine("      /\\-Before/After-\\/");
                    Console.WriteLine(m);
                    Console.WriteLine();
                    Console.WriteLine();
                }
            }

            return (float)moveCounter / numberOfGames;
        }
    }

    /// <summary>
    /// In case you need to represent a 2D position more comfortably with one variable.
    /// </summary>
    public class Pos
    {
        public int X, Y;

        public Pos()
        {
            X = 0;
            Y = 0;
        }

        public Pos(int iy, int ix)
        {
            X = ix;
            Y = iy;
        }
    }

    /// <summary>
    /// The map class represents a single game instance.
    /// </summary>
    public class Map
    {
        private enum TileData
        {
            Empty = 0,
            Miss = 1,
            Hit = 2,
            Destroyer = 3,
            Submarine = 4,
            Cruiser = 5,
            Battleship = 6,
            Carrier = 7,
            Unknown = 8
        }

        private readonly Pos _lastShot = new Pos(0, 0);

        private readonly int[] _shipLengths = { 2, 3, 3, 4, 5 };

        private readonly TileData[,] _data;

        public int Size { get; }

        public int ShotCounter = 0;

        private bool _ready = true;

        /// <summary>
        /// Returns true if there are no more ships left to destroy
        /// </summary>
        public bool Finished
        {
            get
            {
                for (int y = 0; y < Size; y++)
                {
                    for (int x = 0; x < Size; x++)
                    {
                        if ((int)_data[y, x] > 2)
                            return false;
                    }
                }

                return true;
            }
        }

        /// <summary>
        /// Checks if the Y,X position is within the map.
        /// </summary>
        /// <param name="y"></param>
        /// <param name="x"></param>
        /// <returns>Returns true if the input is on the map. Returns false if it isn't.</returns>
        public bool WithinBounds(int y, int x)
        {
            return (y >= 0 && y < Size && x >= 0 && x < Size);
        }

        /// <summary>
        /// Checks if the ship will fit on this map without collision with other ships. This method is private because it considers true map data.
        /// </summary>
        /// <param name="x">X position on the map of the leftest/lowest ship point</param>
        /// <param name="y">Y position on the map of the leftest/lowest ship point</param>
        /// <param name="l">Length of the ship</param>
        /// <param name="dir"> Direction of the ship</param>
        /// <returns></returns>
        private bool CheckAvailability(int y, int x, int l, Direction dir)
        {
            for (int i = 0; i < l; i++)
            {
                int diy = dir == Direction.Up ? -i : (dir == Direction.Down ? i : 0);
                int dix = dir == Direction.Right ? i : (dir == Direction.Left ? -i : 0);
                if (!WithinBounds(y + diy, x + dix) || _data[y + diy, x + dix] != TileData.Empty)
                    return false;
            }

            return true;
        }

        /// <summary>
        /// Checks if the ship will fit on Y,X tile given what the player knows about hits and misses. This method is public because it doesn't consider true map data.
        /// </summary>
        /// <param name="x">X position on the map of the leftest/lowest ship point</param>
        /// <param name="y">Y position on the map of the leftest/lowest ship point</param>
        /// <param name="l">Length of the ship</param>
        /// <param name="dir"> Direction of the ship</param>
        /// <returns></returns>
        public bool CheckForAvailability(int y, int x, int l, Direction dir)
        {
            for (int i = 0; i < l; i++)
            {
                int diy = dir == Direction.Up ? -i : (dir == Direction.Down ? i : 0);
                int dix = dir == Direction.Right ? i : (dir == Direction.Left ? -i : 0);
                if (!WithinBounds(y + diy, x + dix) || _data[y + diy, x + dix] == TileData.Hit ||
                    _data[y + diy, x + dix] == TileData.Miss)
                    return false;
            }

            return true;
        }

        /// <summary>
        /// Returns an instance of a map with random ships based on the INT seed
        /// </summary>
        public Map(int seed, int iSize)
        {
            Size = iSize;
            Random r = new Random(seed);
            _data = new TileData[Size, Size];
            _ready = true;
            //init empty map
            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Size; x++)
                {
                    _data[y, x] = TileData.Empty;
                }
            }

            //for each of the 5 ships
            for (int i = 0; i < 5; i++)
            {
                int x, y;
                int l = _shipLengths[i]; // length of this ship
                List<Direction> availableDirections = new List<Direction>();

                do
                {
                    // pick random positions untill it can fit in at least one direction
                    x = r.Next(0, Size);
                    y = r.Next(0, Size);
                    availableDirections.Clear();

                    for (int d = 1; d < 5; d++)
                    {
                        if (CheckAvailability(y, x, l, (Direction)d))
                            availableDirections.Add((Direction)d);
                    }
                } while (availableDirections.Count == 0);

                //pick random direction
                Direction selectedDirection = availableDirections[r.Next(0, availableDirections.Count)];

                //write the indexed ship to the map with the randomly selected direction
                for (int s = 0; s < l; s++)
                {
                    //Don't try this at home.
                    _data[y + (selectedDirection == Direction.Up ? -s : (selectedDirection == Direction.Down ? s : 0)),
                        x + (selectedDirection == Direction.Right
                            ? s
                            : (selectedDirection == Direction.Left ? -s : 0))] = (TileData)(i + 3);
                }
            }
        }


        public override string ToString()
        {
            string s = "";
            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Size; x++)
                {
                    switch (_data[y, x])
                    {
                        case TileData.Empty:
                            s += "[ ]";
                            break;
                        case TileData.Hit:
                            s += _lastShot.X == x && _lastShot.Y == y ? ">X<" : "[x]";
                            break;
                        case TileData.Miss:
                            s += _lastShot.X == x && _lastShot.Y == y ? ">O<" : "[o]";
                            break;
                        default:
                            s += $"[{(int)_data[y, x]}]"; //writes out the ships ENUM number to identify it
                            break;
                    }
                }

                if (y != Size - 1)
                    s += '\n';
            }

            return s;
        }

        /// <summary>
        /// Make sure you only shoot once per turn.
        /// </summary>
        public void NextTurn()
        {
            _ready = true;
        }

        /// <summary>
        /// Shoots at the Y, X position and returns what is on that tile. Throws exceptions if you are trying to shoot outside the map, or shooting twice in one round, or if your strategy is shooting waay to much.
        /// </summary>
        /// <param name="y"></param>
        /// <param name="x"></param>
        /// <returns>Returns Result.miss if you missed. Result.hit if you hit. Returns a ship type if you sink as hip.</returns>
        public Result Shoot(int y, int x)
        {
            if (!WithinBounds(y, x))
                throw new Exception("You are trying to shoot something outside the map!");

            if (!_ready)
                throw new Exception("You are trying to shoot twice in the same round!");

            ShotCounter++;

            if (ShotCounter > Size * Size * 30)
                throw new Exception("You have tried way too many times.");
            _ready = false;

            _lastShot.Y = y;
            _lastShot.X = x;

            switch (_data[y, x])
            {
                case TileData.Miss:
                case TileData.Empty:
                    _data[y, x] = TileData.Miss;
                    return Result.Miss;

                case TileData.Hit:
                    return Result.Hit;
                default:
                    Result res;
                    int hitShipIndex = (int)_data[y, x] - 3;

                    _shipLengths[hitShipIndex]--;
                    if (_shipLengths[hitShipIndex] == 0)
                    {
                        _shipLengths[hitShipIndex]--;
                        res = (Result)_data[y, x];
                    }
                    else
                    {
                        res = Result.Hit;
                    }

                    _data[y, x] = TileData.Hit;
                    return res;
            }
        }

        /// <summary>
        /// Tells the player what is on Y,X position. Doesn't give away anything about the player shouldn't know.
        /// </summary>
        /// <param name="y"></param>
        /// <param name="x"></param>
        /// <returns>Returns Tile.miss if the player already missed on this tile, Tile.hit if the player already hit on this tile and Tile.unknown in all other cases.</returns>
        public Tile Look(int y, int x)
        {
            TileData t = _data[y, x];
            if ((int)t == 1 || (int)t == 2)
                return (Tile)(int)_data[y, x];
            else
                return Tile.Unknown;
        }
    }
}
