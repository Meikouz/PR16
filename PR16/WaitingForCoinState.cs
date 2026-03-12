namespace PR16
{
    public class WaitingForCoinState : ICoffeeState
    {
        public void InsertCoin(CoffeeMachine machine)
        {
            machine.SetAction("Монету внесено. Тепер можна обрати напій.");
            machine.SetState(new CoinInsertedState());
        }

        public void SelectDrink(CoffeeMachine machine)
        {
            machine.SetAction("Спочатку внесіть монету.");
        }

        public void DispenseDrink(CoffeeMachine machine)
        {
            machine.SetAction("Неможливо видати напій без оплати.");
        }

        public string GetStateName()
        {
            return "Очікує монету";
        }
    }
}