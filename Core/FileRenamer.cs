namespace Core;

public class FileRenamer
{
    public void RenameAndOverwrite(
        string sourcePath,
        string destinationPath
    )
    {
        if (File.Exists(destinationPath))
        {
            File.Delete(destinationPath);
        }

        File.Move(sourcePath, destinationPath);
    }
}