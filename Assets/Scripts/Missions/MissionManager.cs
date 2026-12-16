
using UnityEngine;
using System;
using System.Collections.Generic;

[Serializable]
public class Mission
{
    public string missionId;
    public string missionName;
    public string description;

    public int requiredObjectives = 1;
    public int completedObjectives = 0;

    public int rewardMoney = 100;

    public bool isCompleted;
}

public class MissionManager : MonoBehaviour
{
    public static MissionManager Instance { get; private set; }

    [Header("Missions")]
    public List<Mission> missions = new List<Mission>();

    public Mission ActiveMission { get; private set; }

    public event Action<Mission> OnMissionUpdated;
    public event Action<Mission> OnMissionCompleted;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void StartMission(string missionId)
    {
        ActiveMission = missions.Find(
            mission => mission.missionId == missionId
        );

        if (ActiveMission == null ||
            ActiveMission.isCompleted)
        {
            return;
        }

        OnMissionUpdated?.Invoke(ActiveMission);
    }

    public void CompleteObjective()
    {
        if (ActiveMission == null ||
            ActiveMission.isCompleted)
        {
            return;
        }

        ActiveMission.completedObjectives++;

        ActiveMission.completedObjectives = Mathf.Min(
            ActiveMission.completedObjectives,
            ActiveMission.requiredObjectives
        );

        OnMissionUpdated?.Invoke(ActiveMission);

        if (ActiveMission.completedObjectives >=
            ActiveMission.requiredObjectives)
        {
            CompleteMission();
        }
    }

    private void CompleteMission()
    {
        ActiveMission.isCompleted = true;

        if (SaveManager.Instance != null)
            SaveManager.Instance.CompleteMission();

        if (SaveManager.Instance != null)
            SaveManager.Instance.AddMoney(
                ActiveMission.rewardMoney
            );

        OnMissionCompleted?.Invoke(ActiveMission);

        ActiveMission = null;
    }
}
