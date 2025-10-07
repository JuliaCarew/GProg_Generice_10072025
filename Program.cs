using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region value swap

            //int toadStars = 3;
            //int peachStars = 2;
            //int marioStars = 4;
            //int yoshiStars = 0;
            //string toadName = "Toad";
            //string peachName = "Peach";

            //Console.WriteLine($"Toad stars: { toadStars}");
            //Console.WriteLine($"Peach stars: {peachStars}");
            //Console.WriteLine("swapping values...");

            //Utilities.Swap<int>(ref toadStars, ref peachStars);

            //Console.WriteLine($"New Toad stars: {toadStars}");
            //Console.WriteLine($"New Peach stars: {peachStars}");


            //Console.WriteLine($"Toad name: {toadName}");
            //Console.WriteLine($"Peach name: {peachName}");
            //Console.WriteLine("swapping values...");
            
            //Utilities.Swap<string>(ref toadName, ref peachName);
            
            //Console.WriteLine($"New Toad name: {toadName}");
            //Console.WriteLine($"New Peach name: {peachName}");
            #endregion

            // REWARD BOX
            RewardBox<Item> rewardBox = new RewardBox<Item>();
            rewardBox.AddRewardToBox(new StarReward(1));
            rewardBox.AddRewardToBox(new Mushroom(1));

            // DICE
            Dice dice = new Dice(6);
            rewardBox.AddRewardToBox(dice);

            // QUESTION BLOCK
            QuestionBlock qBlock = new QuestionBlock();
            rewardBox.AddRewardToBox(qBlock);

            // PLAYER
            Player player = new Player("player", 0, 0, 1);
            //player.GetItem(dice); // give dice to player
            dice.Reward(player); // reward dice to player
            //player.UseItem(dice);

            qBlock.Reward(player); // reward question block to player
            player.UseItem(qBlock);

            Console.ReadKey();
        }
    }

    internal class Utilities 
    { 
        public static void Swap<Thing>(ref Thing value1, ref Thing value2)
        {
            Thing temp = value1;
            value1 = value2;
            value2 = temp;
        }
    }

    // reward boxes -> mystery box
    // can store elements of a specific type
    // i.e. can store items, stars with diff amounts, etc.
    internal class RewardableContainer<T> where T : IRewardable // wrapper for allowing multiple types in the same reward box
    {
        // holds IRewardable
        // call Reward method on each
    }

    internal class RewardBox<T> where T: IRewardable
    {
        List<T> boxContents = new List<T>();
        Random random = new Random();

        public void AddRewardToBox(T rewardToAdd)
        {
            boxContents.Add(rewardToAdd);
            Console.WriteLine($"Added {rewardToAdd} to reward box!");
        }

        public T GetReward()
        {
            int r = random.Next(0, boxContents.Count);

            T reward = boxContents[r];

            boxContents.RemoveAt(r);

            return reward;
        }
    }

    #region reward items

    internal class StarReward : Item
    {
        int _amount;

        public StarReward(int amount)
        {
            _amount = amount;
        }

    }

    internal class Mushroom : Item
    {
        int _powerLevel;

        public Mushroom(int powerLevel)
        {
            _powerLevel = powerLevel;
        }

        public override void Use()
        {
            // change player's size to 2
        }
    }

    internal class Dice : Item
    {
        int _rollResult;
        int _faces;
        Random random = new Random();

        public Dice(int faces)
        {
            _faces = faces;
        }

        public override void Use()
        {
            Roll();
        }

        int Roll()
        {
            _rollResult = random.Next(1, _faces);
            Console.WriteLine($"\n Dice rolled: {_rollResult}");

            return _rollResult;
        }
    }

    internal class QuestionBlock : Item
    {
        int _possibilities = 3;
        Random random = new Random();

        public override void Use()
        {
            // damage target
            int hitBlock = random.Next(1, _possibilities);

            if(hitBlock == 1) { Console.WriteLine("\n QuestionBlock: Nothing Happened!");  }

            else if (hitBlock == 2) 
            {
                // give player a reward box 
                RewardBox<Item> newRewardBox = new RewardBox<Item>();

                Console.WriteLine("\n QuestionBlock: You got a reward box!"); 
            }
            else if(hitBlock == 3)
            {
                int coins = Player._coinCount;

                coins = coins + 10;

                Console.WriteLine($"\n QuestionBlock: You got coins! Coin count {coins}");
            }

        }
    }

    #endregion

    #region interfaces
    interface IRewardable // anything that can be a reward
    {
        void Reward(Player playerToReward);
    }

    interface IUsable 
    {
        void Use();
    }
    #endregion

    // PLAYER
    internal class Player 
    {
        string _playerName;
        int _starCount;
        public static int _coinCount;
        int _size;

        List<Item> inventory = new List<Item>();

        public Player(string name, int stars, int coins, int size)
        {
            _playerName = name;
            _starCount = stars;
            _coinCount = coins;
            _size = size;
        }

        public void GetItem(Item itemToGet)
        {
            inventory.Add(itemToGet);
            Console.WriteLine($"\n Player added: {itemToGet} to inventory");

            PrintInventory();
        }

        public void UseItem(Item itemToUse)
        {
            itemToUse.Use();
            inventory.Remove(itemToUse);
            Console.WriteLine($"\n Player removed: {itemToUse} from inventory");

            PrintInventory();
        }

        void PrintInventory()
        {
            foreach(var item in inventory)
            {
                Console.Write("Inventory: ");
                Console.Write($"{item}, ");
            }
        }
    }

    internal class Item : IRewardable,IUsable
    {
        public virtual void Reward(Player playerToReward)
        {
            playerToReward.GetItem(this);

        }

        public virtual void Use() // Player playerToUse
        {
            Console.WriteLine($"\n Item used: Base");
        }
    }
}
