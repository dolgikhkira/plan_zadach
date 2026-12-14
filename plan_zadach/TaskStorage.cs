using System.IO;

namespace plan_zadach
{
    /// <summary>Место хранения файла с задачами (Документы\plan_zadach\tasks.json).</summary>
    public static class TaskStorage
    {
        public static string DirectoryPath => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "plan_zadach");

        public static string FilePath => Path.Combine(DirectoryPath, "tasks.json");

        public static void EnsureDirectory()
        {
            Directory.CreateDirectory(DirectoryPath);
        }
    }
}
