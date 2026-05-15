namespace MazeLib
{
    public class MazeSolver
    {
        // Configuración de reglas para las celdas especiales
        const int celdaDaño = 2;
        const int celdaVida = 1;
        const int celdaVeneno_KPasos = 1;

        public static bool ValidarLaberinto(char[,] laberinto)
        {
            int entradas = 0;
            int salidas = 0;
            
            for (int i = 0; i < laberinto.GetLength(0); i++)
            {
                for (int j = 0; j < laberinto.GetLength(1); j++)
                {
                    if (laberinto[i, j] == 'S') entradas++;
                    if (laberinto[i, j] == 'e') salidas++;
                }
            }
            return entradas == 1 && salidas == 1;
        }

        // Método para alimentar el laberinto desde un string
        public static char[,] CrearMapa(string mapaRaw, int filas, int columnas)
        {
            char[,] lab = new char[filas, columnas];
            string[] lineas = mapaRaw.Trim().Split('\n');
           
            for (int i = 0; i < filas; i++)
            {
                string linea = lineas[i].Trim();
                for (int j = 0; j < columnas; j++)
                    lab[i, j] = linea[j];
            }
            return lab;
        }

        private static void ImprimirLaberinto(char[,] laberinto, int px, int py, int hp,
                                                 bool envenenado, bool[,] rutaVisitada)
        {
            // Ubica el laberinto al inicio de la consola para que se imprima siempre en la misma posición
            try{Console.SetCursorPosition(0, 1);}
            catch (System.IO.IOException) 
            {
                // Si no se puede reposicionar el cursor, "empujar" el texto viejo hacia arriba.
                Console.WriteLine("\n\n\n");
            }

            for (int i = 0; i < laberinto.GetLength(0); i++)
            {
                for (int j = 0; j < laberinto.GetLength(1); j++)
                {
                    // 1. Imprimir al personaje
                    if (i == px && j == py)
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write("* ");
                    }
                    // 2. Imprimir el rastro por donde ya pasó (solo en pasillos vacíos)
                    else if (rutaVisitada[i, j] && laberinto[i, j] == ' ')
                    {
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.Write(". ");
                    }
                    // 3. Imprimir el mapa con sus colores
                    else
                    {
                        switch (laberinto[i, j])
                        {
                            case '#': Console.ForegroundColor = ConsoleColor.White; break;       // Paredes
                            case 'S': Console.ForegroundColor = ConsoleColor.Blue; break;        // Inicio
                            case 'e': Console.ForegroundColor = ConsoleColor.Magenta; break;     // Salida
                            case 'D': Console.ForegroundColor = ConsoleColor.Red; break;         // Daño
                            case 'V': Console.ForegroundColor = ConsoleColor.Green; break;       // Vida
                            case 'P': Console.ForegroundColor = ConsoleColor.DarkYellow; break;  // Veneno
                            default: Console.ForegroundColor = ConsoleColor.Gray; break;         // Pasillos sin pisar
                        }
                        Console.Write(laberinto[i, j] + " ");
                    }
                }
                Console.WriteLine();
            }
            
            // Restaurar color por defecto para la interfaz
            Console.ResetColor();
            Console.WriteLine("\n Estado del jugador:");
            
            // Mostrar HP con color de alerta si está bajo
            Console.Write("HP: ");
            Console.ForegroundColor = hp > 3 ? ConsoleColor.Green : ConsoleColor.Red;
            Console.Write($"{hp}  ");
            Console.ResetColor();
            
            // Mostrar Estado (Sano / Envenenado)
            Console.Write("| Estado: ");
            if (envenenado)
            {
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.Write("Envenenado  ");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("Sano        ");
            }
            Console.ResetColor();
            Console.WriteLine();

            
        }

        private static bool Resolver(char[,] laberinto, int x, int y, int hp,
                                     bool envenenado, int pasosVeneno, bool[,] rutaVisitada)
        {
            // 1. Caso base: Salida encontrada
            if (laberinto[x, y] == 'e') {
                Console.WriteLine("Salida encontrada");
                return true;
            }

            // 2. Regla de Vida: Si HP llega a 0, ruta mortal
            if (hp <= 0) return false;

            // Marcamos la celda actual como visitada en esta ruta
            rutaVisitada[x, y] = true;
            char celdaOriginal = laberinto[x, y];
            
            Console.WriteLine("\n");
            Console.WriteLine("\n");
            
            // Imprimir paso a paso 
            ImprimirLaberinto(laberinto, x, y, hp, envenenado, rutaVisitada); 
            
            // Pausa manual
            Console.WriteLine("Presiona una tecla para el siguiente paso...");
            Console.ReadKey(true);

            // 3. Obtener movimientos ordenados por prioridad (Vida > Pasillo > Veneno > Daño)
            var movimientos = ObtenerMovimientosPriorizados(laberinto, x, y, rutaVisitada);

            foreach (var (nx, ny) in movimientos)
            {
                int nuevoHp = hp;
                bool nuevoVeneno = envenenado;
                int nuevoPasosVeneno = pasosVeneno;

                // Aplicar efectos de la celda destino
                char destino = laberinto[nx, ny];
                if (destino == 'D') nuevoHp -= celdaDaño;
                if (destino == 'V') nuevoHp += celdaVida;
                if (destino == 'P') nuevoVeneno = true;

                // Aplicar efecto de veneno acumulado
                if (nuevoVeneno)
                {
                    nuevoPasosVeneno++;
                    if (nuevoPasosVeneno == celdaVeneno_KPasos) {
                        nuevoHp -= 1;
                        nuevoPasosVeneno = 0;
                    }
                }

                // RECURSIVIDAD
                if (Resolver(laberinto, nx, ny, nuevoHp, nuevoVeneno, nuevoPasosVeneno, rutaVisitada))
                    return true;
            }
            // 4. BACKTRACK: Limpiar rastro
            rutaVisitada[x, y] = false;
            return false;
        }

        private static List<(int, int)> ObtenerMovimientosPriorizados(char[,] laberinto, int x, int y, bool[,] visitado)
        {
            var posibles = new List<(int x, int y, int prioridad)>();
            int[] dx = { -1, 1, 0, 0 }; // Arriba, Abajo, Izquierda, Derecha
            int[] dy = { 0, 0, -1, 1 };

            for (int i = 0; i < 4; i++)
            {
                int nx = x + dx[i];
                int ny = y + dy[i];

                // Validar límites, que no sea pared, y si ya fue la celda visitada
                if (nx >= 0 && nx < laberinto.GetLength(0) && ny >= 0 && ny < laberinto.GetLength(1) && 
                                                        laberinto[nx, ny] != '#' && !visitado[nx, ny])
                {
                    int prioridad = 2; // Default: Pasillo
                    if (laberinto[nx, ny] == 'V' || laberinto[nx, ny] == 'e') prioridad = 1;
                    if (laberinto[nx, ny] == 'P') prioridad = 3;
                    if (laberinto[nx, ny] == 'D') prioridad = 4;

                    posibles.Add((nx, ny, prioridad));
                }
            }
            // Ordenar por prioridad antes de devolver
            return posibles.OrderBy(m => m.prioridad).Select(m => (m.x, m.y)).ToList();
        }

        public static void MazeOrchestrator(string mapaString)
        {
            // 1. Deducir las dimensiones automáticamente leyendo los saltos de línea
            string[] lineas = mapaString.Trim().Split('\n');
            int filas = lineas.Length;
            int columnas = lineas[0].Trim().Length;

            // 2. Crear y construir la matriz del mapa
            char[,] laberinto = CrearMapa(mapaString, filas, columnas);

            // 3. Validar reglas de existencia (S y e)
            if (!ValidarLaberinto(laberinto))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error: El laberinto no es válido. Debe tener exactamente un inicio (S) y una salida (e).");
                Console.ResetColor();
                return;
            }

            // 4. Buscar la posición de inicio 'S'
            int startX = 0; 
            int startY = 0;
            bool encontrado = false;

            for (int i = 0; i < filas && !encontrado; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    if (laberinto[i, j] == 'S')
                    {
                        startX = i;
                        startY = j;
                        encontrado = true;
                        break; 
                    }
                }
            }

            // 5. Configurar el estado inicial del jugador
            int hpInicial = 10;
            bool envenenado = false;
            int pasosVeneno = 0; //siempre sera 0 porque el veneno se aplica al entrar a la celda, y aún no ha pasdo por una celda de veneno.
            bool[,] visitado = new bool[filas, columnas];


            // 6. Resolver el laberinto con backtracking
            bool exito = Resolver(laberinto, startX, startY, hpInicial, envenenado, pasosVeneno, visitado);

            // 7. Imprimir el resultado final
            Console.WriteLine("\n\n");
            if (!exito)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("No se encontró ninguna ruta de salida sin perder todos los puntos de vida.");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("El laberinto ha sido resuelto.");
            }
            
            // Restaurar configuración de la consola
            Console.ResetColor();
            Console.CursorVisible = true;
        }
    }
}