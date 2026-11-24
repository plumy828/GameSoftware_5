using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SaveData
{
    [Serializable]
    public class MinigameRecord
    {
        public int gameId;
        public int bestScore;
        public int bestCombo;
        public int bestDistance;
    }
    
    [SerializeField] private int saveVersion;

    [SerializeField] private string localProfileId;
    [SerializeField] private string playerName;

    [SerializeField] private int coins;
    [SerializeField] private List<MinigameRecord> minigameRecords;

    [SerializeField] private string selectedCharacterId;
    [SerializeField] private string selectedBackgroundId;

    [SerializeField] private List<string> ownedBuildingIds;
    [SerializeField] private List<string> ownedBackgroundIds;

    [SerializeField] private string createdAtUtc;
    [SerializeField] private string lastSavedAtUtc;
    
    [SerializeField] private bool hasSeenStoryIntro;
    [SerializeField] private List<int> viewedMinigameStoryIds;
    
    // 외부에서 데이터를 읽을 수 있도록 공개
    public int SaveVersion => saveVersion;

    public string LocalProfileId => localProfileId;
    public string PlayerName => playerName;

    public int Coins => coins;
    
    public string SelectedCharacterId => selectedCharacterId;
    public string SelectedBackgroundId => selectedBackgroundId;

    public IReadOnlyList<string> OwnedBuildingIds => ownedBuildingIds;
    public IReadOnlyList<string> OwnedBackgroundIds => ownedBackgroundIds;

    public string CreatedAtUtc => createdAtUtc;
    public string LastSavedAtUtc => lastSavedAtUtc;
    
    public bool HasSeenStoryIntro => hasSeenStoryIntro;
    public IReadOnlyList<int> ViewedMinigameStoryIds => viewedMinigameStoryIds;

    // 새로운 게임 데이터 생성
    public static SaveData CreateNew(string playerName)
    {
        return new SaveData
        {
            saveVersion = 1,

            localProfileId = Guid.NewGuid().ToString("N"),
            playerName = playerName,

            coins = 0,
            minigameRecords = new List<MinigameRecord>(),

            selectedCharacterId = "default",
            selectedBackgroundId = "default",

            ownedBuildingIds = new List<string>(),
            ownedBackgroundIds = new List<string>(),

            createdAtUtc = DateTime.UtcNow.ToString("o"),
            lastSavedAtUtc = DateTime.UtcNow.ToString("o"),
            
            viewedMinigameStoryIds = new List<int>()
        };
    }
    
    // 재화 추가
    public void AddCoins(int amount)
    {
        if (amount <= 0) return;

        coins += amount;
    }
    
    // 재화 소비
    public bool TrySpendCoins(int amount)
    {
        if (amount <= 0 || coins < amount)
            return false;

        coins -= amount;
        return true;
    }
    
    // 최고점수 가져오기
    
    public int GetBestScore(int gameId)
    {
        if (minigameRecords == null)
            return 0;

        foreach (MinigameRecord record in minigameRecords)
        {
            if (record.gameId == gameId)
                return record.bestScore;
        }

        return 0;
    }
    
    // 최고 점수 갱신하기

    public void UpdateBestScore(int gameId, int score)
    {
        minigameRecords ??= new List<MinigameRecord>();

        foreach (MinigameRecord record in minigameRecords)
        {
            if (record.gameId == gameId)
            {
                record.bestScore = Mathf.Max(
                    record.bestScore, score
                );
                return;
            }
        }

        minigameRecords.Add(new MinigameRecord
        {
            gameId = gameId,
            bestScore = score
        });
    }
    
    // 최고 콤보 가져오기
    public int GetBestCombo(int gameId)
    {
        if (minigameRecords == null)
            return 0;

        foreach (MinigameRecord record in minigameRecords)
        {
            if (record.gameId == gameId)
                return record.bestCombo;
        }

        return 0;
    }
    
    // 최고 콤보 갱신
    public void UpdateBestCombo(int gameId, int combo)
    {
        if (minigameRecords == null)
            minigameRecords = new List<MinigameRecord>();

        foreach (MinigameRecord record in minigameRecords)
        {
            if (record.gameId == gameId)
            {
                record.bestCombo = Mathf.Max(
                    record.bestCombo, combo
                );
                return;
            }
        }

        minigameRecords.Add(new MinigameRecord
        {
            gameId = gameId,
            bestScore = 0,
            bestCombo = combo
        });
    }
    
    // 건물 보유 여부
    public bool HasBuilding(string buildingId)
    {
        return ownedBuildingIds != null &&
               ownedBuildingIds.Contains(buildingId);
    }

    // 건물 추가
    public bool AddBuilding(string buildingId)
    {
        if (string.IsNullOrEmpty(buildingId))
            return false;

        if (HasBuilding(buildingId))
            return false;

        ownedBuildingIds ??= new List<string>();

        ownedBuildingIds.Add(buildingId);
        return true;
    }

    public bool RemoveBuilding(string buildingId)
    {
        return ownedBuildingIds != null &&
               ownedBuildingIds.Remove(buildingId);
    }
    
    // 배경 보유 여부
    public bool HasBackground(string backgroundId)
    {
        return ownedBackgroundIds != null &&
               ownedBackgroundIds.Contains(backgroundId);
    }
    
    // 배경 추가
    public bool AddBackground(string backgroundId)
    {
        if (string.IsNullOrWhiteSpace(backgroundId))
            return false;

        if (HasBackground(backgroundId))
            return false;

        ownedBackgroundIds ??= new List<string>();

        ownedBackgroundIds.Add(backgroundId);
        return true;
    }
    
    // 캐릭터 선택
    public void SelectCharacter(string characterId)
    {
        if (!string.IsNullOrWhiteSpace(characterId))
            selectedCharacterId = characterId;
    }
    
    // 배경 선택
    public void SelectBackground(string backgroundId)
    {
        if (!string.IsNullOrWhiteSpace(backgroundId))
            selectedBackgroundId = backgroundId;
    }
    
    // 저장 시간 갱신
    public void UpdateSavedTime()
    {
        lastSavedAtUtc = DateTime.UtcNow.ToString("o");
    }
    
    // 스토리 열람 완료 처리
    public void MarkStoryIntroSeen()
    {
        hasSeenStoryIntro = true;
    }
    
    // 미니게임별 스토리 열람 완료 확인
    public bool HasSeenMinigameStory(int gameId)
    {
        if (viewedMinigameStoryIds == null)
            return false;

        return viewedMinigameStoryIds.Contains(gameId);
    }

    // 미니게임별 스토리 열람 완료 처리
    public void MarkMinigameStorySeen(int gameId)
    {
        viewedMinigameStoryIds ??= new List<int>();

        if (!viewedMinigameStoryIds.Contains(gameId))
            viewedMinigameStoryIds.Add(gameId);
    }
}