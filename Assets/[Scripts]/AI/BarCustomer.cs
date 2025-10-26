using HUL.Information;
using UnityEngine;

namespace HUL.Bar
{
    public class BarCustomer : AIAgent
    {
        private BarChair assignedChair;
        private BarCustomerInteraction interaction;
        private CocktailRecipe assignedRecipe;

        public BarCustomerFSM stateMachine { get; private set; }

        public CocktailRecipe GetRecipe => assignedRecipe;

        private Timer reactionTimer;

        protected override void Awake()
        {
            base.Awake();
            interaction = GetComponent<BarCustomerInteraction>();
            stateMachine = new BarCustomerFSM(this);
            reactionTimer = new Timer(
                Random.Range(5.0f, 10.0f),
                () => stateMachine.ChangeState(BarCustomerState.Leaving),
                true);
        }

        protected override void Update()
        {
            base.Update();

            if (stateMachine.CurrentState == BarCustomerState.Ordered)
            {
                if (CocktailManager.Instance.currentCocktailHolder)
                {
                    interaction.canShowTooltip = true;
                }
                else if (interaction.canShowTooltip && !CocktailManager.Instance.currentCocktailHolder)
                {
                    interaction.canShowTooltip = false;
                }
            }

            reactionTimer.Tick();
        }

        public void SetChair(BarChair chair)
        {
            assignedChair = chair;
            Vector2 chairPos = assignedChair.Sit(this);
            stateMachine.ChangeState(BarCustomerState.WalkingToChair);

            MoveTo(chairPos.ToVector3(), () =>
            {
                agent.enabled = false;
                transform.position = chairPos.ToVector3(transform.position.y + 0.5f);
                transform.rotation = Quaternion.LookRotation(assignedChair.transform.forward);
                stateMachine.ChangeState(BarCustomerState.Seated);
            });
        }

        public void BeginInteraction()
        {
            interaction.InitializeInteraction(this);
        }

        public void SetRecipe(CocktailRecipe recipe)
        {
            assignedRecipe = recipe;
        }

        public void ReceiveDrink(CocktailManager.CocktailInstance drink)
        {
            int point = CocktailManager.Instance.CalculateScore(assignedRecipe, drink);
            CocktailManager.Instance.ClearCurrentCocktailInstance();
            BarInformationManager.Instance.RemoveCustomerOrder(assignedRecipe);
            
            Debug.Log(gameObject.name + ": " + point);
            stateMachine.ChangeState(BarCustomerState.Served);
        }

        public void ReactToDrink()
        {
            reactionTimer.ResetTimer();
        }

        public void StandUpAndLeave()
        {
            agent.enabled = true;
            assignedChair.Leave();
            CustomerSpawner.Instance.DespawnCustomer(this);
        }
    }
}