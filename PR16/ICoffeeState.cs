namespace PR16
{
    public interface ICoffeeState
    {
        void InsertCoin(CoffeeMachine machine);
        void SelectDrink(CoffeeMachine machine);
        void DispenseDrink(CoffeeMachine machine);
        string GetStateName();
    }
}