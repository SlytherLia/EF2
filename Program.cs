using EF2.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Net.Security;
using static System.Net.WebRequestMethods;

namespace EF2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Block3Context ctx = new Block3Context();
            bool running = true;
            start();

            while (running)
            {
                continueConsole();
            }


            void start()
            {
                int input;
                Console.WriteLine();
                Console.WriteLine("Select an option:\n" +
                    "1. Add Actor\n" +
                    "2. Add Film\n" +
                    "3. Add Actor to Film\n" +
                    "4. Delete Actor\n" +
                    "5. Delete movie\n" +
                    "6. Search\n" +
                    "7. Show all Actors and Movies\n" +
                    "8. Show all Movies with their Actors\n" +
                    "9. Stop Program");

                try
                {
                    input = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine();
                    selectOption(input);
                }
                catch
                {
                    Console.WriteLine("No valid input. Please Try Again.");
                    start();
                }
            }

            void selectOption(int input)
            {
                switch (input)
                {
                    case 1:
                        addActor();
                        break;
                    case 2:
                        addMovie();
                        break;
                    case 3:
                        addActorToMovie();
                        break;
                    case 4:
                        deleteActor();
                        break;
                    case 5:
                        deleteMovie(); 
                        break;
                    case 6:
                        search();
                        break;
                    case 7:
                        showAll();
                        break;
                    case 8:
                        showAllActorsAndMoviesLink();
                        break;
                    case 9:
                        running = false;
                        break;
                    default:
                        Console.WriteLine("No action found");
                        start();
                        break;
                }
            }

            void addActor()
            {
                string firstName = "";
                string lastname = "";

                Console.WriteLine("Type in the First Name of the Actor");
                try
                {
                    firstName = Console.ReadLine();
                }
                catch
                {
                    Console.WriteLine("No valid input. Please Try Again.");
                    addActor();
                }
                Console.WriteLine("Type in the Last Name of the Actor");
                try
                {
                    lastname = Console.ReadLine();
                }
                catch
                {
                    Console.WriteLine("No valid input. Please Try Again.");
                    addActor();
                }

                Schauspieler newActor = new();
                newActor.Vorname = firstName;
                newActor.Nachname = lastname;

                ctx.Schauspielers.Add(newActor);

                ctx.SaveChanges();
            }

            void addMovie()
            {
                string movieName = "";
                short releaseYear = 0;
                string? genre = null;

                Console.WriteLine("Type in the Movie Name");
                try
                {
                    movieName = Console.ReadLine();
                }
                catch
                {
                    Console.WriteLine("No valid input. Please Try Again.");
                    addMovie();
                }
                
                Console.WriteLine("Type in the Release Year");
                try
                {
                    releaseYear = Convert.ToInt16(Console.ReadLine());
                } catch
                {
                    Console.WriteLine("No valid input. Please Try Again.");
                    addMovie();
                }

                Console.WriteLine("Type in the Genre, if no Genre then press Enter");
                try
                {
                    genre = Console.ReadLine();

                    if (genre == "")
                    {
                        genre = null;
                    }
                }
                catch
                {
                    Console.WriteLine("No valid input. Please Try Again.");
                    addMovie();
                }

                Filme newMovie = new();
                newMovie.FilmName = movieName;
                newMovie.Erscheinungsjahr = releaseYear;
                newMovie.Genre = genre;

                ctx.Filmes.Add(newMovie);

                ctx.SaveChanges();
            }

            void addActorToMovie()
            {
                int movieId = selectMovieId();
                int actorId = selectActorId();

                SchauspielerFilme newLink = new();
                
                newLink.FilmId = movieId;
                newLink.SchauspielerId = actorId;

                ctx.SchauspielerFilmes.Add(newLink);

                ctx.SaveChanges();
            }

            int selectMovieId()
            {
                int movieId = 0;

                Console.WriteLine("All Movies:");
                ctx.Filmes.ToList().ForEach(x => Console.WriteLine("{0} - {1} - {2}", x.Id, x.FilmName, x.Erscheinungsjahr));
                Console.WriteLine("----------------------------------------------------------------\n" +
                    "Select a Movie Id");
                try
                {
                    movieId = Convert.ToInt32(Console.ReadLine());
                } catch
                {
                    Console.WriteLine("No valid input. Please Try Again.");
                    selectMovieId();
                }

                return movieId;
            }

            int selectActorId()
            {
                int actorId = 0;

                Console.WriteLine("All Actors:");
                ctx.Schauspielers.ToList().ForEach(x => Console.WriteLine("{0} - {1} {2}", x.Id, x.Vorname, x.Nachname));
                Console.WriteLine("----------------------------------------------------------------\n" +
                    "Select an Actor Id");
                try
                {
                    actorId = Convert.ToInt32(Console.ReadLine());
                }
                catch
                {
                    Console.WriteLine("No valid input. Please Try Again.");
                    selectActorId();
                }

                return actorId;
            }

            async Task deleteActor()
            {
                int actorId = 0; ;

                Console.WriteLine("All Actors:");
                ctx.Schauspielers.ToList().ForEach(x => Console.WriteLine("{0} - {1} {2}", x.Id, x.Vorname, x.Nachname));
                Console.WriteLine("----------------------------------------------------------------\n" +
                    "Select an Actor Id");
                try
                {
                    actorId = Convert.ToInt32(Console.ReadLine());
                }
                catch
                {
                    Console.WriteLine("No valid input. Please Try Again.");
                    deleteActor();
                }

                Schauspieler actor =  await ctx.Schauspielers.FirstAsync(x => x.Id == actorId);

                SchauspielerFilme link = await ctx.SchauspielerFilmes.FirstAsync(x => x.SchauspielerId == actor.Id);

                if (link != null) 
                {
                    ctx.SchauspielerFilmes.Remove(link);
                    ctx.SaveChanges();
                }

                ctx.Schauspielers.Remove(actor);
                ctx.SaveChanges();
            }

            async Task deleteMovie()
            {
                int movieId = 0; ;

                Console.WriteLine("All Movies:");
                ctx.Filmes.ToList().ForEach(x => Console.WriteLine("{0} - {1} - {2}", x.Id, x.FilmName, x.Erscheinungsjahr));
                Console.WriteLine("----------------------------------------------------------------\n" +
                    "Select a Movie Id");
                try
                {
                    movieId = Convert.ToInt32(Console.ReadLine());
                }
                catch
                {
                    Console.WriteLine("No valid input. Please Try Again.");
                    selectMovieId();
                }

                Filme movie = await ctx.Filmes.FirstAsync(x => x.Id == movieId);

                SchauspielerFilme link = await ctx.SchauspielerFilmes.FirstAsync(x => x.FilmId == movie.Id);

                if (link != null)
                {
                    ctx.SchauspielerFilmes.Remove(link);
                    ctx.SaveChanges();
                }

                ctx.Filmes.Remove(movie);
                ctx.SaveChanges();
            }

            void search()
            {
                string input = "";
                Console.WriteLine("Type in your search");
                
                try
                {
                    input = Console.ReadLine();
                } catch
                {
                    Console.WriteLine("No valid input. Please try Again.");
                    search();
                }

                List<SchauspielerFilme> list = ctx.SchauspielerFilmes
                   .Include(fs => fs.Schauspieler)
                   .Include(fs => fs.Film)
                   .Where(fs => fs.Film.FilmName.Contains(input) || fs.Schauspieler.Vorname.Contains(input) || fs.Schauspieler.Nachname.Contains(input))
                   .OrderBy(x => x.Film.FilmName)
                   .ToList();

                if (list.IsNullOrEmpty())
                {
                    Console.WriteLine("No Movie or Actor found");
                }

                foreach(SchauspielerFilme sf in list)
                {
                    Console.WriteLine("{0}, {1} --- {2} {3}", sf.Film.FilmName, sf.Film.Erscheinungsjahr, sf.Schauspieler.Vorname, sf.Schauspieler.Nachname);
                }  
            }

            void showAll()
            {
                Console.WriteLine("All Movies:");
                List<Filme> list = ctx.Filmes.ToList();

                foreach(Filme f in list)
                {
                    Console.Write("{0} - {1} - {2}", f.Id, f.FilmName, f.Erscheinungsjahr);

                    if (f.Genre != null)
                    {
                        Console.WriteLine(" - {0}", f.Genre);
                    } else
                    {
                        Console.WriteLine();
                    }
                }

                Console.WriteLine("----------------------------------------------------------------\n" +
                    "All Actors");
                ctx.Schauspielers.ToList().ForEach(x => Console.WriteLine("{0} - {1} {2}", x.Id, x.Vorname, x.Nachname));
                Console.WriteLine("----------------------------------------------------------------");
            }

            void showAllActorsAndMoviesLink()
            {
                ctx.SchauspielerFilmes
                    .Include(fs => fs.Schauspieler)
                    .Include(fs => fs.Film)
                    .OrderBy(x => x.Film.FilmName)
                    .ToList()
                    .ForEach(x => Console.WriteLine("{0}, {1} --- {2} {3}", x.Film.FilmName, x.Film.Erscheinungsjahr, x.Schauspieler.Vorname, x.Schauspieler.Nachname));
            }

            void continueConsole() {
                Console.WriteLine("\n" +
                    "Press a Key to continue");
                Console.ReadLine();
                Console.Clear();
                start();
            }
        }
    }
}
