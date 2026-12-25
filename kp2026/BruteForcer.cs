namespace kp2026
{
    public class BruteForcer
    {
        public void BruteForce(string target)
        {
            Console.WriteLine("--------------\nAtbash\n--------------\n");
            Console.WriteLine(kp2026.Atbash.Decrypt(target));

            Console.WriteLine("--------------\nCaesar\n--------------\n");
            for (int i = 1; i < 27; i++)
            {
                Console.WriteLine(new kp2026.Caesar().Decrypt(target, i));
            }
        }
    }
}
