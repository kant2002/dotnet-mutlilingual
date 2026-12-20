using System;
using System.Collections;

namespace Система;

public static class Оточення
{
    public static string КоманднийРядок => System.Environment.CommandLine;
    public static string ПоточнаДіректорія { get => System.Environment.CurrentDirectory; set => System.Environment.CurrentDirectory = value; }
    public static int ПоточнийИдКерованогоПотока => System.Environment.CurrentManagedThreadId;
    public static int КодВиходу { get => System.Environment.ExitCode; set => System.Environment.ExitCode = value; }
    public static bool ВиключенняПочалося => System.Environment.HasShutdownStarted;
    public static bool Є64БітноїОпераційноюСистемою => System.Environment.Is64BitOperatingSystem;
    public static bool Є64БітнимПроцесом => System.Environment.Is64BitProcess;
    public static string ІмяМашини => System.Environment.MachineName;
    public static string НовийРядок => System.Environment.NewLine;
    public static OperatingSystem ВерсіяОС => System.Environment.OSVersion;
    public static int КількістьПроцесорів => System.Environment.ProcessorCount;
    public static string ТрасіровкаСтека => System.Environment.StackTrace;
    public static string СистемнаДіректорія => System.Environment.SystemDirectory;
    public static int РозмірСистемноїСторінки => System.Environment.SystemPageSize;
    public static int КількістьТіків => System.Environment.TickCount;
    public static string ІмяКористувачаДомену => System.Environment.UserDomainName;
    public static bool КористувачІнтерактивний => System.Environment.UserInteractive;
    public static string ІмяКористувача => System.Environment.UserName;
    public static Version Версія => System.Environment.Version;
    public static long РобочийНабір => System.Environment.WorkingSet;
    public static void Вихід(int кодВиходу) => System.Environment.Exit(кодВиходу);
    public static string РозкритиЗмінниОточення(string імя) => System.Environment.ExpandEnvironmentVariables(імя);
    public static void АварійнаЗупинка(string повідомлення) => System.Environment.FailFast(повідомлення);
    public static void АварійнаЗупинка(string повідомлення, Exception виключення) => System.Environment.FailFast(повідомлення, виключення);
    public static string[] ОтриматиАргументиКомандногоРядка() => System.Environment.GetCommandLineArgs();
    public static string ОтриматиЗміннуОточення(string змінна) => System.Environment.GetEnvironmentVariable(змінна);
    public static string ОтриматиЗміннуОточення(string змінна, EnvironmentVariableTarget ціль) => System.Environment.GetEnvironmentVariable(змінна, ціль);
    public static IDictionary ОтриматиЗмінниОточення() => System.Environment.GetEnvironmentVariables();
    public static IDictionary ОтриматиЗмінниОточення(EnvironmentVariableTarget ціль) => System.Environment.GetEnvironmentVariables(ціль);
    public static string ОтриматиШляхПапки(СпеціальнаПапка папка) => System.Environment.GetFolderPath((Environment.SpecialFolder)(int)(папка));
    public static string ОтриматиШляхПапки(СпеціальнаПапка папка, ПараметриСпеціальноїПапки параметр) => System.Environment.GetFolderPath((Environment.SpecialFolder)(int)(папка), (Environment.SpecialFolderOption)(int)(параметр));
    public static string[] ОтриматиЛогічніДиски() => System.Environment.GetLogicalDrives();
    public static void ВстановитиЗміннуОточення(string змінна, string значення) => System.Environment.SetEnvironmentVariable(змінна, значення);
    public static void ВстановитиЗміннуОточення(string змінна, string значення, EnvironmentVariableTarget ціль) => System.Environment.SetEnvironmentVariable(змінна, значення, ціль);
    public enum СпеціальнаПапка
    {
        РобочийСтіл = 0,
        Програми = 2,
        МоїДокументи = 5,
        Персональне = 5,
        Улюблені = 6,
        Автозапуск = 7,
        Останні = 8,
        ВідправитиДо = 9,
        СтартовеМеню = 11,
        МояМузика = 13,
        МоєВідео = 14,
        ПапкаРобочогоСтола = 16,
        МійКомпьютер = 17,
        МережевіЯрлики = 19,
        Шрифти = 20,
        Шаблони = 21,
        СпільнеСтартовеМеню = 22,
        СпільніПрограми = 23,
        СпільнийАвтозапуск = 24,
        ПапкаСпільногоРобочогоСтола = 25,
        ДаніАплікацій = 26,
        ЯрликиПрінтерів = 27,
        ЛокальніДаніАплікацій = 28,
        КешІнтернету = 32,
        Кукі = 33,
        Історія = 34,
        СпільніДаніАплікацій = 35,
        Windows = 36,
        Система = 37,
        ПрограмніФайли = 38,
        МоїМалюнки = 39,
        ПрофільКористувача = 40,
        СистемаX86 = 41,
        ПрограмніФайлиX86 = 42,
        СпільніПрограмніФайли = 43,
        СпільніПрограмніФайлиX86 = 44,
        СпільніШаблони = 45,
        СпільніДокументи = 46,
        СпільніАдміністративніІнструменти = 47,
        АдміністративніІнструменти = 48,
        СпільнаМузика = 53,
        СпільніМалюнки = 54,
        СпільнєВідео = 55,
        Ресурси = 56,
        ЛокалізованіРесурси = 57,
        СпільніПосиланняOem = 58,
        ЗаписCD = 59
    }
    public enum ПараметриСпеціальноїПапки
    {
        Ніяких = 0,
        НеПеревіряти = 16384,
        Створити = 32768
    }
}
