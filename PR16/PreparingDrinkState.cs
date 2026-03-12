namespace PR16
{
    public class PreparingDrinkState : ICoffeeState
    {
        public void InsertCoin(CoffeeMachine machine)
        {
            machine.SetAction("Зачекайте, напій уже готується.");
        }

        public void SelectDrink(CoffeeMachine machine)
        {
            machine.SetAction("Напій уже обрано та готується.");
        }

        public void DispenseDrink(CoffeeMachine machine)
        {
            machine.SetAction($"Напій \"{machine.SelectedDrink}\" готовий. Видача напою.");
            machine.SetState(new DispensingDrinkState());
        }

        public string GetStateName()
        {
            return "Приготування напою";
        }
    }
}