using PR16;
using System;

namespace PR16
{
    public class CoffeeMachine
    {
        public ICoffeeState CurrentState { get; private set; }

        public string SelectedDrink { get; set; } = "";
        public string LastAction { get; private set; } = "Автомат готовий до роботи.";

        public CoffeeMachine()
        {
            CurrentState = new WaitingForCoinState();
        }

        public void SetState(ICoffeeState state)
        {
            CurrentState = state;
        }

        public void SetAction(string action)
        {
            LastAction = action;
        }

        public void InsertCoin()
        {
            CurrentState.InsertCoin(this);
        }

        public void SelectDrink()
        {
            CurrentState.SelectDrink(this);
        }

        public void DispenseDrink()
        {
            CurrentState.DispenseDrink(this);
        }

        public string GetStateName()
        {
            return CurrentState.GetStateName();
        }
    }
}