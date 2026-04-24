using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Snake_Game
{
    public interface IArrowListener
    {
        void OnArrowUp();
        void OnArrowDown();
        void OnArrowLeft();
        void OnArrowRight();

    }
    public class ConsoleInput 
    {

        
        List<IArrowListener> arrowListeners = new List<IArrowListener>();

        public void Subscribe(IArrowListener listener)
        {
            arrowListeners.Add(listener);
        }  

        public void Update()
        {
            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo key = Console.ReadKey();
                if (key.Key == ConsoleKey.UpArrow || key.Key == ConsoleKey.W)
                {
                    foreach (var listener in arrowListeners)
                    {
                        listener.OnArrowUp();
                    }
                }
                if (key.Key == ConsoleKey.DownArrow || key.Key == ConsoleKey.S)
                {
                    foreach (var listener in arrowListeners)
                    {
                        listener.OnArrowDown();
                    }
                }
                if (key.Key == ConsoleKey.LeftArrow || key.Key == ConsoleKey.A)
                {
                    foreach (var listener in arrowListeners)
                    {
                        listener.OnArrowLeft();
                    }
                }
                if (key.Key == ConsoleKey.RightArrow || key.Key == ConsoleKey.D)
                {
                    foreach (var listener in arrowListeners)
                    {
                        listener.OnArrowRight();
                    }
                }
            }

        }
    }
}
