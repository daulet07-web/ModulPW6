// Pattern стратегия

public interface ICostCalculationStrategy
{

    decimal CalculateCost(decimal baseCost, int numberOfPeope, TravelClassLevel classLevel, int discount);
}

public enum TravelClassLevel
{
    Economy,
    Business,
    FirstClass,
    Luxury
}

public class PlaneCostCalculationStrategy : ICostCalculationStrategy
{

    public decimal CalculateCost(decimal baseCost, int numberOfPeope, TravelClassLevel classLevel, int discount)
    {
        decimal cost = baseCost * 1.5m;

        if (classLevel == TravelClassLevel.Business)
        {
            cost *= 1.4m;
        }
        else if (classLevel == TravelClassLevel.FirstClass)
        {
            cost *= 1.6m;
        }
        else if (classLevel == TravelClassLevel.Luxury)
        {
            cost *= 1.8m;
        }
        cost -= discount;
        return cost * numberOfPeope;
    }
}

public class TrainCostCalculationStrategy : ICostCalculationStrategy
{
    public decimal CalculateCost(decimal baseCost, int numberOfPeope, TravelClassLevel classLevel, int discount)
    {
        decimal cost = baseCost * 1.2m;
        if (classLevel == TravelClassLevel.Business)
        {
            cost *= 1.4m;
        }
        else if (classLevel == TravelClassLevel.FirstClass)
        {
            cost *= 1.6m;
        }
        else if (classLevel == TravelClassLevel.Luxury)
        {
            cost *= 1.8m;
        }
        cost -= discount;
        return cost * numberOfPeope;
    }
}

public class BusCostCalculationStrategy : ICostCalculationStrategy
{
    public decimal CalculateCost(decimal baseCost, int numberOfPeope, TravelClassLevel classLevel, int discount)
    {
        decimal cost = baseCost;
        if (classLevel == TravelClassLevel.Business)
        {
            cost *= 1.4m;
        }
        else if (classLevel == TravelClassLevel.FirstClass)
        {
            cost *= 1.6m;
        }
        else if (classLevel == TravelClassLevel.Luxury)
        {
            cost *= 1.8m;
        }
        cost -= discount;
        return cost * numberOfPeope;
    }

}

public class TravelBookingContext
{
    private ICostCalculationStrategy _costCalculationStrategy;
    public void SetCostCalculationStrategy(ICostCalculationStrategy costCalculationStrategy)
    {
        _costCalculationStrategy = costCalculationStrategy;
    }


    public decimal CalculateTotalCost(decimal baseCost, int numberOfPeope, TravelClassLevel classLevel, int discount)
    {
        if (_costCalculationStrategy == null)
        {
            throw new InvalidOperationException("Cost calculation strategy is not set.");
        }
        return _costCalculationStrategy.CalculateCost(baseCost, numberOfPeope, classLevel, discount);
    }

}



//class Program
//{
//    static void Main()
//    {
//        while (true)
//        {
//            Console.WriteLine("Введите количество пассажиров: ");
//            int numberOfPeope = int.Parse(Console.ReadLine());

//            Console.WriteLine("ВЫБЕРИТЕ ТИП ТРАНСПОРТА");
//            Console.WriteLine("0. ВЫХОД");
//            Console.WriteLine("1. САМОЛЁТ");
//            Console.WriteLine("2. ПОЕЗД");
//            Console.WriteLine("3. YUTONG или GOLDEN DRAGON");
//            string choice = Console.ReadLine();
//            ICostCalculationStrategy costCalculationStrategy = null;

//            switch (choice)
//            {
//                case "0":
//                    return;
//                case "1":
//                    costCalculationStrategy = new PlaneCostCalculationStrategy();
//                    break;
//                case "2":
//                    costCalculationStrategy = new TrainCostCalculationStrategy();
//                    break;
//                case "3":
//                    costCalculationStrategy = new BusCostCalculationStrategy();
//                    break;
//                default:
//                    Console.WriteLine("Неверный выбор. Пожалуйста, попробуйте снова.");
//                    continue;
//            }

//            if (costCalculationStrategy != null)
//            {
//                TravelBookingContext context = new TravelBookingContext();
//                context.SetCostCalculationStrategy(costCalculationStrategy);
//                decimal totalCost = context.CalculateTotalCost(100m, numberOfPeope, TravelClassLevel.Business, 10);
//                Console.WriteLine($"Общая стоимость: {totalCost} USD");
//            }
//        }
//    }
//}
// pattern наблюдатель
public interface IObserver
{
    void Update(string message);
}
public interface ISubject
{
    void Attach(string stockSymbol, IObserver observer);
    void Detach(string stockSymbol, IObserver observer);
    void Notify(string stockSymbol, decimal price);
}
public class StockExchange : ISubject
{
    private Dictionary<string, List<IObserver>> _stockObservers = new Dictionary<string, List<IObserver>>();

    public void Attach(string stockSymbol, IObserver observer)
    {
        if (!_stockObservers.ContainsKey(stockSymbol))
        {
            _stockObservers[stockSymbol] = new List<IObserver>();
        }
        _stockObservers[stockSymbol].Add(observer);
    }
    public void Detach(string stockSymbol, IObserver observer)
    {
        if (_stockObservers.ContainsKey(stockSymbol))
        {
            _stockObservers[stockSymbol].Remove(observer);
        }
    }
    public void Notify(string stockSymbol, decimal price)
    {
        if (_stockObservers.ContainsKey(stockSymbol))
        {
            string message = $"{stockSymbol}: {price} USD";
            foreach (var observer in _stockObservers[stockSymbol])
            {
                observer.Update(message);
            }
        }
    }

}

public class Trader : IObserver
{
    private string _name;
    public Trader(string name)
    {
        _name = name;
    }
    public void Update(string message)
    {
        Console.WriteLine($"{_name} received stock update: {message}");
    }
}
public class TradingBot : IObserver
{
    private string _name;
    public TradingBot(string name)
    {
        _name = name;
    }
    public void Update(string message)
    {
        Console.WriteLine($"{_name} received stock update: {message}");
    }
}


//public class Client
//{
//    static void Main()
//    {
//        StockExchange stockExchange = new StockExchange();
//        Trader trader1 = new Trader("yerassyl");
//        Trader trader2 = new Trader("nurdaulet");
//        TradingBot tradingBot = new TradingBot("TraderBot");
//        stockExchange.Attach("AAPL", trader1);
//        stockExchange.Attach("AAPL", tradingBot);
//        stockExchange.Attach("GOOGL", trader2);
//        stockExchange.Notify("AAPL", 150.25m);
//        stockExchange.Notify("GOOGL", 2800.50m);
//    }
//}