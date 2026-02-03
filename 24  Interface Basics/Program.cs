using Move;
public class Program
{
    static void Main()
    {
        Player player = new Player();
        player.Move();

        Enemy enemy = new Enemy();
        enemy.Move();
    }
}