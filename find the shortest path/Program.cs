namespace find_the_shortest_path
{
    internal class Program
    {
        public static int Find_Shortest_Route(int[,] grid, (int x, int y) start, (int x, int y) end)
        {
            int n = grid.GetLength(0);
            int m = grid.GetLength(1);

            int[] dir_x = { 1, -1, 0, 0 };
            int[] dir_y = { 0, 0, 1, -1 };

            bool[,] visited = new bool[n, m];

            Queue<(int x, int y, int dist)> q = new();

            visited[start.x, start.y] = true;
            q.Enqueue((start.x, start.y, 0));

            while (q.Count > 0)
            {
                var (x, y, dist) = q.Dequeue();

                if (x == end.x && y == end.y) return dist;

                for (int i = 0; i < dir_x.Length; i++)
                {
                    int nx = x + dir_x[i];
                    int ny = y + dir_y[i];

                    if (nx < 0 || ny < 0 || nx >= n || ny >= m) continue;
                    if (grid[nx, ny] == 1) continue;

                    if(!visited[nx, ny])
                    {
                        visited[nx, ny] = true;
                        q.Enqueue((nx, ny, dist + 1));
                    }
                }
            }
            return -1;
        }

        static void Main(string[] args)
        {
            int[,] grid = new int[,]
            {
                { 0, 0, 1, 0 },
                { 1, 0, 0, 0 },
                { 0, 0, 1, 0 },
                { 0, 1, 0, 0 }
            };

            (int sx, int sy) start = (0, 0);
            (int ex,  int ey) end = (3, 0);

            var steps = Find_Shortest_Route(grid, start, end);
            Console.WriteLine("the shortest route distance = " + steps);

        }
    }
}
