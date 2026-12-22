# Text101

> A Unity text adventure practice in C#, kept in two versions: an enum state machine and an unfinished ScriptableObject rewrite.

Unity 文字冒險遊戲練習。2021 年 4 月提交到 GitHub,舊版檔案的 `.meta` 記錄的建立時間是 2017 年 12 月。專案內保留了兩個版本。

## 內容

**舊版 (`Assets/Old Version`)**

- `TextController.cs` 用 `enum States` 和一長串 `if` 做狀態機,每個狀態是一個方法。
- 故事是英文的逃獄劇情,玩家按畫面提示的字母鍵選擇下一步。

**新版 (`Assets/Text101`)**

- 每一段故事是一個 `State` ScriptableObject 資產,內含故事文字和下一段的清單 (`State.cs`)。
- `State` 掛了 `CreateAssetMenu`,可以從編輯器選單「建立故事資料」新增。
- `AdvantureGame.cs` 用 Coroutine 逐字顯示故事,按 0 或 1 選擇下一段。
- 故事改寫成中文,字型用 Noto Sans CJK TC。目前只有 A0.Intro、B0、B1、C0 四個資產,故事還沒寫完。

## 學到的東西

- 把寫死在程式裡的狀態機改成資料驅動的 ScriptableObject。
- 用 Coroutine 做打字機效果。
- ScriptableObject 的 `Awake`、`OnEnable`、`OnDisable`、`OnDestroy` 生命週期 (`ScriptObj.cs`、`ScriptObjExample.cs`)。

## 技術

Unity 2020.3.3f1、C#、Unity UI。

## 執行方式

1. 用 Unity 2020.3.3f1 開啟專案資料夾。
2. 開啟 `Assets/Old Version/Game_old.unity` (舊版) 或 `Assets/Text101/Game.unity` (新版)。
3. 按 Play。
