namespace PR16
{
    public class CoinInsertedState : ICoffeeState
    {
        public void InsertCoin(CoffeeMachine machine)
        {
            machine.SetAction("Монета вже внесена.");
        }

        public void SelectDrink(CoffeeMachine machine)
        {
            if (string.IsNullOrWhiteSpace(machine.SelectedDrink))
            {
                machine.SetAction("Оберіть напій зі списку.");
                return;
            }

            machine.SetAction($"Обрано напій: {machine.SelectedDrink}. Починається приготування.");
            machine.SetState(new PreparingDrinkState());
        }

        public void DispenseDrink(CoffeeMachine machine)
        {
            machine.SetAction("Напій ще не готовий.");
        }

        public string GetStateName()
        {
            return "Монета внесена";
        }
    }
}