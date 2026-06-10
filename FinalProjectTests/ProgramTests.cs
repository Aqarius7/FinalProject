using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using FinalProject;
using Xunit;

namespace FinalProjectTests
{
    [CollectionDefinition("File system tests", DisableParallelization = true)]
    public class FileSystemTestCollection
    {
    }

    [Collection("File system tests")]
    public class ProgramTests : IDisposable
    {
        private static string File1Path => ProjectPaths.File1Path;
        private static string File2Path => ProjectPaths.File2Path;

        public ProgramTests()
        {
            DeleteTestFiles();
        }

        public void Dispose()
        {
            DeleteTestFiles();
        }

        [Fact]
        public void WriteToFile1_OrderByBirthYear_WritesAnimalsInAscendingOrder()
        {
            // Arrange
            var animals = new List<Animal>
            {
                new Horse
                {
                    Name = "Young",
                    BirthYear = 2020,
                    Color = "White",
                    Breed = "Mustang"
                },
                new Donkey
                {
                    Name = "Old",
                    BirthYear = 2000,
                    Height = 1.40,
                    Species = "Burro"
                },
                new Horse
                {
                    Name = "Middle",
                    BirthYear = 2010,
                    Color = "Black",
                    Breed = "Warlander"
                }
            };

            // Act
            Program.WriteToFile1_OrderByBirthYear(animals);

            // Assert
            Assert.True(File.Exists(File1Path));

            string fileContent = File.ReadAllText(File1Path);

            Assert.Contains("Old", fileContent);
            Assert.Contains("Middle", fileContent);
            Assert.Contains("Young", fileContent);

            int oldIndex = fileContent.IndexOf("Old", StringComparison.Ordinal);
            int middleIndex = fileContent.IndexOf("Middle", StringComparison.Ordinal);
            int youngIndex = fileContent.IndexOf("Young", StringComparison.Ordinal);

            Assert.True(oldIndex < middleIndex);
            Assert.True(middleIndex < youngIndex);
        }

        [Fact]
        public void WriteToFile2_FilteredByColorAndHeight_WritesOnlyWhiteHorsesAndShortDonkeys()
        {
            // Arrange
            var animals = new List<Animal>
            {
                new Horse
                {
                    Name = "White horse",
                    BirthYear = 2015,
                    Color = "White",
                    Breed = "Mustang"
                },
                new Horse
                {
                    Name = "Black horse",
                    BirthYear = 2016,
                    Color = "Black",
                    Breed = "Mustang"
                },
                new Donkey
                {
                    Name = "Short donkey",
                    BirthYear = 2017,
                    Height = 1.45,
                    Species = "Burro"
                },
                new Donkey
                {
                    Name = "Tall donkey",
                    BirthYear = 2018,
                    Height = 1.55,
                    Species = "Irish"
                }
            };

            // Act
            Program.WriteToFile2_FilteredByColorAndHeight(animals);

            // Assert
            Assert.True(File.Exists(File2Path));

            string fileContent = File.ReadAllText(File2Path);

            Assert.Contains("White horse", fileContent);
            Assert.Contains("Short donkey", fileContent);

            Assert.DoesNotContain("Black horse", fileContent);
            Assert.DoesNotContain("Tall donkey", fileContent);
        }

        [Fact]
        public void WriteToFile2_WhenDonkeyHeightIsExactlyOnePointFive_DoesNotWriteDonkey()
        {
            // Arrange
            var animals = new List<Animal>
            {
                new Donkey
                {
                    Name = "Border donkey",
                    BirthYear = 2015,
                    Height = 1.5,
                    Species = "Burro"
                }
            };

            // Act
            Program.WriteToFile2_FilteredByColorAndHeight(animals);

            // Assert
            string fileContent = File.ReadAllText(File2Path);

            Assert.DoesNotContain("Border donkey", fileContent);
        }

        [Fact]
        public void Animals_CanBeSerializedAndDeserializedPolymorphically()
        {
            // Arrange
            var animals = new List<Animal>
            {
                new Horse
                {
                    Name = "Shadow",
                    BirthYear = 2015,
                    Color = "Black",
                    Breed = "Mustang"
                },
                new Donkey
                {
                    Name = "Donkey",
                    BirthYear = 2008,
                    Height = 1.49,
                    Species = "Burro"
                }
            };

            // Act
            string json = JsonSerializer.Serialize(animals);

            var deserializedAnimals = Assert.IsType<List<Animal>>(
                JsonSerializer.Deserialize<List<Animal>>(json));

            // Assert
            Assert.Equal(2, deserializedAnimals.Count);

            var horse = Assert.IsType<Horse>(deserializedAnimals[0]);

            Assert.Equal("Shadow", horse.Name);
            Assert.Equal(2015, horse.BirthYear);
            Assert.Equal("Black", horse.Color);
            Assert.Equal("Mustang", horse.Breed);
            Assert.Equal(AnimalType.Horse, horse.AnimalType);

            var donkey = Assert.IsType<Donkey>(deserializedAnimals[1]);

            Assert.Equal("Donkey", donkey.Name);
            Assert.Equal(2008, donkey.BirthYear);
            Assert.Equal(1.49, donkey.Height);
            Assert.Equal("Burro", donkey.Species);
            Assert.Equal(AnimalType.Donkey, donkey.AnimalType);
        }

        [Fact]
        public void Horse_ToString_ReturnsAllHorseInformation()
        {
            // Arrange
            var horse = new Horse
            {
                Name = "Shadow",
                BirthYear = 2015,
                Color = "Black",
                Breed = "Mustang"
            };

            // Act
            string result = horse.ToString();

            // Assert
            Assert.Contains("Horse", result);
            Assert.Contains("Shadow", result);
            Assert.Contains("2015", result);
            Assert.Contains("Black", result);
            Assert.Contains("Mustang", result);
        }
        
        [Fact]
        public void Donkey_ToString_ReturnsAllDonkeyInformation()
        {
            // Arrange
            var donkey = new Donkey
            {
                Name = "Donkey",
                BirthYear = 2008,
                Height = 1.49,
                Species = "Burro"
            };

            // Act
            string result = donkey.ToString();

            // Assert
            Assert.Contains("Donkey", result);
            Assert.Contains("2008", result);
            Assert.Contains(donkey.Height.ToString(), result);
            Assert.Contains("Burro", result);
        }

        private static void DeleteTestFiles()
        {
            if (File.Exists(File1Path))
            {
                File.Delete(File1Path);
            }

            if (File.Exists(File2Path))
            {
                File.Delete(File2Path);
            }
        }
    }
}