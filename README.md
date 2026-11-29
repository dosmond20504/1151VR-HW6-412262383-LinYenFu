<img width="1024" height="570" alt="螢幕擷取畫面 2026-11-29 153352" src="https://github.com/user-attachments/assets/b8e399a2-3296-4d0b-aee5-87f33e654ff6" />
<img width="1026" height="575" alt="螢幕擷取畫面 2026-11-29 153244" src="https://github.com/user-attachments/assets/27fa8935-8738-420d-ad9f-aefb1dc623a1" />
<img width="1198" height="568" alt="螢幕擷取畫面 2026-11-29 153232" src="https://github.com/user-attachments/assets/1b20dff4-a7d0-496d-a16d-c60e16a5c34c" />

github 連結
https://github.com/dosmond20504/1151VR-HW6-412262383-LinYenFu

youtube 連結
https://youtu.be/1TLfsmGbT3I

製作內容
1.	場景與模型： 在 SampleScene 中建立 3×3 九宮格舞台，加入籐籃、蘋果與炸彈模型。攝影機固定在舞台斜上方，搭配 Directional Light 產生陰影，讓玩家能透過地面陰影判斷物品的掉落位置。
2.	籐籃移動與碰撞： 使用 BasketController 接收滑鼠或觸控輸入，讓籐籃移動至選取格子的中央，並限制在舞台範圍內。透過 Rigidbody 與 Box Collider 的觸發事件偵測接取，再利用 Apple、Bomb 標籤辨別物品種類，避免同一物件重複計分。
3.	掉落物與產生器： 將蘋果與炸彈製作成 Prefab，由 ItemFactory 定時在隨機格子上方產生物品。FallingItem 控制物品向下掉落，被籐籃接住或掉出舞台下方後便刪除。產生間隔、掉落速度與炸彈機率皆可在 Inspector 調整。
4.	計分、倒數與音效： 使用 GameDirector 管理分數與 60 秒倒數，UI 顯示 Score、Time 和目前階段。接住蘋果增加 100 分，接住炸彈則將目前分數減半，並播放不同提示音。時間結束後停止遊戲，顯示最終分數與重新開始按鈕。
5.	三階段難度設計： 每 20 秒提高一次難度，逐步縮短生成間隔、加快掉落速度並增加炸彈比例。第一階段讓玩家熟悉操作與陰影判斷，第二階段增加接取頻率，第三階段提高反應與避開炸彈的挑戰。

## 關卡難度設計

| 階段 | 經過時間 | 生成間隔（秒） | 掉落速度（單位/秒） | 炸彈機率 |
|---|---|---|---|---|
| 1 | 0～20 秒 | 1.10 | 3.0 | 15% |
| 2 | 20～40 秒 | 0.85 | 3.8 | 23% |
| 3 | 40～60 秒 | 0.65 | 4.6 | 30% |


【操作方式】

•	電腦： 使用滑鼠左鍵點選九宮格，或按住左鍵拖曳，讓籐籃移動到指定格子。

•	觸控操作： 程式支援點選或拖曳至目標格子，手機實機測試尚未完成。

•	遊戲目標： 觀察物品及地面陰影，在限時內接住蘋果、避開炸彈，取得更高分數。

•	重新開始： 按鍵盤 R，或在遊戲結束後點選 PLAY AGAIN，重設分數與倒數時間。


