using System;
using System.IO;
using System.Text;

namespace Система;

public static class Консоль
{
    public static ConsoleColor ФоновийКолір { get => System.Console.BackgroundColor; set => System.Console.BackgroundColor = value; }
    public static int ВисотаБуфера { get => System.Console.BufferHeight; set => System.Console.BufferHeight = value; }
    public static int ШиринаБуфера { get => System.Console.BufferWidth; set => System.Console.BufferWidth = value; }
    public static bool БлокЗагол => System.Console.CapsLock;
    public static int ЛівоКурсора { get => System.Console.CursorLeft; set => System.Console.CursorLeft = value; }
    public static int РозмірКурсора { get => System.Console.CursorSize; set => System.Console.CursorSize = value; }
    public static int ВерхКурсора { get => System.Console.CursorTop; set => System.Console.CursorTop = value; }
    public static bool КурсорВидим { get => System.Console.CursorVisible; set => System.Console.CursorVisible = value; }
    public static TextWriter Помилка => System.Console.Error;
    public static ConsoleColor КолірПередньогоФону { get => System.Console.ForegroundColor; set => System.Console.ForegroundColor = value; }
    public static TextReader Вхід => System.Console.In;
    public static Encoding КодировкаВходу { get => System.Console.InputEncoding; set => System.Console.InputEncoding = value; }
    public static bool ПомилкаПеренаправлена => System.Console.IsErrorRedirected;
    public static bool ВхідПеренаправлен => System.Console.IsInputRedirected;
    public static bool ВивідПеренаправлен => System.Console.IsOutputRedirected;
    public static bool КнопкаДоступна => System.Console.KeyAvailable;
    public static int НайбільшаВисотаВікна => System.Console.LargestWindowHeight;
    public static int НайбільшаШиринаВікна => System.Console.LargestWindowWidth;
    public static bool БлокЦифр => System.Console.NumberLock;
    public static TextWriter Вивід => System.Console.Out;
    public static Encoding КодировкаВиводу { get => System.Console.OutputEncoding; set => System.Console.OutputEncoding = value; }
    public static string Заголовок { get => System.Console.Title; set => System.Console.Title = value; }
    public static bool ОброблятиControlCЯкВхід { get => System.Console.TreatControlCAsInput; set => System.Console.TreatControlCAsInput = value; }
    public static int ВисотаВікна { get => System.Console.WindowHeight; set => System.Console.WindowHeight = value; }
    public static int ЛівоВікна { get => System.Console.WindowLeft; set => System.Console.WindowLeft = value; }
    public static int ВерхВікна { get => System.Console.WindowTop; set => System.Console.WindowTop = value; }
    public static int ШиринаВікна { get => System.Console.WindowWidth; set => System.Console.WindowWidth = value; }
    public static event ConsoleCancelEventHandler КнопкаВідміниНатиснена
    {
        add { System.Console.CancelKeyPress += value; }
        remove { System.Console.CancelKeyPress -= value; }
    }
    public static void Гудок() => System.Console.Beep();
    public static void Гудок(int частота, int тривалість) => System.Console.Beep(частота, тривалість);
    public static void Очистити() => System.Console.Clear();
    public static void ПереміститиОбластьБуфера(int джерелоЛіво, int джерелоВерх, int джерелоШиріна, int джерелоВисота, int одержувачЛіво, int одержувачВерх) => System.Console.MoveBufferArea(джерелоЛіво, джерелоВерх, джерелоШиріна, джерелоВисота, одержувачЛіво, одержувачВерх);
    public static void ПереміститиОбластьБуфера(int джерелоЛіво, int джерелоВерх, int джерелоШиріна, int джерелоВисота, int одержувачЛіво, int одержувачВерх, char джерелоСимвол, ConsoleColor джерелоПередКолір, ConsoleColor джерелоФонКолір) => System.Console.MoveBufferArea(джерелоЛіво, джерелоВерх, джерелоШиріна, джерелоВисота, одержувачЛіво, одержувачВерх, джерелоСимвол, джерелоПередКолір, джерелоФонКолір);
    public static Stream ВідкритиСтандартнуПомилку() => System.Console.OpenStandardError();
    public static Stream ВідкритиСтандартнуПомилку(int розмірБуфера) => System.Console.OpenStandardError(розмірБуфера);
    public static Stream ВідкритиСтандартнийВхід() => System.Console.OpenStandardInput();
    public static Stream ВідкритиСтандартнийВхід(int розмірБуфера) => System.Console.OpenStandardInput(розмірБуфера);
    public static Stream ВідкритиСтандартнийВихід() => System.Console.OpenStandardOutput();
    public static Stream ВідкритиСтандартнийВихід(int розмірБуфера) => System.Console.OpenStandardOutput(розмірБуфера);
    public static int Прочитати() => System.Console.Read();
    public static ConsoleKeyInfo ПрочитатиКнопку() => System.Console.ReadKey();
    public static ConsoleKeyInfo ПрочитатиКнопку(bool перехопити) => System.Console.ReadKey(перехопити);
    public static string ПрочитатиРядок() => System.Console.ReadLine();
    public static void СброситиКолір() => System.Console.ResetColor();
    public static void ВстановитиРозмірБуфера(int ширина, int висота) => System.Console.SetBufferSize(ширина, висота);
    public static void ВстановитиПозиціюКурсора(int ліво, int верх) => System.Console.SetCursorPosition(ліво, верх);
    public static void ВстановитиПомилку(TextWriter новаПомилка) => System.Console.SetError(новаПомилка);
    public static void ВстановитиВхід(TextReader новийВхід) => System.Console.SetIn(новийВхід);
    public static void ВстановитиВивід(TextWriter новийВивід) => System.Console.SetOut(новийВивід);
    public static void ВстановитиПозиціюВікна(int ліво, int верх) => System.Console.SetWindowPosition(ліво, верх);
    public static void ВстановитиРазмірВікна(int ширина, int висота) => System.Console.SetWindowSize(ширина, висота);
    public static void Написати(bool значення) => System.Console.Write(значення);
    public static void Написати(char значення) => System.Console.Write(значення);
    public static void Написати(char[] буфер) => System.Console.Write(буфер);
    public static void Написати(char[] буфер, int індекс, int кількість) => System.Console.Write(буфер, індекс, кількість);
    public static void Написати(decimal значення) => System.Console.Write(значення);
    public static void Написати(double значення) => System.Console.Write(значення);
    public static void Написати(int значення) => System.Console.Write(значення);
    public static void Написати(long значення) => System.Console.Write(значення);
    public static void Написати(object значення) => System.Console.Write(значення);
    public static void Написати(float значення) => System.Console.Write(значення);
    public static void Написати(string значення) => System.Console.Write(значення);
    public static void Написати(string формат, object арг0) => System.Console.Write(формат, арг0);
    public static void Написати(string формат, object арг0, object арг1) => System.Console.Write(формат, арг0, арг1);
    public static void Написати(string формат, object арг0, object арг1, object арг2) => System.Console.Write(формат, арг0, арг1, арг2);
    public static void Написати(string формат, params object[] арг) => System.Console.Write(формат, арг);
    public static void Написати(uint значення) => System.Console.Write(значення);
    public static void Написати(ulong значення) => System.Console.Write(значення);
    public static void НаписатиРядок() => System.Console.WriteLine();
    public static void НаписатиРядок(bool значення) => System.Console.WriteLine(значення);
    public static void НаписатиРядок(char значення) => System.Console.WriteLine(значення);
    public static void НаписатиРядок(char[] буфер) => System.Console.WriteLine(буфер);
    public static void НаписатиРядок(char[] буфер, int індекс, int кількість) => System.Console.WriteLine(буфер, індекс, кількість);
    public static void НаписатиРядок(decimal значення) => System.Console.WriteLine(значення);
    public static void НаписатиРядок(double значення) => System.Console.WriteLine(значення);
    public static void НаписатиРядок(int значення) => System.Console.WriteLine(значення);
    public static void НаписатиРядок(long значення) => System.Console.WriteLine(значення);
    public static void НаписатиРядок(object значення) => System.Console.WriteLine(значення);
    public static void НаписатиРядок(float значення) => System.Console.WriteLine(значення);
    public static void НаписатиРядок(string значення) => System.Console.WriteLine(значення);
    public static void НаписатиРядок(string формат, object арг0) => System.Console.WriteLine(формат, арг0);
    public static void НаписатиРядок(string формат, object арг0, object арг1) => System.Console.WriteLine(формат, арг0, арг1);
    public static void НаписатиРядок(string формат, object арг0, object арг1, object арг2) => System.Console.WriteLine(формат, арг0, арг1, арг2);
    public static void НаписатиРядок(string формат, params object[] арг) => System.Console.WriteLine(формат, арг);
    public static void НаписатиРядок(uint значення) => System.Console.WriteLine(значення);
    public static void НаписатиРядок(ulong значення) => System.Console.WriteLine(значення);
}
