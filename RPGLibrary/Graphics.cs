using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Security.Policy;
using System.Text;
using System.Windows.Forms;
using System.Drawing;

namespace RPGLibrary
{
    /// <summary>
    /// Графика
    /// </summary>
    public static class Graphics
    {
        /// <summary>
        /// Матрица экрана
        /// </summary>
        private static int[,] matrix = null!;

        /// <summary>
        /// Список спрайтов (изображения самостоятельных объектов)
        /// </summary>
        private static List<Sprite> listOfSprites = new List<Sprite>();

        /// <summary>
        /// Форма
        /// </summary>
        public static GameForm window = null!;

        /// <summary>
        /// Инициализация графики (создание окна)
        /// </summary>
        public static void Initialize(int width, int height)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            window = new GameForm
            {
                ClientSize = new Size(width, height),
                StartPosition = FormStartPosition.CenterScreen
            };
            window.Paint += Paint!;
        }

        /// <summary>
        /// Устанавливает матрицу экрана
        /// </summary>
        /// <param name="matrix">Матрица экрана</param>
        public static void SetScreen(int[,] matrix)
        {
            Graphics.matrix = matrix;
        }

        /// <summary>
        /// Рисует заданный тайл из ImageAtlas на холсте формы в указанных координатах
        /// </summary>
        /// <param name="g">Объект отрисовки</param>
        /// <param name="atlasNumber">Номер тайла в ImageAtlas</param>
        /// <param name="tile_w">Ширина тайла</param>
        /// <param name="tile_h">Высота тайла</param>
        /// <param name="grid_x">Коородината x холста формы</param>
        /// <param name="grid_y">Коородината y холста формы</param>
        private static void DrawTile(System.Drawing.Graphics g, int atlasNumber,
             int grid_x, int grid_y)
        {
            int tile_w = ImageAtlas.tile_w;
            int tile_h = ImageAtlas.tile_h;

            ImageAtlas.Get(atlasNumber, out int tile_x, out int tile_y);
            Rectangle src = new Rectangle(tile_x, tile_y, tile_w, tile_h); // откуда берем
            Rectangle dest = new Rectangle(grid_x * tile_w, grid_y * tile_h, tile_w, tile_h); // куда рисуем

            g.DrawImage(ImageAtlas.Image, dest, src, GraphicsUnit.Pixel);
        }

        /// <summary>
        /// Обработчик события: window.Paint (отрисовка матрицы экрана)
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="e">Аргументы события</param>
        private static void Paint(object sender, PaintEventArgs e)
        {
            for (int i = 0; i < matrix.GetLength(0); i++)
                for (int j = 0; j < matrix.GetLength(1); j++)
                    DrawTile(e.Graphics, matrix[i, j], j, i);

            foreach (Sprite sprite in listOfSprites)
                DrawTile(e.Graphics, sprite.atlasNumber, sprite.grid_x, sprite.grid_y);
        }

        /// <summary>
        /// Добавляет спрайт в список
        /// </summary>
        /// <param name="sprite"></param>
        public static void AddSprite(Sprite sprite)
        {
            listOfSprites.Add(sprite);
        }

        /// <summary>
        /// Очищает список со спрайтами
        /// </summary>
        public static void ClearSprites()
        {
            listOfSprites.Clear();
        }

        /// <summary>
        /// Обновляет изображение в окне. Рисует новую сетку ячеек поверх старой.
        /// </summary>
        public static void Update()
        {
            window.Refresh();
        }

        /// <summary>
        /// Запускает цикл обработки событий
        /// </summary>
        public static void Run()
        {
            Application.Run(window);
        }
    }

    /// <summary>
    /// Класс формы с подключенной двойной буфферизацией
    /// </summary>
    public class GameForm : Form
    {
        public GameForm()
        {
            DoubleBuffered = true;
        }
    }
}
