# Text101

> A 2017 Unity practice game, remade in 2026 as a small browser game: two text adventures told on one dial, a prison escape in English and a night in a harbour clock tower in Chinese.

**[在瀏覽器裡玩](https://evilryo0309.github.io/demos/text101/)** · [Play in English](https://evilryo0309.github.io/demos/text101/?lang=en) · [作品頁 Work page](https://evilryo0309.github.io/work/first-steps-in-unity/) · [自己跑 Run it yourself](#自己跑)

2017 年底上 Unity 課時做的文字冒險，2026 年重做成瀏覽器小遊戲。遊戲裡有兩個故事，從同一個畫面開始讀。〈越獄〉是課程的英文故事。〈停住的鐘〉是為這次重做新寫的中文故事：半夜，漁港的大鐘停了，要在五點以前把它調準，漁船才能準時出港。它有兩個好結局和三個壞結局。

原作裡還有一個沒寫完的中文故事。因為不知道是誰寫的，重做時拿掉了。

![半夜發現大鐘停了，找出原因、調準時間，五點整漁船出港](docs/play.gif)

## 玩法

- 手機：按畫面上的按鈕選下一步。字還在跑的時候點一下，整段會一次出現。直拿、橫拿都能玩。
- 電腦：按每個按鈕左邊的字母或數字，故事裡的按鍵和原作一樣。Enter 是琥珀色的按鈕，滑鼠也可以。
- 右上角的喇叭關掉聲音。
- 圓盤的外圈一格是一個場景，琥珀色是看過的，白色指針是現在這一個。
- 系統設定「減少動態」時，字會直接出現，也沒有碎片和轉場。

## 和 2017 年的版本差在哪

左邊是原作的〈越獄〉在手機大小的畫面，中間是重做的〈越獄〉，右邊是新寫的〈停住的鐘〉。原作在文字上方還有課程的標題圖，拍這張時關掉了。

![原作和重做的畫面](docs/before-after.png)

| | 2017 | 2026 |
| --- | --- | --- |
| Unity | 2020.3.3f1 | 6000.7.1f1 (Unity 6.7 LTS) |
| 在哪裡玩 | Unity 編輯器 | 瀏覽器，手機和電腦 |
| 怎麼選 | 只能用鍵盤 | 觸控、滑鼠、鍵盤 |
| 中文故事 | 不知道是誰寫的，只有開頭 | 換成新寫的〈停住的鐘〉，走得到結局 |
| 中文逐字顯示 | 每段少最後一個字元 | 整段都會出現 |
| 中文故事走到底 | 再按鍵就當掉 | 說明是好結局還是壞結局，可以回到開頭 |
| 英文故事 | 有幾個錯字 | 改好了 |
| 規則的測試 | 沒有 | 有，不用打開 Unity 編輯器的視窗 |

原作留在這個 repo 的歷史裡，最後一個 commit 是 [`7ca22bb`](https://github.com/evilryo0309/text101/tree/7ca22bbc5917ab8bbc00db09f7087f09e29cfb1f)。它先用 `enum` 和一長串 `if` 做狀態機，後來改成一段故事一個 ScriptableObject。重做的版本把故事寫成資料，兩個故事用同一套規則。

## 程式怎麼分

| 資料夾 | 內容 | 用到 Unity 嗎 |
| --- | --- | --- |
| `Assets/Kit/Core` | 可以重用的規則：曲線、圖形、按鈕、斷行、聲音合成 | 沒有 |
| `Assets/Kit/Unity`、`Assets/Kit/Web` | 可以重用的外層：畫圖、觸控、播放、網頁建置 | 有 |
| `Assets/Text101/Rules` | 兩個故事和讀故事的規則 | 沒有 |
| `Assets/Text101/View` | 把規則畫到螢幕上 | 有 |
| `tools` | 測試、建置、自動試玩 | |

沒有用到 Unity 的資料夾在 `.asmdef` 設了 `noEngineReferences`，不小心用到就編譯不過。

加一段故事，就是在 `Prison.cs` 或 `StoppedClock.cs` 多寫一個 `Passage`。測試會檢查每一段都走得到、都通往結局、放得進手機畫面。寫了新的字以後要跑一次 `uv run --with fonttools python tools/fonts.py`，字型裡才有那些字。

## 自己跑

需要 Unity 6000.7.1f1 加 Web Build Support、Unity CLI (`winget install Unity.CLI`)、Node.js 22 以上和 Chrome。全部在背景執行，不會跳出視窗。

```sh
node tools/unity-web.mjs check .            # 需要的東西都裝好了嗎
node tools/unity-web.mjs test .             # 規則和畫面的測試
node --test "tools/test/*.test.mjs"         # 工具和素材清單的測試
node tools/unity-web.mjs build . ../web     # 做出網頁版
node tools/play.mjs ../web                  # 用觸控逃出監獄，再把中文故事讀出好壞兩種結局
node tools/play.mjs ../web --keys           # 換成鍵盤再玩一次
```

`../web` 是靜態檔案，放到任何網站的任何子路徑都能玩。網址加 `?lang=en` 會換成英文介面，故事保持原來的語言。

## In English

A text adventure from a Unity course, made at the end of 2017 and remade in 2026. The prison escape is the course's story, in English. The stopped clock is a new story in Chinese, written for this remake. The big clock of a fishing harbour stops at night, and you have to set it right before the boats leave at five. It has two good endings and three bad ones. The original had an unfinished Chinese story, which is gone because nobody knows who wrote it. In the original, every Chinese passage lost its last character, and a key pressed where that story stops crashed the game. This one runs in a browser on a phone held either way or on a computer. Both stories are data, read by one set of rules in an assembly that cannot reference Unity. Add `?lang=en` to the address for English menus.

## 致謝 Credits

原作是跟著 GameDev.tv 的 [The Complete Unity Developer](http://gdev.tv/cudgithub) 課程做的，〈越獄〉的故事也來自課程。課程的授權聲明在 [CREDITS.md](CREDITS.md)，每個素材的來源和授權在 [ASSETS.md](ASSETS.md)。

The original was made while taking [The Complete Unity Developer](http://gdev.tv/cudgithub) by GameDev.tv, and the prison story comes from the course. The course's licence notice is in [CREDITS.md](CREDITS.md), and the source and licence of every asset is in [ASSETS.md](ASSETS.md).
