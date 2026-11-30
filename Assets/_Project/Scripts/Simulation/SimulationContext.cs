using UnityEngine;

namespace AssemblyWorkshop.Simulation
{
    /// <summary>
    /// Data passed between scenes: the furniture chosen in the menu, the result of the last assembly
    /// for the feedback scene, and the telemetry session, so it can be shown even after it is closed.
    /// </summary>
    public static class SimulationContext
    {
        public static FurnitureDefinition SelectedFurniture { get; set; }
        public static AssemblyResult LastResult { get; set; }

        /// <summary>Alias of the current or last session. Null if no session could be created.</summary>
        public static string SessionAlias { get; set; }

        /// <summary>Address of the current or last session on the dashboard. Null if there is none.</summary>
        public static string SessionUrl { get; set; }

        // Clears the data when entering Play Mode, also with Domain Reload disabled
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            SelectedFurniture = null;
            LastResult = null;
            SessionAlias = null;
            SessionUrl = null;
        }
    }
}
