# 1151VR 作業六：九宮格接蘋果

學號：412262383　姓名：林彥甫

## 開啟遊戲

1. 使用 Unity **6000.0.78f1** 開啟此專案，等待套件與素材匯入。
2. 開啟 **Assets/Scenes/SampleScene.unity**。
3. 直接按 **Play**。舞台、籐籃、相機、Director、Factory、Canvas 與 EventSystem 已存在場景內，不需要任何 Tools 建立步驟。

若透過 GitHub Desktop 更新，先關閉 Unity 或退出 Play 模式，執行 Pull origin，再重新開啟 SampleScene。不要以舊場景的未儲存內容覆蓋剛拉取的版本。

## 製作內容

1. **場景與模型：** 3×3 九宮格舞台搭配固定斜上方相機；Directional Light 向下產生陰影，協助判斷物品落點。蘋果、炸彈與開口籐籃以基本幾何物件組成，材質保存在 Assets/HW6/Materials。
2. **籐籃控制：** BasketController 將滑鼠／觸控座標投射至舞台平面，選取格子中心，以 Rigidbody 移動；點選舞台外不移動。Box Collider Trigger 偵測接取，每個物件只計分一次。
3. **掉落與生成：** Apple 與 Bomb 都是已儲存的 Prefab，具有 Rigidbody、Sphere Collider 與對應 Tag。FallingItem 以設定速度下降，掉到舞台下方後刪除；ItemFactory 定時從九個格子的上方隨機產生物品。
4. **分數與倒數：** 籐籃將接取事件通知 GameDirector。蘋果 +100 分，炸彈讓目前分數減半（整數除法）；Canvas 顯示分數、剩餘時間與階段，60 秒結束後停止操作、生成及掉落，顯示最後分數。
5. **提示與重玩：** 接取時播放不同提示音。按 R 或結束畫面的 PLAY AGAIN 重新開始，清除舊物件並重設分數、時間、階段和籐籃位置。

## 操作方式

- 電腦：滑鼠左鍵點選格子，或按住左鍵拖曳到其他格子。
- 觸控裝置：點選或拖曳至目標格子（程式支援；手機實機測試尚待完成）。
- 看地面陰影判斷落點，接取蘋果並避開炸彈。
- R：重新開始；時間結束後也可按 PLAY AGAIN。

## 關卡難度設計

| 階段 | 經過時間 | 生成間隔（秒） | 掉落速度（單位/秒） | 炸彈機率 |
|---|---|---|---|---|
| 1 | 0～20 秒 | 1.10 | 3.0 | 15% |
| 2 | 20～40 秒 | 0.85 | 3.8 | 23% |
| 3 | 40～60 秒 | 0.65 | 4.6 | 30% |

前段讓玩家熟悉格子移動與陰影判斷，中段縮短等待時間並增加挑戰，後段再提高掉落速度及炸彈比例，增加衝分時的風險。第三階段仍有 70% 的蘋果機率。階段切換只影響新生成的物品。

在 Hierarchy 選取 **Factory**，即可調整 Interval、Speed、Bomb Rate，以及中後段參數；取消 Progressive Difficulty 後，全程使用第一階段參數。Director 的 Duration 控制遊戲時間。

## 檔案配置

- Assets/Scenes/SampleScene.unity：唯一遊戲場景，保留原始場景 GUID 與建置設定。
- Assets/HW6/Scripts：遊戲執行腳本。
- Assets/HW6/Prefabs：Apple、Bomb。
- Assets/HW6/Materials：舞台、籐籃與物件材質。
- Assets/HW6/Audio：兩種原創合成提示音。

SceneUI 只負責字型與重玩按鈕事件的連接，不會建立或重建場景。

## 驗證狀態

先前版本的操作影片已確認籐籃移動、蘋果加分、炸彈減半、階段切換與結算。本次 SampleScene 整合版已檢查場景／Prefab 的內部 fileID、資產 GUID、腳本參照、九宮格數量及場景建置路徑；修改環境沒有 Unity 編輯器，尚未完成此版本的 Unity 匯入、編譯及 Play 模式驗證。

拉取後請確認 Console 無紅字，並測試接取、倒數結束、R 及 PLAY AGAIN，再錄製最終影片。

## 繳交連結

- GitHub：https://github.com/dosmond20504/1151VR-HW6-412262383-LinYenFu
- YouTube：待填入上傳後的影片連結。
- 專案截圖：待加入最終測試畫面。
