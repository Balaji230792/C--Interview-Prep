namespace CBAInterviewPrep.DesignPatterns.Creational
{
    sealed class SingletonLazyImp
    {
        // Private Field to initialize the Singleton instance
        private static readonly Lazy<SingletonLazyImp> _instance = new(new SingletonLazyImp());
        // Public static propety to access the private instance
        public static SingletonLazyImp Instance => _instance.Value;

        // Private Constructor So that object cannot be initialized outside the Class
        private SingletonLazyImp()
        {
            
        }
    }
}
