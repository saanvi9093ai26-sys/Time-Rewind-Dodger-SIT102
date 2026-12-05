using System;
using System.Collections.Generic;
using System.IO;
using SplashKitSDK;

public enum GameState { Menu, Playing, GameOver }


public class Obstacle
{
    public double X, Y, Speed;
    public const int Size = 30;

    public Obstacle(double x, double y, double speed)
    {
        X = x; Y = y; Speed = speed;
    }

    public void Update() { Y += Speed; }

    public void Draw() { SplashKit.FillRectangle(Color.Red, X, Y, Size, Size); }

    public Obstacle Clone() { return new Obstacle(X, Y, Speed); }
}


public class Snapshot
{
    public double PlayerX;
    public List<Obstacle> Obstacles;
    public int Score;
    public int SpawnTimer;

    public Snapshot(double playerX, List<Obstacle> obstacles, int score, int spawnTimer)
    {
        PlayerX = playerX;
        Obstacles = new List<Obstacle>();
        foreach (Obstacle o in obstacles) Obstacles.Add(o.Clone()); // deep copy, warna sab same reference hoga
        Score = score;
        SpawnTimer = spawnTimer;
    }
}

public class Game
{
    const int Width = 800, Height = 600;
    const int PlayerW = 40, PlayerH = 40;
    const int MaxHistory = 180;      // 3 seconds @ 60 FPS
    const double MaxEnergy = 180;
    const string ScoreFile = "highscore.txt";

    GameState _state = GameState.Menu;
    double _playerX;
    List<Obstacle> _obstacles = new List<Obstacle>();
    LinkedList<Snapshot> _history = new LinkedList<Snapshot>();
    int _score, _highScore, _spawnTimer, _rewoundSinceHit;
    double _energy;

    public Game() { _highScore = LoadHighScore(); }

    // ---------- File I/O ----------
    int LoadHighScore()
    {
        try
        {
            if (File.Exists(ScoreFile))
            {
                using (StreamReader r = new StreamReader(ScoreFile))
                    return int.Parse(r.ReadLine());
            }
        }
        catch (Exception) { /* corrupt file -> 0 se start */ }
        return 0;
    }

    void SaveHighScore()
    {
        using (StreamWriter w = new StreamWriter(ScoreFile))
            w.WriteLine(_highScore);
    }

    // ---------- Setup ----------
    void StartNewGame()
    {
        _playerX = Width / 2.0;
        _obstacles.Clear();
        _history.Clear();
        _score = 0;
        _spawnTimer = 0;
        _energy = MaxEnergy;
        _rewoundSinceHit = 0;
        _state = GameState.Playing;
    }

    // ---------- Rewind core ----------
    void SaveSnapshot()
    {
        _history.AddLast(new Snapshot(_playerX, _obstacles, _score, _spawnTimer));
        if (_history.Count > MaxHistory) _history.RemoveFirst(); 
    }

    
    bool RewindOneFrame()
    {
        if (_history.Count == 0 || _energy < 1) return false;

        Snapshot s = _history.Last.Value;
        _history.RemoveLast();

        _playerX = s.PlayerX;
        _obstacles = s.Obstacles;  
        _score = s.Score;
        _spawnTimer = s.SpawnTimer;
        _energy -= 1;
        return true;
    }

    // ---------- Game logic ----------
    bool IsHit()
    {
        foreach (Obstacle o in _obstacles)
        {
            bool overlapX = o.X < _playerX + PlayerW && o.X + Obstacle.Size > _playerX;
            bool overlapY = o.Y < Height - 20 && o.Y + Obstacle.Size > Height - 20 - PlayerH;
            if (overlapX && overlapY) return true;
        }
        return false;
    }

    void UpdatePlaying()
    {
        
        if (SplashKit.KeyDown(KeyCode.RKey) && RewindOneFrame()) return;

        // Movement
        if (SplashKit.KeyDown(KeyCode.LeftKey) || SplashKit.KeyDown(KeyCode.AKey)) _playerX -= 6;
        if (SplashKit.KeyDown(KeyCode.RightKey) || SplashKit.KeyDown(KeyCode.DKey)) _playerX += 6;
        _playerX = Math.Max(0, Math.Min(Width - PlayerW, _playerX));

        // Spawn 
        _spawnTimer++;
        int interval = Math.Max(15, 40 - _score / 300);
        if (_spawnTimer >= interval)
        {
            _spawnTimer = 0;
            _obstacles.Add(new Obstacle(SplashKit.Rnd(Width - Obstacle.Size), -Obstacle.Size, 3 + SplashKit.Rnd(4)));
        }

        foreach (Obstacle o in _obstacles) o.Update();
        _obstacles.RemoveAll(o => o.Y > Height);

        _score++;
        _energy = Math.Min(MaxEnergy, _energy + 0.1); // slow recharge

        SaveSnapshot();

        if (IsHit())
        {
            _state = GameState.GameOver;
            _rewoundSinceHit = 0;
            if (_score > _highScore) { _highScore = _score; SaveHighScore(); }
        }
    }

    void UpdateGameOver()
    {
        
        if (SplashKit.KeyDown(KeyCode.RKey) && RewindOneFrame())
        {
            _rewoundSinceHit++;
            if (_rewoundSinceHit >= 60 && !IsHit()) _state = GameState.Playing; 
        }
        else if (SplashKit.KeyTyped(KeyCode.SpaceKey))
        {
            _state = GameState.Menu;
        }
    }

    // ---------- Drawing ----------
    void DrawPlaying()
    {
        foreach (Obstacle o in _obstacles) o.Draw();
        SplashKit.FillRectangle(Color.Green, _playerX, Height - 20 - PlayerH, PlayerW, PlayerH);

        SplashKit.DrawText("Score: " + _score, Color.Black, 10, 10);
        SplashKit.DrawText("High: " + _highScore, Color.Black, 10, 30);

        // Energy bar
        SplashKit.DrawRectangle(Color.Black, 10, 55, 200, 16);
        SplashKit.FillRectangle(Color.Blue, 10, 55, 200 * (_energy / MaxEnergy), 16);
        SplashKit.DrawText("Rewind energy (hold R)", Color.Black, 10, 75);
    }

    void Draw()
    {
        SplashKit.ClearScreen(Color.White);
        switch (_state)
        {
            case GameState.Menu:
                SplashKit.DrawText("TIME-REWIND DODGER", Color.Black, 300, 200);
                SplashKit.DrawText("Arrows / A D to move, hold R to rewind time", Color.Black, 240, 240);
                SplashKit.DrawText("Press SPACE to start", Color.Black, 320, 280);
                SplashKit.DrawText("High score: " + _highScore, Color.Black, 335, 320);
                break;
            case GameState.Playing:
                DrawPlaying();
                break;
            case GameState.GameOver:
                DrawPlaying();
                SplashKit.DrawText("HIT! Hold R to rewind, or SPACE for menu", Color.Red, 240, 250);
                break;
        }
        SplashKit.RefreshScreen(60);
    }

    // ---------- Main loop ----------
    public void Run()
    {
        Window window = new Window("Time-Rewind Dodger", Width, Height);
        while (!window.CloseRequested)
        {
            SplashKit.ProcessEvents();

            switch (_state)
            {
                case GameState.Menu:
                    if (SplashKit.KeyTyped(KeyCode.SpaceKey)) StartNewGame();
                    break;
                case GameState.Playing:
                    UpdatePlaying();
                    break;
                case GameState.GameOver:
                    UpdateGameOver();
                    break;
            }
            Draw();
        }
        window.Close();
    }
}

public class Program
{
    public static void Main()
    {
        new Game().Run();
    }
}
