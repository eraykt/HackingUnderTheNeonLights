using System;
using UnityEngine;

namespace HUL.Bar
{
    public class BarCustomerFSM
    {
        public BarCustomerState CurrentState { get; private set; }

        private readonly BarCustomer customer;

        public BarCustomerFSM(BarCustomer customer)
        {
            this.customer = customer;
            CurrentState = BarCustomerState.Idle;
        }

        public void ChangeState(BarCustomerState newState)
        {
            if (CurrentState == newState) return;

            ExitState(CurrentState);
            CurrentState = newState;
            EnterState(newState);
        }
        
        private void EnterState(BarCustomerState state)
        {
            switch (state)
            {
                case BarCustomerState.WalkingToChair:
                    break;
                case BarCustomerState.Seated:
                    customer.BeginInteraction();
                    break;
                case BarCustomerState.Ordered:
                    break;
                case BarCustomerState.Served:
                    customer.ReactToDrink();
                    break;
                case BarCustomerState.Leaving:
                    customer.StandUpAndLeave();
                    break;
            }
        }

        private void ExitState(BarCustomerState state)
        {
            // Clean up or transition logic
        }
    }
    
    public enum BarCustomerState
    {
        Idle,
        WalkingToChair,
        Seated,
        Ordered,
        Served,
        Leaving
    }

}