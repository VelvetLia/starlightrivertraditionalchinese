# 開發紀錄 / Development notes

## 0.1.0 · 2026-11-27

- 對照本機 Starlight River 0.2.9.4 的 2,243 個本地化欄位，沿用並校訂 Starlight Boat 譯文。保留原本的留白、未知標記、署名和遊戲格式標記。修正投擲鐮刀的 90 魔力與折射尖刃的 25% 近戰易傷。 / Aligned the community translation with all 2,243 source localization fields, preserving intentional blanks, signatures and formatting. Corrected the scythe mana cost and refractive blade melee vulnerability.
- NPC 對話、星靈之視、教學與關鍵詞另由原模組讀取資料檔。中文環境改讀翻譯資源，保留對話分支、控制代碼與圖片路徑。其餘語言沿用原模組。 / Localized the separate dialogue, hint, tutorial and keyword resources while preserving branching, actions and asset paths. Resource substitution is limited to Chinese.
- 另補上直接從程式顯示的文字，包括怪物圖鑑、料理效果和部分戰鬥介面。升級原模組時，需重新核對本地化鍵、外部資料以及會組成畫面文字的方法。 / Added translations for code-generated player-facing text, including bestiary descriptions, food effects and combat UI. Recheck localization keys, external data and display methods after upstream changes.
- 隔離客戶端使用 tModLoader 2026.9.3.1，實際切換中／英／中，最終 4,533 項自動檢查通過。驗證涵蓋兩位 NPC 的對話資料、82 則不重複線索、11 個關鍵詞、36 條圖鑑與 52 種食材。模組圖標已在遊戲介面核對比例。尚未逐場遊玩所有戰鬥或走完每條對話分支。 / The isolated client passed 4,533 automated checks including language switching. Coverage included both NPC dialogue trees, 82 distinct hints, 11 keywords, 36 bestiary entries and 52 ingredients. Icon proportions were checked in-game. Complete live playthroughs of all encounters and dialogue branches remain unverified.
