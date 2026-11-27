# 開發紀錄 / Development notes

## 0.1.2 · 2026-11-28

- 極光之觸入口分三段顯示「在藍色方格上放置物塊」，中段沿用天藍色。中文排版使用每段實際繪製寬度並預留描邊間距。 / The Auroracle entrance hint now uses a complete Chinese sentence. The middle phrase keeps its sky-blue color. Each Chinese run advances by the measured draw width plus room for its outline.
- 隔離客戶端呼叫原機關的繪製方法，在 100%、150%、200% 縮放核對中英文成像、中文三段像素邊界及開門後隱藏提示。兩組既有檢查共 5,172 項通過。 / The isolated client rendered the original tile at three zoom levels. Pixel comparisons covered both languages, separation of all three Chinese runs and suppression after opening the gate. All 5,172 existing checks passed.

## 0.1.1 · 2026-11-27

- 中文 NPC 對話依遊戲字型字寬拆成可換行的文字片段，再交由原框繪製、量高與排列按鈕。保留上色、逐字顯示與對話分支。右、下邊界改依 UI 縮放換算。0.1.0 有 19 段超出 500 像素欄寬，最長 1,482 像素。 / Wrap Chinese dialogue at measured text-element boundaries. The native renderer, reveal animation and color tags remain in use. Correct the viewport units for the right and bottom edge checks.
- 星光之河為原版及模組武器加入的彈藥列改為「使用彈藥：」，保留原彈藥圖示。11 個啟動時儲存效果文字的修飾語改在產生提示時翻譯，補上漸弱、完美、星灼漏譯的效果行。 / Translate the ranged ammo label, resolve cached prefix text at display time and cover the missing Sapping, Perfected and Starborn lines.
- 11 個機制關鍵詞在一般提示內各有一行簡註，涵蓋原模組的不同顯示風格。依實作校正屏障與撕裂的說明。另補灌注、材料與祭壇供品用途。核對依據包括原模組 BarrierPlayer.ModifyHurt 及後續傷害處理、ShreddedNPC.UpdateLifeRegen、InoculationPlayer.ReduceDoT、AbilityHandler、InfusionItem.RightClick 及 VitricBossAltar.RightClick。 / Inline notes explain marked mechanics in ordinary item tooltips. Verified descriptions against the upstream combat, ability, crafting and altar implementations.
- 隔離客戶端核對 36 段對話、中英切換、26 種修飾語名稱與效果、木弓與迷你鯊的提示，以及物品欄提示產生流程。在 1600×900 畫面右下角使用原對話介面繪製織璃匠對話，分別檢查 100% 與 150% UI 的正文及按鈕位置。 / Tested all dialogue records and prefix names/effects, actual tooltip generation and both ammo types; rendered the original dialogue interface at the lower-right corner at two UI scales. These were isolated client checks.

## 0.1.0 · 2026-11-27

- 對照本機 Starlight River 0.2.9.4 的 2,243 個本地化欄位，沿用並校訂 Starlight Boat 譯文。保留原本的留白、未知標記、署名和遊戲格式標記。修正投擲鐮刀的 90 魔力與折射尖刃的 25% 近戰易傷。 / Aligned the community translation with all 2,243 source localization fields, preserving intentional blanks, signatures and formatting. Corrected the scythe mana cost and refractive blade melee vulnerability.
- NPC 對話、星靈之視、教學與關鍵詞另由原模組讀取資料檔。中文環境改讀翻譯資源，保留對話分支、控制代碼與圖片路徑。其餘語言沿用原模組。 / Localized the separate dialogue, hint, tutorial and keyword resources while preserving branching, actions and asset paths. Resource substitution is limited to Chinese.
- 另補上直接從程式顯示的文字，包括怪物圖鑑、料理效果和部分戰鬥介面。升級原模組時，需重新核對本地化鍵、外部資料以及會組成畫面文字的方法。 / Added translations for code-generated player-facing text, including bestiary descriptions, food effects and combat UI. Recheck localization keys, external data and display methods after upstream changes.
- 隔離客戶端使用 tModLoader 2026.9.3.1，實際切換中／英／中，最終 4,533 項自動檢查通過。驗證涵蓋兩位 NPC 的對話資料、82 則不重複線索、11 個關鍵詞、36 條圖鑑與 52 種食材。模組圖標已在遊戲介面核對比例。尚未逐場遊玩所有戰鬥或走完每條對話分支。 / The isolated client passed 4,533 automated checks including language switching. Coverage included both NPC dialogue trees, 82 distinct hints, 11 keywords, 36 bestiary entries and 52 ingredients. Icon proportions were checked in-game. Complete live playthroughs of all encounters and dialogue branches remain unverified.
