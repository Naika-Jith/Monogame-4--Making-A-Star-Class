using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Monogame_4_Making_A_Star_Class
{
    internal class Star
    {
        private Rectangle _location;
        private Vector2 _speed;
        private Texture2D _texture;

        private Color _color;  //Store the colour of the star in a private field.  We will use this to change the color of the star when it is clicked on.

        //It is a programming convention to use an underscore
        // when declaring private fields in a class in C#.


        public Star(Texture2D texture,  Rectangle location, Vector2 speed, Color color)
        {
            _location = location;
            _texture = texture;
            _speed = speed;
            _color = color;

        }

        public void Update(Rectangle window)
        {
            _location.Offset(_speed);
            if (_location.X < 0)
            {
                _location.X = window.Width;
            }

        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(_texture, _location, _color);

        }

        public Rectangle Location
        {
            get { return _location; }
            set { _location = value; }
            //we can now get and set the location of the
            //star from Game1's update

        }

        public int X
        {
            
            get { return _location.X; }
            set { _location.X = value; }

        }

        public void SetSpeed(Vector2 speed)
        {
            _speed = speed;
        }



    }

}