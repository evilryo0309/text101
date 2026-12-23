# 素材清單 Assets

遊戲裡每一個不是程式碼的檔案都在這裡。`tools/test/assets.test.mjs` 會檢查這張表：少列、多列，或混進 2017 年原作的檔案，測試就不會過。

Every file in the game that is not code. `tools/test/assets.test.mjs` fails when a file is missing here, or when a file of the 2017 original comes back.

| 檔案 File | 用途 Use | 來源 Source | 授權 Licence |
| --- | --- | --- | --- |
| `Assets/Text101/Fonts/AnybodyWide-ExtraBold.ttf` | 數字、遊戲名稱、英文標題 | [Anybody](https://github.com/google/fonts/tree/main/ofl/anybody)，用 `tools/fonts.py` 切出來 | [OFL 1.1](Assets/Text101/Fonts/OFL-anybody.txt) |
| `Assets/Text101/Fonts/NotoSerifTC-Black.ttf` | 中文標題 | [Noto Serif TC](https://github.com/google/fonts/tree/main/ofl/notoseriftc)，用 `tools/fonts.py` 切出來 | [OFL 1.1](Assets/Text101/Fonts/OFL-notoseriftc.txt) |
| `Assets/Text101/Fonts/NotoSansTC-Regular.ttf` | 小字 | [Noto Sans TC](https://github.com/google/fonts/tree/main/ofl/notosanstc)，用 `tools/fonts.py` 切出來 | [OFL 1.1](Assets/Text101/Fonts/OFL-notosanstc.txt) |
| `Assets/Text101/Fonts/OFL-anybody.txt` | Anybody 的授權全文 | 同字型 | OFL 1.1 |
| `Assets/Text101/Fonts/OFL-notoseriftc.txt` | Noto Serif TC 的授權全文 | 同字型 | OFL 1.1 |
| `Assets/Text101/Fonts/OFL-notosanstc.txt` | Noto Sans TC 的授權全文 | 同字型 | OFL 1.1 |
| `Assets/Text101/Text101.unity` | 遊戲場景 | Ian Ho 自製 | Ian Ho |
| `Assets/Kit/Unity/Paint.shader` | 畫圖形和字 | Ian Ho 自製 | Ian Ho |
| `Assets/WebGLTemplates/FullPage/index.html` | 網頁外框、載入圓環、分頁圖示 | Ian Ho 自製 | Ian Ho |
| `docs/play.gif` | README 的遊戲畫面 | 用 `tools/play.mjs` 從網頁版錄下，只留〈停住的鐘〉走到好結局的那一段 | Ian Ho |
| `docs/before-after.png` | 原作和重做放在一起 | 中間和右邊用 `tools/play.mjs` 從重做的網頁版拍下。左邊拍自原作的〈越獄〉，拍的時候關掉了課程的標題圖 | Ian Ho。〈越獄〉的文字是課程的，[MIT](CREDITS.md) |

轉盤、星星和按鈕都是程式畫的圖形，在 `Assets/Text101/View/DialLook.cs`、`Assets/Kit/Unity/Dial.cs` 和 `Assets/Kit/Unity/DialPen.cs`。音效在開始時由程式合成，音符寫在 `Assets/Kit/Core/Chimes.cs`。這兩類沒有素材檔。

The dial, the stars and the buttons are drawn by code. The sounds are synthesised by code when the game starts. Neither has a file.

遊戲裡的文字寫在程式碼裡，所以不在表格中。〈越獄〉是課程的文字，見 [CREDITS.md](CREDITS.md)。〈停住的鐘〉是為這次重做新寫的。2017 年那個沒寫完的中文故事已經拿掉，因為來源不明。`tools/test/assets.test.mjs` 也會檢查它沒有回來。

The texts are in the code, so they are not in the table. The prison story is the course's, see [CREDITS.md](CREDITS.md). The stopped clock was written for this remake. The unfinished Chinese story from 2017 is removed because its origin is unknown, and `tools/test/assets.test.mjs` also checks that it stays out.
