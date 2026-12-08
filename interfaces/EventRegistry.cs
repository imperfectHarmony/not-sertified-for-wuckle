namespace NefariousWuckleMod.Functions
{
    public static class EventRegistry
    {
        private static readonly List<Action> Registrations = new();

        public static void Add(Action registration)
        {
            Registrations.Add(registration);
        }

        public static void RegisterAll()
        {
            foreach (Action registration in Registrations)
                registration();

            Registrations.Clear();
        }
    }
}
