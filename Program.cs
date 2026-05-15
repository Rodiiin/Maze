using MazeLib;

namespace Maze
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Limpiamos la consola al iniciar
            try { Console.Clear(); }
            catch (System.IO.IOException)
            {
                //  "empujar" el texto viejo hacia arriba.
                Console.WriteLine("\n\n\n");
            }

            // Un laberinto de prueba (10 filas x 10 columnas)
            string mapaString =
                "###################\n" +
                "##S#   # V P  D   #\n" +
                "#    ### ###  ### #\n" +
                "#P#   #D   ## ##  #\n" +
                "# # ###   # V #  ##\n" +
                "### D #   ## ## ###\n" +
                "# # # D # ##      #\n" +
                "#   #         #DD #\n" +
                "### # # # #   #De #\n" +
                "###################";

            // Llamamos al orquestador que se encarga de todo lo demás
            MazeSolver.MazeOrchestrator(mapaString);


        }
    }
}
