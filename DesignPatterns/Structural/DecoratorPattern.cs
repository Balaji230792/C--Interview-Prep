using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CBAInterviewPrep.DesignPatterns.Structural
{
    internal class DecoratorPattern
    {
    }

    public interface ICoffee
    {
        public string getDescription();
        public double getCoffeeCost();
    }

    public class SimpleCoffee : ICoffee
    {

        public string getDescription()
        {
            return "Plain Coffee";
        }

        public double getCoffeeCost()
        {
            return 1.5;
        }
    }

    public abstract class CoffeeDecorator : ICoffee
    {
        protected readonly ICoffee _coffee;
        public CoffeeDecorator(ICoffee coffee) => _coffee = coffee;

        public virtual string getDescription() => _coffee.getDescription();
        public virtual double getCoffeeCost() => _coffee.getCoffeeCost();
    }

    public class MilkDecorator : CoffeeDecorator
    {
        public MilkDecorator(ICoffee coffee): base(coffee)
        {
            
        }

        public override string getDescription()
        {
            return base.getDescription() + ", with milk";
        }

        public override double getCoffeeCost()
        {
            return base.getCoffeeCost() + 1.5;
        }
    }
    public class SugarDecorator : CoffeeDecorator
    {
        public SugarDecorator(ICoffee coffee) : base(coffee)
        {

        }

        public override string getDescription()
        {
            return base.getDescription() + ", with sugar";
        }

        public override double getCoffeeCost()
        {
            return base.getCoffeeCost() + 1.5;
        }
    }
}
