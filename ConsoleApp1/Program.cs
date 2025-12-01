using System;
using System.Collections.Generic;

namespace PatternsDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Menu.Run();
        }
    }

    public static class Menu
    {
        public static void Run()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("Структурные паттерны:");
                Console.WriteLine("1) Adapter");
                Console.WriteLine("2) Bridge");
                Console.WriteLine("3) Composite");
                Console.WriteLine("4) Decorator");
                Console.WriteLine("5) Facade");
                Console.WriteLine("6) Flyweight");
                Console.WriteLine("7) Proxy");
                Console.WriteLine("0) Выход");
                Console.Write("Ваш выбор: ");

                var choice = Console.ReadLine();

                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        AdapterDemo.Run();
                        break;
                    case "2":
                        BridgeDemo.Run();
                        break;
                    case "3":
                        CompositeDemo.Run();
                        break;
                    case "4":
                        DecoratorDemo.Run();
                        break;
                    case "5":
                        FacadeDemo.Run();
                        break;
                    case "6":
                        FlyweightDemo.Run();
                        break;
                    case "7":
                        ProxyDemo.Run();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Неверный ввод. Попробуйте ещё раз.");
                        break;
                }
            }
        }
    }

    // ======================= 1. ADAPTER =======================

    // Целевой интерфейс
    public interface ILogger
    {
        void Log(string message);
    }

    // Существующий класс с неудобным интерфейсом
    public class OldFileLogger
    {
        public void WriteToFile(string text)
        {
            Console.WriteLine($"[OldFileLogger] {text}");
        }
    }

    // Адаптер
    public class LoggerAdapter : ILogger
    {
        private readonly OldFileLogger _oldLogger;

        public LoggerAdapter(OldFileLogger oldLogger)
        {
            _oldLogger = oldLogger;
        }

        public void Log(string message)
        {
            _oldLogger.WriteToFile(message);
        }
    }

    public static class AdapterDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== Adapter ===");
            ILogger logger = new LoggerAdapter(new OldFileLogger());
            logger.Log("Сообщение через адаптер");
        }
    }

    // ======================= 2. BRIDGE =======================

    // Реализация
    public interface IMessageSender
    {
        void Send(string subject, string body);
    }

    public class EmailSender : IMessageSender
    {
        public void Send(string subject, string body)
        {
            Console.WriteLine($"[EMAIL] {subject}: {body}");
        }
    }

    public class SmsSender : IMessageSender
    {
        public void Send(string subject, string body)
        {
            Console.WriteLine($"[SMS] {subject}: {body}");
        }
    }

    // Абстракция
    public abstract class Message
    {
        protected readonly IMessageSender _sender;

        protected Message(IMessageSender sender)
        {
            _sender = sender;
        }

        public abstract void Send(string text);
    }

    public class ErrorMessage : Message
    {
        public ErrorMessage(IMessageSender sender) : base(sender) { }

        public override void Send(string text)
        {
            _sender.Send("Error", text);
        }
    }

    public class InfoMessage : Message
    {
        public InfoMessage(IMessageSender sender) : base(sender) { }

        public override void Send(string text)
        {
            _sender.Send("Info", text);
        }
    }

    public static class BridgeDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== Bridge ===");
            Message errorByEmail = new ErrorMessage(new EmailSender());
            errorByEmail.Send("Disk is full");

            Message infoBySms = new InfoMessage(new SmsSender());
            infoBySms.Send("Backup completed");
        }
    }

    // ======================= 3. COMPOSITE =======================

    public abstract class FileSystemItem
    {
        public string Name { get; }

        protected FileSystemItem(string name)
        {
            Name = name;
        }

        public abstract void Display(string indent = "");
    }

    public class FileItem : FileSystemItem
    {
        public FileItem(string name) : base(name) { }

        public override void Display(string indent = "")
        {
            Console.WriteLine($"{indent}- File: {Name}");
        }
    }

    public class DirectoryItem : FileSystemItem
    {
        private readonly List<FileSystemItem> _children = new();

        public DirectoryItem(string name) : base(name) { }

        public void Add(FileSystemItem item) => _children.Add(item);

        public override void Display(string indent = "")
        {
            Console.WriteLine($"{indent}+ Dir: {Name}");
            foreach (var child in _children)
            {
                child.Display(indent + "  ");
            }
        }
    }

    public static class CompositeDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== Composite ===");
            var root = new DirectoryItem("root");
            root.Add(new FileItem("readme.txt"));

            var images = new DirectoryItem("images");
            images.Add(new FileItem("logo.png"));
            images.Add(new FileItem("banner.jpg"));

            root.Add(images);

            root.Display();
        }
    }

    // ======================= 4. DECORATOR =======================

    public interface IDrink
    {
        string GetDescription();
        decimal GetCost();
    }

    public class Coffee : IDrink
    {
        public string GetDescription() => "Coffee";
        public decimal GetCost() => 2.0m;
    }

    public abstract class DrinkDecorator : IDrink
    {
        protected readonly IDrink _inner;

        protected DrinkDecorator(IDrink inner)
        {
            _inner = inner;
        }

        public abstract string GetDescription();
        public abstract decimal GetCost();
    }

    public class SugarDecorator : DrinkDecorator
    {
        public SugarDecorator(IDrink inner) : base(inner) { }

        public override string GetDescription() => _inner.GetDescription() + ", sugar";
        public override decimal GetCost() => _inner.GetCost() + 0.2m;
    }

    public class MilkDecorator : DrinkDecorator
    {
        public MilkDecorator(IDrink inner) : base(inner) { }

        public override string GetDescription() => _inner.GetDescription() + ", milk";
        public override decimal GetCost() => _inner.GetCost() + 0.5m;
    }

    public static class DecoratorDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== Decorator ===");
            IDrink drink = new Coffee();
            drink = new SugarDecorator(drink);
            drink = new MilkDecorator(drink);

            Console.WriteLine($"{drink.GetDescription()} = {drink.GetCost()}$");
        }
    }

    // ======================= 5. FACADE =======================

    public class Amplifier
    {
        public void On() => Console.WriteLine("Amplifier on");
        public void Off() => Console.WriteLine("Amplifier off");
    }

    public class DvdPlayer
    {
        public void On() => Console.WriteLine("DVD on");
        public void Play(string movie) => Console.WriteLine($"Playing movie: {movie}");
        public void Off() => Console.WriteLine("DVD off");
    }

    public class Lights
    {
        public void Dim() => Console.WriteLine("Lights dimmed");
        public void On() => Console.WriteLine("Lights on");
    }

    public class HomeTheaterFacade
    {
        private readonly Amplifier _amp;
        private readonly DvdPlayer _dvd;
        private readonly Lights _lights;

        public HomeTheaterFacade(Amplifier amp, DvdPlayer dvd, Lights lights)
        {
            _amp = amp;
            _dvd = dvd;
            _lights = lights;
        }

        public void WatchMovie(string movie)
        {
            Console.WriteLine("Get ready to watch a movie...");
            _lights.Dim();
            _amp.On();
            _dvd.On();
            _dvd.Play(movie);
        }

        public void EndMovie()
        {
            Console.WriteLine("Shutting movie theater down...");
            _dvd.Off();
            _amp.Off();
            _lights.On();
        }
    }

    public static class FacadeDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== Facade ===");
            var facade = new HomeTheaterFacade(new Amplifier(), new DvdPlayer(), new Lights());
            facade.WatchMovie("Inception");
            facade.EndMovie();
        }
    }

    // ======================= 6. FLYWEIGHT =======================

    public interface ITreeType
    {
        void Draw(int x, int y);
    }

    public class TreeType : ITreeType
    {
        private readonly string _name;
        private readonly string _color;

        public TreeType(string name, string color)
        {
            _name = name;
            _color = color;
        }

        public void Draw(int x, int y)
        {
            Console.WriteLine($"Drawing {_name} tree of color {_color} at ({x},{y})");
        }
    }

    public class TreeFactory
    {
        private readonly Dictionary<string, ITreeType> _cache = new();

        public ITreeType GetTreeType(string name, string color)
        {
            string key = name + color;
            if (!_cache.ContainsKey(key))
            {
                _cache[key] = new TreeType(name, color);
            }

            return _cache[key];
        }
    }

    public class Tree
    {
        private readonly int _x;
        private readonly int _y;
        private readonly ITreeType _type;

        public Tree(int x, int y, ITreeType type)
        {
            _x = x;
            _y = y;
            _type = type;
        }

        public void Draw() => _type.Draw(_x, _y);
    }

    public static class FlyweightDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== Flyweight ===");
            var factory = new TreeFactory();

            var trees = new List<Tree>
            {
                new Tree(1, 1, factory.GetTreeType("Oak", "Green")),
                new Tree(2, 3, factory.GetTreeType("Oak", "Green")),
                new Tree(5, 7, factory.GetTreeType("Pine", "DarkGreen"))
            };

            foreach (var tree in trees)
                tree.Draw();
        }
    }

    // ======================= 7. PROXY =======================

    public interface IImage
    {
        void Display();
    }

    public class RealImage : IImage
    {
        private readonly string _fileName;

        public RealImage(string fileName)
        {
            _fileName = fileName;
            LoadFromDisk();
        }

        private void LoadFromDisk()
        {
            Console.WriteLine($"Loading image from disk: {_fileName}");
        }

        public void Display()
        {
            Console.WriteLine($"Displaying image: {_fileName}");
        }
    }

    public class ImageProxy : IImage
    {
        private readonly string _fileName;
        private RealImage? _realImage;

        public ImageProxy(string fileName)
        {
            _fileName = fileName;
        }

        public void Display()
        {
            if (_realImage == null)
            {
                _realImage = new RealImage(_fileName); // ленивое создание
            }
            _realImage.Display();
        }
    }

    public static class ProxyDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== Proxy ===");
            IImage image = new ImageProxy("photo.png");
            image.Display(); // первый раз загрузит
            image.Display(); // второй раз без загрузки
        }
    }
}
