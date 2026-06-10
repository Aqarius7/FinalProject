using FinalProject;

namespace FinalProjectTests;

public static class AnimalsMock
{
    public static List<Animal> Animals = new List<Animal>
    {
        new Horse()
        {
            Name = "Shadow",
            BirthYear = 2015,
            Color = "Black",
            Breed = "Mustang"
        },

        new Horse()
        {
            Name = "Witcher",
            BirthYear = 2010,
            Color = "Grey",
            Breed = "Warlander"
        },

        new Horse()
        {
            Name = "Hood",
            BirthYear = 2013,
            Color = "White",
            Breed = "Marwari"
        },

        new Horse()
        {
            Name = "Thunder",
            BirthYear = 2020,
            Color = "White",
            Breed = "Azteca"
        },

        new Horse()
        {
            Name = "Ghost",
            BirthYear = 2007,
            Color = "White",
            Breed = "Coldblood"
        },

        new Donkey()
        {
            Name = "Donkey (from Shrek)",
            BirthYear = 2008,
            Height = 1.49,
            Species = "Burro"
        },

        new Donkey()
        {
            Name = "Drogon",
            BirthYear = 2011,
            Height = 1.43,
            Species = "Green"
        },

        new Donkey()
        {
            Name = "Crow",
            BirthYear = 2014,
            Height = 1.45,
            Species = "Catalana"
        },

        new Donkey()
        {
            Name = "Connor",
            BirthYear = 2021,
            Height = 1.55,
            Species = "Comune"
        },

        new Donkey()
        {
            Name = "Venom",
            BirthYear = 2005,
            Height = 1.59,
            Species = "Irish"
        }
    };
}