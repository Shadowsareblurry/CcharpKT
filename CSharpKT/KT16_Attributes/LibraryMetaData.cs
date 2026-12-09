using System;


[AttributeUsage(AttributeTargets.Class)]
public class LibraryMetaDataAttribute : Attribute
{
    public string Author { get; }
    public string Version { get; }

    public LibraryMetaDataAttribute(string author, string version)
    {
        Author = author;
        Version = version;
    }
}
