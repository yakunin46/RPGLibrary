using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Security.Policy;
using System.Text;
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace RPGLibrary
{
    /// <summary>
    /// Игровой движок
    /// </summary>
    public static class RPGEngine
    {
        /// <summary>
        /// Экземпляр карты
        /// </summary>
        private static Map map = new Map(new int [2, 2]);

        /// <summary>
        /// Экземпляр игрока
        /// </summary>
        private static Player player = new Player(1, 1);

        /// <summary>
        /// Меняет карту
        /// </summary>
        /// <param name="map">Карта</param>
        public static void SetMap(Map map)
        {
            RPGEngine.map = map;
        }

        /// <summary>
        /// Устанавливает позицию игрока на карте
        /// </summary>
        /// <param name="x">Положение игрока по оси X</param>
        /// <param name="y">Положение игрока по оси Y</param>
        public static void SetPlayer(int x, int y, int atlasNumber)
        {
            player.x = x;
            player.y = y;
            player.atlasNumber = atlasNumber;
            player.sprite = new Sprite(atlasNumber, x, y);
        }

        /// <summary>
        /// Меняет позицию игрока на карте
        /// </summary>
        /// <param name="x">Новое положение игрока по оси X</param>
        /// <param name="y">Новое положение игрока по оси Y</param>
        private static void MovePlayer(int x, int y)
        {
            player.x = x;
            player.y = y;

            player.sprite.grid_x = x;
            player.sprite.grid_y = y;
        }

        /// <summary>
        /// Проверяет нажатую клавишу
        /// </summary>
        /// <param name="inputKey">Информация о нажатой клавише</param>
        private static void CheckKey(ConsoleKeyInfo inputKey)
        {
            if (inputKey.KeyChar == '1' && player.x > 1)
                MovePlayer(player.x - 1, player.y);

            if (inputKey.KeyChar == '2' && player.x < map.width - 2)
                MovePlayer(player.x + 1, player.y);

            if (inputKey.KeyChar == '3' && player.y > 1)
                MovePlayer(player.x, player.y - 1);

            if (inputKey.KeyChar == '4' && player.y < map.height - 2)
                MovePlayer(player.x, player.y + 1);
        }

        private static void CheckKey(Keys KeyCode)
        {
            if (KeyCode == Keys.A && player.x > 1)
                MovePlayer(player.x - 1, player.y);

            if (KeyCode == Keys.D && player.x < map.width - 2)
                MovePlayer(player.x + 1, player.y);

            if (KeyCode == Keys.W && player.y > 1)
                MovePlayer(player.x, player.y - 1);

            if (KeyCode == Keys.S && player.y < map.height - 2)
                MovePlayer(player.x, player.y + 1);
        }

        /// <summary>
        /// Обрабатывает столкновение игрока с другими объектами или врагами
        /// </summary>
        private static void ProcessCollisions()
        {
            Item? item = map.GetItem(player.x, player.y);
            if (item != null)
            {
                player.AddItem(item);
                map.listOfItems.Remove(item);
            }

            Enemy? enemy = map.GetEnemy(player.x, player.y);
            if (enemy != null)
            {
                enemy.Attack(player.attack);
                if (enemy.hp <= 0)
                    map.listOfEnemies.Remove(enemy);
            }
        }

        /// <summary>
        /// Обработчик события: window.KeyDown (нажатие клавиши)
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="e">Аргументы события</param>
        private static void KeyDown(object sender, KeyEventArgs e)
        {
            CheckKey(e.KeyCode);
            ProcessCollisions(); 
            RenderFrame();
        }

        /// <summary>
        /// Готовит кадр и запускает его отрисовку на экране
        /// </summary>
        private static void RenderFrame()
        {
            Graphics.ClearSprites();

            foreach (Enemy enemy in map.listOfEnemies)
                Graphics.AddSprite(enemy.sprite);

            foreach (Item item in map.listOfItems)
                Graphics.AddSprite(item.sprite);

            Graphics.AddSprite(player.sprite);

            Graphics.Update();
        }


        /// <summary>
        /// Запускает игру
        /// </summary>
        public static void Run()
        {
            int window_width = ImageAtlas.tile_w * map.width;
            int window_height = ImageAtlas.tile_h * map.height;

            Graphics.Initialize(window_width, window_height);
            Graphics.SetScreen(map.grid);
            Graphics.window.KeyDown += KeyDown!;
            RenderFrame();
            Graphics.Run();

            //ConsoleKeyInfo inputKey;
            //Console.Clear();
            //Console.CursorVisible = false;

            //while (true)
            //{
            //    Console.SetCursorPosition(0, 0);
            //    map.Show();

            //    Console.SetCursorPosition(2 * player.x, player.y);
            //    Console.Write(Atlas.Get(player.atlasNumber));

            //    ProcessCollisions();

            //    Console.SetCursorPosition(0, map.height);
            //    Console.Write("1.Влево\n2.Вправо\n3.Вверх\n4.Вниз\n>\n");
            //    player.PrintInventory();

            //    Console.SetCursorPosition(1, map.height + 4);
            //    inputKey = Console.ReadKey();
            //    CheckKey(inputKey);
            //}
        }
    }
}