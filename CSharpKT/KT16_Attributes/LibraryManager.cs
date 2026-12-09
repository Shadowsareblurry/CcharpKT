using System;
using System.Reflection;

public class LibraryManager
{
    
    public void PrintLibraryInfo(Type type)
    {
        LibraryMetaDataAttribute attribute = type.GetCustomAttribute<LibraryMetaDataAttribute>();

        if (attribute != null)
        {
            Console.WriteLine($"Автор библиотеки {attribute.Author}. Версия библиотеки {attribute.Version}");
        }
        else
        {
            Console.WriteLine("Класс не является библиотекой");
        }
    }

    
    public void PrintLibraryInfo<T>()
    {
        PrintLibraryInfo(typeof(T));
    }

    
    public void PrintLibrariesInfo()
    {
        Assembly current = Assembly.GetExecutingAssembly();
        PrintLibrariesInfo(current);
    }

   
    public void PrintLibrariesInfo<T>()
    {
        PrintLibrariesInfo(typeof(T).Assembly);
    }

        public void PrintLibrariesInfo(Assembly assembly)
    {
        Type[] types = assembly.GetTypes();

        foreach (Type type in types)
        {
            if (type.GetCustomAttribute<LibraryMetaDataAttribute>() != null)
            {
                PrintLibraryInfo(type);
            }
        }
    }
}
