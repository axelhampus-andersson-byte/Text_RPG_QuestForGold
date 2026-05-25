using System;

class Program
{
    static void Main()
    {
        Game game = new Game();
        game.MainMenu();
    }
}

class Game
{
    private Player player;
    private GameStage stage;
    private Random rng = new Random();
    private bool fledToStore = false;
    private bool tradedWithBounty = false;

    // ================= MAIN MENU =================
    public void MainMenu()
    {
        bool running = true;

        while (running)
        {
            Console.Clear();
            Console.WriteLine("===== THE QÙEST FOR GOLD =====");
            Console.WriteLine("1) Start Game");
            Console.WriteLine("2) Exit");
            Console.Write("> ");

            var key = Console.ReadKey(true).KeyChar;

            if (key == '1')
            {
                StartGame();
            }
            else if (key == '2')
            {
                running = false;
            }
        }
    }

    void StartGame()
    {
        player = new Player();
        stage = GameStage.IntroDialogue;
        PlayGame();
    }

    // ================= GAME LOOP =================
    void PlayGame()
    {
        while (true)
        {
            Console.Clear();

            switch (stage)
            {
                case GameStage.IntroDialogue: IntroDialogue(); break;
                case GameStage.Store: Store(); break;
                case GameStage.NightTown: NightTown(); break;
                case GameStage.CastleGate: CastleGate(); break;
                case GameStage.CastleInterior: CastleInterior(); break;
                case GameStage.KingBattle: KingBattle(); break;
                case GameStage.Epilogue: Epilogue(); return;
            }
        }
    }

    // ================= STORY =================

    void IntroDialogue()
    {
        Console.Clear();
        Console.WriteLine(@"
You are a traveling merchant visiting an ominous town said to hold riches.
You carry an old rusty sword, 5 coins, and the goods that you’ve gathered during your travels in your backpack.

You are about to enter the town. It is surrounded by a thick fog, making it unable to make out its size.
You also spot a lone store behind the town.
");
        Console.WriteLine("1) Enter town");
        Console.WriteLine("2) Go to store");
        Console.WriteLine("3) Exit game");
        var c = ReadChoice('1', '2', '3');

        if (c == '1')
        {
            Console.WriteLine("\nAs you are about to enter the town you notice the fog is getting thicker and darker as it doesn't let in any sunlight. You realize you won’t be able to navigate in the town.");
            PauseAnyKey();
        }
        else if (c == '2') stage = GameStage.Store;
        else Environment.Exit(0);
    }

    void Store()
    {
        // If player fled to the store show a recovery message and skip the introductory dialogue
        if (fledToStore)
        {
            Console.Clear();
            Console.WriteLine("You stumble into the store, wounded and out of breath. The owner tends to your wounds and lets you rest.");
            fledToStore = false;
            PauseAnyKey();
        }
        else
        {
            // When entering the store for the first time
            if (!tradedWithBounty)
            {
                Console.Clear();
                Console.WriteLine(@"
The lone store owner tends his wares as you enter.

""I assume you're here for the town and it's treasures. Spirits roam there during the night when the fog clears up and drop gold when they're slain. However, only silver weapons can harm them."" I'll tell you what, I'll give you a spare silver sword in exchange for some of goods you're carrying.""

You accept the deal and aquire a silver sword.
");
                // Trade: Give the player the silver sword
                player.HasSilverSword = true;
                tradedWithBounty = true;
                PauseAnyKey();
            }
            else
            {
                Console.Clear();
                Console.WriteLine(@"
The lone store owner offers weapon enhancing and health potions.
He lets you rest for a while as he goes back to arranging his wares.
");
                PauseAnyKey();
            }
        }

        // store menu
        bool inStore = true;
        while (inStore)
        {
            // Clear and redraw the store menu each iteration so the menu does not accumulate
            Console.Clear();
            Console.WriteLine("===== STORE MENU =====");
            if (player.HasSilverSword) Console.WriteLine("(You received a silver sword)");
            Console.WriteLine($"\nGold: {player.Gold} | Weapon Level: {player.WeaponLevel} | Potions: {player.Potions}");
            Console.WriteLine("1) Buy Health Potion (10 gold)");
            Console.WriteLine("2) Upgrade Weapon (15 gold)");
            Console.WriteLine("3) Go to town");
            Console.WriteLine("4) Exit game");

            var c = ReadChoice('1', '2', '3', '4');
            switch (c)
            {
                case '1':
                    if (player.Gold >= 10) { player.Gold -= 10; player.Potions++; Console.WriteLine("You bought a health potion."); }
                    else Console.WriteLine("Not enough gold.");
                    PauseAnyKey(); break;
                case '2':
                    int cost = 15; // fixed price for upgrading weapon
                    if (player.Gold >= cost) { player.Gold -= cost; player.WeaponLevel++; Console.WriteLine($"Weapon upgraded to level {player.WeaponLevel}!"); }
                    else Console.WriteLine("Not enough gold.");
                    PauseAnyKey(); break;
                case '3': inStore = false; stage = GameStage.NightTown; break;
                case '4': Environment.Exit(0); return;
            }
        }

        stage = GameStage.NightTown;
    }

    void NightTown()
    {
        Console.Clear();
        Battle(Enemy.SmallSpirit());
        if (stage == GameStage.Store) return;

        Console.WriteLine("\n1) Wander deeper into the town\n2) Go back to the store outside of town\n3) Exit game");
        var c = ReadChoice('1', '2', '3');
        if (c == '1') {
            Battle(Enemy.StrongSpirit());
            if (stage == GameStage.Store) return;
            Battle(Enemy.MagicSpirit());
            if (stage == GameStage.Store) return;
            stage = GameStage.CastleGate; }
        else if (c == '2') stage = GameStage.Store;
        else Environment.Exit(0);
    }

    void CastleGate()
    {
        Console.Clear();
        Console.WriteLine(@"
You reach what appears to be hangbridge and gate surrounded by high stone walls. As you walk closer you can make out a castle.
");
        Console.WriteLine("1) Enter castle\n2) Go back to store\n3) Exit game");
        var c = ReadChoice('1', '2', '3');
        if (c == '1') {
            Battle(Enemy.SoldierSpirit());
            if (stage == GameStage.Store) return;
            Battle(Enemy.RoyalGuardSpirit());
            if (stage == GameStage.Store) return;
            stage = GameStage.CastleInterior; }
        else if (c == '2') stage = GameStage.Store;
        else Environment.Exit(0);
    }

    void CastleInterior()
    {
        Console.Clear();
        Console.WriteLine("You reach the doors to the throne room and encounter the king spirit.");
        stage = GameStage.KingBattle;
    }

    void KingBattle()
    {
        Battle(Enemy.KingSpirit());
        if (stage == GameStage.Store) return;

        stage = GameStage.Epilogue;
    }

    void Epilogue()
    {
        Console.WriteLine("\nThank you for playing!\n1) Return to Menu\n2) Exit");
        var c = ReadChoice('1', '2');
        if (c == '1') stage = GameStage.MainMenu;
        else Environment.Exit(0);
    }

    // ================= COMBAT =================

    void Battle(Enemy enemy)
    {
        while (enemy.Hp > 0 && player.Hp > 0)
        {
            Console.Clear();
            Console.WriteLine($"=== You encountered: {enemy.Name} ===");

            // Player info
            Console.Write("You: [");
            DrawBar(player.Hp, 100, 20);
            Console.WriteLine($"] {player.Hp}/100 HP | Potions: {player.Potions} | Weapon Lv: {player.WeaponLevel} | Gold: {player.Gold}");

            // Enemy info
            Console.Write($"{enemy.Name}: [");
            DrawBar(enemy.Hp, enemy.MaxHp, 20);
            Console.WriteLine($"] {enemy.Hp}/{enemy.MaxHp} HP | DMG: {enemy.MinDmg}-{enemy.MaxDmg}");

            Console.WriteLine("1) Attack 2) Use Potion 3) Flee 4) Exit game");
            var c = ReadChoice('1', '2', '3', '4');

            if (c == '1')
            {
                int dmg = (5 * player.WeaponLevel) + rng.Next(3, 9);
                if (!player.HasSilverSword) dmg = 1;
                enemy.Hp -= dmg;
                Console.WriteLine($"You hit {enemy.Name} for {dmg} damage!");
                PauseAnyKey();
            }
            else if (c == '2')
            {
                if (player.Potions > 0)
                {
                    player.Potions--;
                    int heal = rng.Next(15, 25);
                    player.Hp = Math.Min(100, player.Hp + heal);
                    Console.WriteLine($"You used a potion and healed {heal} HP.");
                }
                else Console.WriteLine("No potions left!");
                PauseAnyKey();
            }
            else if (c == '3') { Console.WriteLine("You flee!"); fledToStore = true; stage = GameStage.Store; PauseAnyKey(); return; }
            else if (c == '4') { Environment.Exit(0); }

            if (enemy.Hp <= 0) break;

            int edmg = rng.Next(enemy.MinDmg, enemy.MaxDmg + 1);
            player.Hp -= edmg;
            Console.WriteLine($"{enemy.Name} hits you for {edmg} damage!");
            if (player.Hp <= 0) break;
            PauseAnyKey();
        }

        if (player.Hp <= 0)
        {
            Console.WriteLine("You have been defeated… The spirits claim your soul.");
            PauseAnyKey();
            Environment.Exit(0);
        }

        Console.WriteLine($"You defeated {enemy.Name}! +{enemy.DropGold} gold");
        player.Gold += enemy.DropGold;
        PauseAnyKey();
    }

    void DrawBar(int current, int max, int length)
    {
        int filled = (int)((double)current / max * length);
        for (int i = 0; i < filled; i++) Console.Write("#");
        for (int i = filled; i < length; i++) Console.Write("-");
    }

    void PauseAnyKey() { Console.WriteLine("(Press any key to continue)"); Console.ReadKey(true); }
    char ReadChoice(params char[] valid) { while (true) { var k = Console.ReadKey(true).KeyChar; if (Array.Exists(valid, v => v == k)) return k; } }
}

// ================= DATA =================

enum GameStage
{
    MainMenu,       // special state for returning to menu
    IntroDialogue,
    Store,
    NightTown,
    CastleGate,
    CastleInterior,
    KingBattle,
    Epilogue
}

class Player { public int Hp = 100; public int Gold = 5; public int Potions = 0; public int WeaponLevel = 1; public bool HasSilverSword = false; }

class Enemy
{
    public string Name; public int Hp; public int MaxHp; public int MinDmg; public int MaxDmg; public int DropGold;

    public static Enemy SmallSpirit() => new Enemy { Name = "Small Spirit", Hp = 20, MaxHp = 20, MinDmg = 1, MaxDmg = 5, DropGold = 5 };
    public static Enemy StrongSpirit() => new Enemy { Name = "Strong Spirit", Hp = 35, MaxHp = 35, MinDmg = 3, MaxDmg = 8, DropGold = 10 };
    public static Enemy MagicSpirit() => new Enemy { Name = "Magical Spirit", Hp = 28, MaxHp = 28, MinDmg = 2, MaxDmg = 10, DropGold = 12 };
    public static Enemy SoldierSpirit() => new Enemy { Name = "Soldier Spirit", Hp = 40, MaxHp = 40, MinDmg = 4, MaxDmg = 9, DropGold = 15 };
    public static Enemy RoyalGuardSpirit() => new Enemy { Name = "Royal Guard Spirit", Hp = 55, MaxHp = 55, MinDmg = 6, MaxDmg = 11, DropGold = 20 };
    public static Enemy KingSpirit() => new Enemy { Name = "King Spirit", Hp = 85, MaxHp = 85, MinDmg = 8, MaxDmg = 14, DropGold = 50 };
}
