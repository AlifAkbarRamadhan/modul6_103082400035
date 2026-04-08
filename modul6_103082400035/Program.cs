using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace modul6_103082400035
{
    using System;

    using System;

    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                SayaTubeUser user = new SayaTubeUser("NamaKamu");

                string[] films = {
                "Avengers", "Inception", "Interstellar", "Joker",
                "Parasite", "The Batman", "Titanic", "Up",
                "Coco", "Spiderman"
            };

                foreach (var film in films)
                {
                    SayaTubeVideo video = new SayaTubeVideo($"Review Film {film} oleh NamaKamu");

                    for (int i = 0; i < 5; i++)
                    {
                        video.IncreasePlayCount(1000000);
                    }

                    user.AddVideo(video);
                }

                user.PrintAllVideoPlaycount();
                Console.WriteLine("Total Play Count: " + user.GetTotalVideoPlayCount());

                Console.WriteLine("\n=== TEST ERROR ===");

                try
                {
                    SayaTubeVideo errorVideo = new SayaTubeVideo(null);
                }
                catch (Exception e)
                {
                    Console.WriteLine("Error (judul null): " + e.Message);
                }

                try
                {
                    SayaTubeVideo video2 = new SayaTubeVideo("Test");
                    video2.IncreasePlayCount(-10);
                }
                catch (Exception e)
                {
                    Console.WriteLine("Error (playcount negatif): " + e.Message);
                }

                try
                {
                    SayaTubeVideo overflowVideo = new SayaTubeVideo("Overflow Test");

                    for (int i = 0; i < 100; i++)
                    {
                        overflowVideo.IncreasePlayCount(25000000);
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine("Error (overflow): " + e.Message);
                }

                try
                {
                    user.AddVideo(null);
                }
                catch (Exception e)
                {
                    Console.WriteLine("Error (video null): " + e.Message);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Fatal Error: " + e.Message);
            }
        }
    }
}
