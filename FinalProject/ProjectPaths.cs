namespace FinalProject;

public static class ProjectPaths
{
    private static readonly string ProjectDirectory = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,"..", "..", "..", ".."));

    private static readonly string FilesDirectory = Path.Combine(ProjectDirectory, "FinalProject", "Files");

    public  static readonly string AnimalsSourcePath = Path.Combine(FilesDirectory, "Animals.txt");

    public static readonly string File1Path = Path.Combine(FilesDirectory, "File1.txt");

    public static readonly string File2Path = Path.Combine(FilesDirectory, "File2.txt");
}