namespace CBAInterviewPrep.OOPS
{
    interface BasicCalc
    {
        public int add(int a, int b);
        public int subtract(int a, int b);
    }

    abstract class ComplexCalc
    {
        public abstract int multiply(int a, int b);

        public int divide(int a, int b)
        {
            return a / b;
        }
    }
    internal class Abstraction : ComplexCalc, BasicCalc
    {

        int BasicCalc.add(int a, int b)
        {
            return a + b;
        }
        int BasicCalc.subtract(int a, int b)
        {
            return a / b;
        }

        public override int multiply(int a, int b)
        {
            return a * b;
        }

        
    }
}
