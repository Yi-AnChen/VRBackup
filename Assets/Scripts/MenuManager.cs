using UnityEngine;
using UnityEngine.UI;

// Add textMeshPro namespace
using TMPro;

public class MenuManager : MonoBehaviour
{
    [Header("References")]
    public StateManagement stateManager;   // Drag your StateManagement here in the Inspector

    [Header("Menu 1: Read-only menu")]
    public GameObject menuReadRoot;        // Root of Menu_Read
    public Button orderNowButton;          // "Order Now!" button

    [Header("Menu 2: Order (five options, single choice)")]
    public GameObject menuOrderRoot;       // Root of Menu_Order (panel with the 5 options)
    public ToggleGroup foodToggleGroup;    // ToggleGroup that contains the 5 food toggles

    [Header("Menu 3: Confirm Yes / No")]
    public GameObject orderConfirmRoot;    // Root of Order_Confirm (Yes/No panel)
    public Toggle yesToggle;               // Menu_Order/Order_Confirm/Yes
    public Toggle noToggle;                // Menu_Order/Order_Confirm/No

    // Optional: name of the CSV file. 
    public string fallbackCsvFileName = "experiment_data.csv";

    private string selectedFoodId = null;

    public TMP_Text debugText;

    private void Start()
    {
        // Register "Order Now!" button
        if (orderNowButton != null)
        {
            orderNowButton.onClick.AddListener(OnOrderNowClicked);
        }

        // Register listeners for each food option (five toggles)
        if (foodToggleGroup != null)
        {
            Toggle[] foodToggles = foodToggleGroup.GetComponentsInChildren<Toggle>();
            foreach (var toggle in foodToggles)
            {
                // Use local variable to avoid closure issue
                Toggle localToggle = toggle;
                localToggle.onValueChanged.AddListener(isOn =>
                {
                    if (isOn)
                    {
                        OnFoodOptionSelected(localToggle);
                    }
                });
            }
        }

        // Initial UI state
        if (menuOrderRoot != null) menuOrderRoot.SetActive(false);
        if (orderConfirmRoot != null) orderConfirmRoot.SetActive(false);

        // Register Yes/No listeners (no extra confirm button)
        if (yesToggle != null)
        {
            yesToggle.onValueChanged.AddListener(OnYesValueChanged);
        }
        if (noToggle != null)
        {
            noToggle.onValueChanged.AddListener(OnNoValueChanged);
        }
    }

    /// <summary>
    /// Step 4: "Order Now!" has been clicked on Menu_Read.
    /// </summary>
    public void OnOrderNowClicked()   // ★ 注意：public + 無參數，Button 才看得到
    {
        Debug.Log("[MenuManager] OrderNow clicked!");

        // Inform StateManagement (set IsOrderNowClicked + advance to Phase 2)
        if (stateManager != null)
        {
            stateManager.StartPhase2();
        }

        // Hide Menu 1 and show Menu 2
        if (menuReadRoot != null) menuReadRoot.SetActive(false);
        if (menuOrderRoot != null) menuOrderRoot.SetActive(true);

        // Reset previous selection
        selectedFoodId = null;
        if (foodToggleGroup != null)
        {
            foreach (var t in foodToggleGroup.GetComponentsInChildren<Toggle>())
            {
                t.isOn = false;
            }
        }

        if (orderConfirmRoot != null) orderConfirmRoot.SetActive(false);
    }

    /// <summary>
    /// Step 6: customer chooses one of the five food options.
    /// </summary>
    public void OnFoodOptionSelected(Toggle toggle)
    {
        // Use toggle name as the option ID (you can change this if you prefer explicit IDs)
        selectedFoodId = toggle.name;
        Debug.Log($"[MenuManager] Food selected: {selectedFoodId}");
        // Update debug text if assigned
        if (debugText != null)
        {
            debugText.text = $"Selected Food: {selectedFoodId}";
        }

        // Immediately go to Yes/No confirmation
        if (menuOrderRoot != null) menuOrderRoot.SetActive(false);
        if (orderConfirmRoot != null) orderConfirmRoot.SetActive(true);

        // Reset Yes/No
        if (yesToggle != null) yesToggle.isOn = false;
        if (noToggle != null) noToggle.isOn = false;
    }

    /// <summary>
    /// Yes selected → send order, write CSV, go to Phase 3 (survey).
    /// </summary>
    private void OnYesValueChanged(bool isOn)
    {
        if (!isOn) return;  // only react when turned ON

        if (selectedFoodId == null)
        {
            Debug.LogWarning("[MenuManager] Yes clicked but no food selected.");
            return;
        }

        ExperimentSession s = ExperimentSession.Instance;
        if (s == null)
        {
            Debug.LogError("[MenuManager] ExperimentSession.Instance is null. Cannot write CSV.");
            return;
        }

        // Save order + answer
        s.orderChoice = selectedFoodId;
        s.q1Choice = "Yes";

        // Decide CSV file name
        string csvName = fallbackCsvFileName;
        if (stateManager != null && !string.IsNullOrEmpty(stateManager.participantsCsvName))
        {
            csvName = stateManager.participantsCsvName;
        }

        // Append to CSV
        CsvWriter.AppendSessionRow(s, csvName);

        // Hide all menus
        if (menuReadRoot != null) menuReadRoot.SetActive(false);
        if (menuOrderRoot != null) menuOrderRoot.SetActive(false);
        if (orderConfirmRoot != null) orderConfirmRoot.SetActive(false);

        // Inform StateManagement: ordering confirmed → go to Phase 3
        if (stateManager != null)
        {
            stateManager.StartPhase3();
        }

        Debug.Log("[MenuManager] YES selected: order confirmed and CSV saved.");
    }

    /// <summary>
    /// No selected → go back to Menu 2 to choose again.
    /// </summary>
    private void OnNoValueChanged(bool isOn)
    {
        if (!isOn) return;  // only react when turned ON

        ExperimentSession s = ExperimentSession.Instance;
        if (s != null)
        {
            s.q1Choice = "No";
        }

        if (orderConfirmRoot != null) orderConfirmRoot.SetActive(false);
        if (menuOrderRoot != null) menuOrderRoot.SetActive(true);

        Debug.Log("[MenuManager] NO selected: back to menu order.");
    }
}
