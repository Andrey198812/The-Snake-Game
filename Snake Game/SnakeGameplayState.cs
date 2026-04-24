using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Snake_Game
{
    public enum SnakeDir
    {
        Up, Down, Left, Right
    }
    public class SnakeGameplayState : BaseGameState
    {
        public List<Cell> _body = new List<Cell>();
        public SnakeDir _dir;
        public float _timeToMove;

        public void SetDirection(SnakeDir dir)
        {
            _dir = dir;
        }

        public Cell ShiftTo()
        {
            switch (_dir)
            {
                case SnakeDir.Up:
                    return new Cell(_body[0].X, _body[0].Y - 1);
                case SnakeDir.Down:
                    return new Cell(_body[0].X, _body[0].Y + 1);
                case SnakeDir.Left:
                    return new Cell(_body[0].X - 1, _body[0].Y);
                case SnakeDir.Right:
                    return new Cell(_body[0].X + 1, _body[0].Y);
                default:
                    return new Cell(_body[0].X, _body[0].Y);
            }
        }
        public override void Reset()
        {
            _body.Clear();
            _dir = SnakeDir.Up;
            _body.Add(new Cell(0, 0));
            _timeToMove = 0;
        }

        public override void Update(float deltaTime)
        {
            _timeToMove -= deltaTime;
            if (_timeToMove > 0) return;
            else
            {
                _timeToMove = 1f / 5;
            }

            Cell head = _body[0];
            Cell nextCell = ShiftTo();
            _body.Insert(0, nextCell);
            _body.RemoveAt(_body.Count - 1);
           
            Console.WriteLine(_body[0].ToString());
        }
    }
}
