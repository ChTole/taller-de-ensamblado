using AssemblyWorkshop.Common;
using AssemblyWorkshop.Simulation;
using Bitacora;
using UnityEngine;

namespace AssemblyWorkshop.Telemetry
{
    /// <summary>
    /// Starts a Bitácora session. Assign it to SimulationLauncher in the main menu and feedback scenes.
    /// Publishes the alias and the dashboard address of the session in SimulationContext, for the UI.
    /// </summary>
    [DisallowMultipleComponent]
    public class BitacoraSessionStarter : SessionStarter
    {
        [Tooltip("Maximum seconds to wait for a previous session to finish before starting a new one.")]
        [SerializeField, Min(0f)] private float finishTimeoutSeconds = 5f;

        [Tooltip("Address of a session on the dashboard. {simulation}: simulation id, {session}: session id. Empty: no link.")]
        [SerializeField] private string sessionUrlFormat = "https://bitacora-tablero.netlify.app/{simulation}/sesiones/{session}";

        public override async Awaitable<bool> StartSessionAsync()
        {
            // A new attempt never shows the data of the previous session
            Publish(null);

            SessionManager session = SessionManager.Instance;
            if (session == null)
            {
                Guard.Warning(this, "Bitácora was not found: add its object to the scene.");
                return false;
            }

            // When retrying from the feedback scene, the previous session may still be finishing
            float waitUntil = Time.unscaledTime + finishTimeoutSeconds;
            while (session.HasActiveSession && session.IsFinishing && Time.unscaledTime < waitUntil)
            {
                await Awaitable.NextFrameAsync();
            }

            if (session.HasActiveSession)
            {
                if (session.IsFinishing)
                {
                    Guard.Warning(this, "The previous session is still finishing.");
                    return false;
                }

                Publish(session.Current);
                return true;
            }

            SessionInfo info = await session.StartSessionAsync();
            Publish(info);
            return info != null;
        }

        private void Publish(SessionInfo info)
        {
            SimulationContext.SessionAlias = info?.Alias;
            SimulationContext.SessionUrl = info != null ? BuildUrl(info.SessionId) : null;
        }

        private string BuildUrl(string sessionId)
        {
            if (string.IsNullOrWhiteSpace(sessionUrlFormat) || string.IsNullOrEmpty(sessionId))
            {
                return null;
            }

            BitacoraConfig config = AppManager.Instance != null ? AppManager.Instance.Config : null;
            string simulationId = config != null ? config.SimulationId : string.Empty;

            return sessionUrlFormat
                .Replace("{simulation}", System.Uri.EscapeDataString(simulationId ?? string.Empty))
                .Replace("{session}", System.Uri.EscapeDataString(sessionId));
        }
    }
}
