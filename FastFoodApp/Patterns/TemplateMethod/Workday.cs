namespace FastFoodApp.Patterns.TemplateMethod
{
    public abstract class WorkDay
    {
        public void RunDay()
        {
            MorningPreparation();
            LunchService();
            EveningReport();
        }

        protected abstract void MorningPreparation();
        protected abstract void LunchService();
        protected abstract void EveningReport();
    }
}