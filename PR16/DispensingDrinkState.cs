namespace PR16
{
    public class DispensingDrinkState : ICoffeeState
    {
        public void InsertCoin(CoffeeMachine machine)
        {
            machine.SetAction("Спочатку заберіть поточний напій.");
        }

        public void SelectDrink(CoffeeMachine machine)
        {
            machine.SetAction("Напій уже видається.");
        }

        public void DispenseDrink(CoffeeMachine machine)
        {
            machine.SetAction($"Напій \"{machine.SelectedDrink}\" видано. Автомат повертається в початковий стан.");
            machine.SelectedDrink = "";
            machine.SetState(new WaitingForCoinState());
        }

        public string GetStateName()
        {
            return "Видача напою";
        }
    }
}