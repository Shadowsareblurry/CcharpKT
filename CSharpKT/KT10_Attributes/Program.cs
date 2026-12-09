using System;
using System.Reflection;

LibraryManager manager = new LibraryManager();

Console.WriteLine("=== Проверка каждого класса через PrintLibraryInfo ===");
manager.PrintLibraryInfo(typeof(Lib1));
manager.PrintLibraryInfo(typeof(Lib2));
manager.PrintLibraryInfo(typeof(Lib3));
manager.PrintLibraryInfo(typeof(Lib4));
manager.PrintLibraryInfo(typeof(Lib5));
manager.PrintLibraryInfo(typeof(Lib6));
manager.PrintLibraryInfo(typeof(Lib7));
manager.PrintLibraryInfo(typeof(Lib8));
manager.PrintLibraryInfo(typeof(Lib9));
manager.PrintLibraryInfo(typeof(Lib10));

Console.WriteLine();
Console.WriteLine("=== Перегрузка с дженерик-типом: PrintLibraryInfo<Lib5> ===");
manager.PrintLibraryInfo<Lib5>();

Console.WriteLine();
Console.WriteLine("=== PrintLibrariesInfo: все библиотеки сборки с Program ===");
manager.PrintLibrariesInfo();

Console.WriteLine();
Console.WriteLine("=== Перегрузка с дженерик-типом: PrintLibrariesInfo<Lib1> ===");
manager.PrintLibrariesInfo<Lib1>();

Console.WriteLine();
Console.WriteLine("=== Перегрузка со сборкой: PrintLibrariesInfo(assembly) ===");
Assembly assembly = typeof(Lib3).Assembly;
manager.PrintLibrariesInfo(assembly);
