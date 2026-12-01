using System;
using System.Collections.Generic;
using System.Security.Policy;
using System.Text;

namespace RPGLibrary
{
    /// <summary>
    /// Хранит изображения тайлов.
    /// </summary>
    public static class ImageAtlas
    {
        public static Image Image = null!;
        public static int count_rows;
        public static int count_columns;
        public static int tile_w;
        public static int tile_h;
        //public static List<Sprite> sprites = new List<Sprite>();
        public static void Set(int tile_w, int tile_h, string file_name)
        {
            Image = Image.FromFile(file_name);
            count_rows = Image.Height / tile_h;
            count_columns = Image.Width / tile_w;
            ImageAtlas.tile_w = tile_w;
            ImageAtlas.tile_h = tile_h;
        }

        public static void Get(int num, out int x, out int y)
        {
            x = (num % count_columns) * tile_w;
            y = (num / count_columns) * tile_h;
        }
    }
}
