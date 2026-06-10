using System.Reflection;
using System.Text.Json;
using log4net;
using log4net.Config;

namespace FinalProject
{
    public static class Program
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(Program));
        
        public static void WriteToFile1_OrderByBirthYear(List<Animal> animals)
        {
            var orderedAnimals = animals.OrderBy(animal => animal.BirthYear).ToList();

            var animalsToString = orderedAnimals.Select(animal => animal.ToString());

            File.WriteAllLines(ProjectPaths.File1Path, animalsToString);
        }

        public static void WriteToFile2_FilteredByColorAndHeight(List<Animal> animals)
        {
            var filteredAnimals = animals.Where(animal =>
                {
                    if (animal is Horse horse)
                    {
                        return horse.Color == "White";
                    }

                    if (animal is Donkey donkey)
                    {
                        return donkey.Height < 1.5;
                    }

                    return false;
                })
                .ToList();

            File.WriteAllLines(ProjectPaths.File2Path, filteredAnimals.Select(animal => animal.ToString()));
        }

        private static void ConfigureLogger()
        {
            Directory.CreateDirectory("Logs");

            var repository = LogManager.GetRepository(Assembly.GetEntryAssembly()!);

            XmlConfigurator.Configure(repository, new FileInfo("log4net.config"));
        }

        public static void Main(string[] args)
        {
            ConfigureLogger();

            try
            {
                Logger.Info("Program started.");

                if (!File.Exists(ProjectPaths.AnimalsSourcePath))
                {
                    throw new FileNotFoundException("The file Animals.txt was not found.", ProjectPaths.AnimalsSourcePath);
                }

                string json = File.ReadAllText(ProjectPaths.AnimalsSourcePath);

                var animals = JsonSerializer.Deserialize<List<Animal>>(json);

                if (animals == null)
                {
                    throw new JsonException("Animals.txt does not contain a valid list of animals.");
                }

                WriteToFile1_OrderByBirthYear(animals);

                Logger.Info("Animals were successfully written to File1.txt.");

                WriteToFile2_FilteredByColorAndHeight(animals);

                Logger.Info("Filtered animals were successfully written to File2.txt.");

                Logger.Info("Program completed successfully.");
            }
            catch (FileNotFoundException exception)
            {
                Logger.Error("The input file could not be found.", exception);

                Console.WriteLine("Error: Animals.txt was not found.");
            }
            catch (JsonException exception)
            {
                Logger.Error("The JSON file has an invalid format.", exception);

                Console.WriteLine("Error: Animals.txt has an invalid JSON format.");
            }
            catch (UnauthorizedAccessException exception)
            {
                Logger.Error("The application does not have permission to access a file.", exception);

                Console.WriteLine("Error: access to the file was denied.");
            }
            catch (IOException exception)
            {
                Logger.Error("An error occurred while reading or writing a file.", exception);

                Console.WriteLine("Error while working with a file.");
            }
            catch (Exception exception)
            {
                Logger.Fatal("An unexpected error occurred.", exception);

                Console.WriteLine("An unexpected error occurred.");
            }
        }
    }
}