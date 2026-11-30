using AssemblyWorkshop.Common;
using AssemblyWorkshop.Simulation;
using UnityEngine;
using UnityEngine.UI;

namespace AssemblyWorkshop.UI
{
    /// <summary>
    /// Opens the page of the last session on the dashboard. Without a session link, the button
    /// and the objects that accompany it (e.g. an explanatory line) are hidden.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Button))]
    public class SessionLinkButton : MonoBehaviour
    {
        [Tooltip("Optional. Objects hidden together with the button when there is no link.")]
        [SerializeField] private GameObject[] hideWithoutLink;

        private Button button;

        private void Awake()
        {
            button = GetComponent<Button>();
        }

        private void OnEnable()
        {
            bool hasLink = !string.IsNullOrEmpty(SimulationContext.SessionUrl);

            if (hideWithoutLink != null)
            {
                foreach (GameObject item in hideWithoutLink)
                {
                    if (item != null)
                    {
                        item.SetActive(hasLink);
                    }
                }
            }

            if (!hasLink)
            {
                gameObject.SetActive(false);
                return;
            }

            button.onClick.AddListener(Open);
        }

        private void OnDisable()
        {
            button.onClick.RemoveListener(Open);
        }

        private void Open()
        {
            string url = SimulationContext.SessionUrl;
            if (string.IsNullOrEmpty(url))
            {
                Guard.Warning(this, "There is no session link to open.");
                return;
            }

            Application.OpenURL(url);
        }
    }
}
