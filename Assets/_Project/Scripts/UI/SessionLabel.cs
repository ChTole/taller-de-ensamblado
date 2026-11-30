using AssemblyWorkshop.Common;
using AssemblyWorkshop.Simulation;
using TMPro;
using UnityEngine;

namespace AssemblyWorkshop.UI
{
    /// <summary>
    /// Shows the alias of the telemetry session, or a notice if none could be created.
    /// Refreshes each time it is shown, so it can live inside a panel that opens and closes.
    /// </summary>
    [DisallowMultipleComponent]
    public class SessionLabel : MonoBehaviour
    {
        [SerializeField] private TMP_Text text;

        [Tooltip("Text with the alias. {0}: alias.")]
        [SerializeField, TextArea] private string format = "Sesión iniciada como: <b>{0}</b>";

        [Tooltip("Text when there is no session, e.g. without connection.")]
        [SerializeField, TextArea] private string noSessionText = "Sin conexión con Bitácora: esta sesión no se registra.";

        private void Awake()
        {
            if (!Guard.Required(text, nameof(text), this))
            {
                enabled = false;
            }
        }

        private void OnEnable()
        {
            string alias = SimulationContext.SessionAlias;
            text.text = string.IsNullOrEmpty(alias) ? noSessionText : string.Format(format, alias);
        }
    }
}
