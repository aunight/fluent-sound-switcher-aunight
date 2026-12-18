2026.12.18.1

繁體中文

1. 獨佔優先權開關修正
裝置設定中「給予獨佔模式應用程式優先權」開關不再於獨佔關閉時被禁用，獨佔關閉狀態下也能直接切換優先權。

English

1. Exclusive priority toggle fix
The "Give exclusive applications priority" toggle in device settings is no longer disabled while exclusive control is off, so priority can be changed directly in that state.

2026.12.17.1

繁體中文

1. 混音器不再顯示自己
應用程式混音器排除 FluentAppMeter 與主程式自己的音訊工作階段，不再把自己列成一個 app。

English

1. Mixer no longer lists itself
The app mixer now excludes audio sessions owned by FluentAppMeter and the main app instead of listing itself as an app.

2026.12.16.2

繁體中文

1. 版本顯示修正
主程式介面內嵌的版本號更新為目前版本，不再顯示舊版號；同時縮小介面資源體積，恢復完整建置流程。系統音效靜音修正與 2026.12.16.1 相同。

English

1. Version display fix
The version embedded in the main UI now matches the current release instead of showing an old number, and the UI asset was shrunk to restore the full build pipeline. The system sounds mute fix is unchanged from 2026.12.16.1.

2026.12.16.1

繁體中文

1. 系統音效靜音修正
系統音效的音量與靜音現在會同步套用到 ShellExperienceHost 工作階段，滑桿拉到 0 或靜音後通知音不再從喇叭漏出；設定會保存並在快速面板關閉時持續套用，Windows 重置音訊工作階段後也會自動恢復。

English

1. System sounds mute fix
System sound volume and mute now also apply to the ShellExperienceHost session, so notification sounds no longer leak through the speakers after muting or setting the slider to 0. The setting is persisted and keeps being enforced while the quick panel is closed, including after Windows resets the audio session.

2026.12.13.1

繁體中文

1. 背景記憶體維持與計時器最佳化
停用視窗隱藏期間的前端輪詢定時器（改為僅於視窗可見或取得焦點時觸發），並修正背景記憶體釋放僅追蹤主視窗與快速面板、不再受透明麥克風靜音提示（OSD）阻擋；關閉視窗後立即釋放工作集並於閒置時自動維持低記憶體占用。

English

1. Idle memory maintenance and timer optimization
Suspend background frontend polling timers while windows are hidden (triggering only when visible or focused) and exclude transparent mic-mute OSD windows from blocking idle working-set trimming, keeping memory usage low immediately after closing windows.

2026.12.07.1

繁體中文

1. 待機記憶體最佳化
合併 WebView2 渲染行程（4 個縮減為 1 個）並啟用 V8 節省記憶體模式；當所有視窗隱藏超過 5 秒後自動釋放閒置工作集（Working Set），大幅降低常駐記憶體占用，並同步更新開機自啟動項目經由啟動器套用最佳化參數。

English

1. Idle memory optimization
Consolidate WebView2 renderer processes from 4 down to 1 with V8 size optimization, automatically trim idle working sets 5 seconds after all windows hide, and route autostart through the launcher so the optimization flags apply at startup.

2026.11.25.1

繁體中文

1. 獨佔模式切換與原生一致性
改用原生 `IDevicePolicyProperties` COM 介面直接套用並驗證獨佔模式設定，並加入 `device-settings-request.json` 檔案監聽與安全重試讀取，移除切換時的延遲卡頓與偶發無反應問題；同時修正快速點擊與讀取鎖定，保留優先權開關原值並與 Windows 音效內容視窗行為一致。

English

1. Exclusive mode responsiveness and native parity
Apply and verify exclusive-mode settings directly via the native `IDevicePolicyProperties` COM interface with immediate `device-settings-request.json` file watching and shared-read retries, eliminating toggle lag and dropped clicks while preserving priority state to match Windows Sound settings.

2026.11.17.1

繁體中文

1. 主色玻璃
外觀設定新增主色玻璃選項，使用目前主色為 Win7 玻璃染色，保留透明反光紋理。選項會儲存並同步套用至主視窗與快速面板；關閉後可回到系統底色。

2. 玻璃提示底
懸停提示與應用程式名稱預覽採用玻璃底，並跟隨主色玻璃設定；修正快速面板染色誤用預設藍色的問題。

3. 主畫面清單設計
選中列改為 4px 小圓角、淡中性色底與左側主色指示線，移除長膠囊與重複外框。輸出／輸入標題維持純文字，避免重複圖示，並保留音量、收藏與啟用按鈕。

English

1. Accent-colored glass
Add an appearance option to tint Win7 glass with the current accent color while preserving its reflective texture. Save and synchronize the setting across the main window and quick panel; switching it off restores the system surface.

2. Glass hover surfaces
Use glass backgrounds for tooltips and application-name previews, following the accent-glass setting. Fix the quick panel incorrectly falling back to blue for its tint.

3. Main-window device lists
Use 4px rounded selection rows with a subtle neutral fill and a leading accent indicator. Remove elongated capsules and redundant outer frames. Keep input/output headings text-only to avoid repeated icons, while retaining volume, favorite and enable controls.

2026.11.16.8

繁體中文

1. 背景更新提醒
修正找到新版後未喚起隱藏主視窗的問題；提醒不再只依賴網頁計時器。執行於系統匣時也會開啟更新日誌視窗。

2. 檢查與稍後提醒
背景檢查改為每 15 分鐘，連線失敗後一分鐘重試。「稍後提醒」只針對當時版本，不再壓住之後發布的新版本。

English

1. Background update notices
Wake the hidden main window when a new release is found, instead of relying solely on web timers. Release notes can appear while the app runs in the system tray.

2. Checks and deferred notices
Check every 15 minutes and retry connection failures after one minute. Deferring one release no longer suppresses notices for newer versions.

2026.11.16.7

繁體中文

1. 獨佔設定首次讀取
裝置未明寫獨佔選項時，依 Windows 預設值顯示；已明確設定的開啟／關閉仍照實讀取，不需先切換一次開關。

English

1. Initial exclusive-mode settings
Show Windows defaults when exclusive-mode options have not been explicitly stored. Preserve explicit on/off values without requiring a toggle first.

2026.11.16.6

繁體中文

1. 收藏、排序與裝置識別碼
更新前自動備份設定，並記錄裝置名稱與輸入／輸出方向。識別碼變更時，依唯一匹配轉移收藏、裝置排序及自訂名稱。無法匹配的原資料會保留；舊資料沒有名稱紀錄時無法保證自動還原。

2. MiniFuse ASIO 取樣率
可直接選擇驅動回報的取樣率，寫入後讀回驗證。實測 48000→44100→48000 Hz，緩衝大小與安全模式保持不變。限已驗證的 API 5.13 與單台 MiniFuse；Windows 共用格式另行標示。

3. 混音器清單穩定性
保留已確認的系統音效列，避免短暫資料缺失造成閃爍；依即時工作階段移除切換裝置後殘留的 APP 舊列，保留真正同時輸出的多裝置工作階段。系統音效也可忽略並從已忽略清單恢復。

4. 格式選單與安裝
相容格式文字的大小寫與單複數寫法，讀取失敗時顯示提示。Windows x64 安裝檔可覆蓋既有版本。安裝檔尚未簽章，Windows 可能顯示安全提示。

English

1. Favorites, ordering and device IDs
Back up settings before upgrades and record device names and directions. Migrate favorites, device order and aliases when a changed ID has a unique match. Unmatched records remain intact; older records without saved device names cannot always be recovered automatically.

2. MiniFuse ASIO sample rate
Select a driver-reported rate directly with readback verification. Tested 48000→44100→48000 Hz while retaining buffer size and Safe Mode. Limited to the tested API 5.13 and one connected MiniFuse; Windows shared-format settings are labeled separately.

3. Mixer list stability
Retain confirmed System Sounds rows across temporary snapshot gaps. Remove stale app rows after output changes while preserving confirmed multi-device sessions. System Sounds can be ignored and restored from the ignored-app list.

4. Format menus and installation
Accept case and plural variations in format descriptions and show an unavailable message on read failure. The Windows x64 installer upgrades existing installations. It is unsigned, so Windows may display a security prompt.

2026.11.16.3

繁體中文

1. 玻璃質感與配色分離
Win7 玻璃保留透明、模糊與反光質感，移除固定黃色背景、黃色滑桿及強制白字。開啟玻璃後仍依 Windows 明暗主題與強調色顯示。

2. 設定齒輪重疊
右下角快速音量面板的設定齒輪改放在第一個區塊的標題列，隨內容一起捲動，避免裝置按鈕滑到齒輪底下而重疊。

3. 音量滑桿對齊
主視窗音量滑桿在 100 時，圓點中心與上方收藏星星中心對齊，保留音量數字的位置。

4. 安裝與升級
Windows x64 安裝檔可覆蓋既有版本並保留設定。安裝檔尚未簽章，Windows 可能顯示安全提示。

English

1. Separate glass material from color
Win7 glass retains transparency, blur and reflections without forcing a yellow background, yellow sliders or white text. Windows light/dark appearance and accent colors remain in effect when glass is enabled.

2. Overlapping settings button
The tray volume panel settings button now sits in the first section heading and scrolls with the content, preventing device buttons from overlapping it.

3. Volume slider alignment
At 100, the main-window slider thumb center aligns vertically with the favorite star above it while retaining the position of the numeric volume label.

4. Installation and upgrades
The Windows x64 installer upgrades an existing installation while preserving settings. The installer is unsigned, so Windows may display a security prompt.

2026.11.16.1

繁體中文

1. 新安裝預設外觀
全新安裝預設跟隨 Windows 明暗主題及外觀，不再自動開啟黃色 Win7 玻璃。Win7 玻璃仍可在設定手動開啟，既有使用者儲存的選擇會保留。

2. 收藏裝置清單
右下角面板在有收藏時只顯示收藏的啟用或停用裝置，方便重新啟用已停用的收藏裝置。沒有收藏時才顯示啟用裝置，輸入與輸出分別判定。

3. 安裝與升級
Windows x64 安裝檔可覆蓋既有版本並保留設定。安裝檔尚未簽章，Windows 可能顯示安全提示。

English

1. Default appearance for new installations
New installations follow the Windows light/dark theme and appearance instead of automatically enabling yellow Win7 glass. Win7 glass remains available in settings, and existing saved preferences are preserved.

2. Favorite device lists
When favorites exist, the tray panel shows only favorited active or disabled devices, allowing disabled favorites to be enabled again. Without favorites, it shows active devices. Input and output lists are handled separately.

3. Installation and upgrades
The Windows x64 installer upgrades an existing installation while preserving settings. The installer is unsigned, so Windows may display a security prompt.

2026.11.13.1

繁體中文

1. 系統通知靜音
將系統音效的音量與靜音指令改用獨立操作通道，避免與音量偵測資料的寫入互相覆蓋。已使用 Antigravity 的 Windows 測試通知驗證靜音狀態與輸出峰值。

2. 安裝
Windows x64 安裝檔可覆蓋既有版本並保留設定。安裝檔尚未簽章，Windows 可能顯示安全提示。

English

1. System notification muting
Use a separate action channel for system-sounds volume and mute commands to prevent conflicts with meter updates. Verified the mute state and output peak using an Antigravity Windows test notification.

2. Installation
The Windows x64 installer upgrades an existing installation while preserving settings. The installer is unsigned, so Windows may display a security prompt.

2026.11.12.2

繁體中文

1. 系統音效靜音
系統音效的靜音狀態會同步至同一輸出裝置的 Windows Shell Experience Host 音訊工作階段，包括重新建立後的工作階段；解除靜音時同步還原。裝置不存在時不再誤操作其他輸出裝置。

2. 安裝
Windows x64 安裝檔可覆蓋既有版本並保留設定。安裝檔尚未簽章，Windows 可能顯示安全提示。

English

1. System sounds muting
Synchronize the system-sounds mute state with Windows Shell Experience Host audio sessions on the same output device, including sessions recreated later. Unmuting is synchronized as well. A missing device no longer causes changes to other output devices.

2. Installation
The Windows x64 installer upgrades an existing installation while preserving settings. The installer is unsigned, so Windows may display a security prompt.

2026.11.12.1

繁體中文

1. 混音器清單
隱藏 Windows Shell Experience Host 系統介面程序，避免多出通用方塊圖示的應用程式列；保留系統音效與其他應用程式的控制。

2. 應用程式圖示
移除應用程式圖示按鈕外的黃色焦點方框，保留原有圖示、懸停名稱及拖曳功能。

English

1. Mixer list
Hide the Windows Shell Experience Host system UI process to prevent an extra application row with a generic icon. Preserve System Sounds and other application controls.

2. Application icons
Remove the yellow focus rectangle around application artwork buttons while retaining icons, hover labels and drag behavior.

2026.11.08.12

繁體中文

1. MiniFuse ASIO 設定
在 ASIO 區塊直接調整緩衝大小與安全模式，自動讀取目前設定，套用後讀回確認。僅支援已驗證的 API 5.13 與單台 MiniFuse；其他驅動仍使用原廠控制面板。

2. 共用 ASIO 快取
輸出與輸入分頁共用 ASIO 掃描結果、驅動選擇及 MiniFuse 設定，切換頁面不再重複讀取。保留手動重新掃描功能。

3. 下拉選單位置與動畫
已選取列對齊並覆蓋原欄位，選單從該列往上下展開。修正欄位寬度不足、文字換行、底線與原文字箭頭露出的問題，並支援系統減少動態效果設定。

4. 設定頁面與圖示
拉開 ASIO 控制項及應用程式卡片間距，保留區塊標題圖示。側邊欄採用 Microsoft Fluent 彩色圖示，ASIO 應用程式名稱旁顯示程式本身圖示；附上圖示授權資訊。

5. 安裝與升級
Windows x64 安裝檔可覆蓋既有 AuNight 版本並保留設定。安裝檔尚未簽章，Windows 仍可能顯示安全提示。

English

1. MiniFuse ASIO settings
Adjust buffer size and Safe Mode directly in the ASIO section. Settings load automatically and changes are verified by reading them back. Limited to tested API 5.13 and one connected MiniFuse; other drivers continue to use their vendor control panels.

2. Shared ASIO cache
Output and input pages share scan results, driver selection and MiniFuse settings instead of rereading them on every tab switch. Manual rescanning remains available.

3. Dropdown placement and animation
The selected row aligns over the closed field, and the menu expands upward and downward from that row. Fixed narrow controls, wrapped labels, underlines and exposed original text/arrows. Respects the system reduced-motion preference.

4. Settings layout and icons
Added spacing between ASIO controls and application cards while retaining section-heading icons. Navigation uses Microsoft Fluent Color icons, and ASIO application names show their own application icons. Included icon attribution and licensing.

5. Installation and upgrades
The Windows x64 installer upgrades existing AuNight installations while preserving settings. The installer is unsigned, so Windows may still display a security prompt.

2026.11.06.9

繁體中文

1. ASIO 驅動控制面板
輸入／輸出設定的 ASIO 區塊新增驅動選擇與「開啟驅動控制面板」。FL Studio ASIO 使用獨立 STA 執行緒開啟面板；MiniFuse 則開啟已安裝的 MiniFuse Control Center。

2. 錯誤訊息與介面
驅動面板開啟失敗時顯示對應介面語言的提示，修正繁體中文介面冒出英文錯誤。調淡裝置設定卡片與 ASIO 區塊的邊框，減少過亮白線。

English

1. ASIO driver control panels
Added driver selection and Open driver control panel to the ASIO section of input/output settings. FL Studio ASIO opens on an isolated STA thread; MiniFuse opens the installed MiniFuse Control Center.

2. Errors and appearance
Driver-panel failures now follow the interface language, including Traditional Chinese. Reduced the contrast of device-settings cards and ASIO borders.

Previous changes / 先前修改

繁體中文

1. 裝置進階設定
輸出與輸入裝置分頁設定取樣率、位元深度、獨佔控制、優先權及驅動提供的音效增強；輸出裝置另提供 Windows Sonic。裝置選單改為緊湊單行，格式依 Windows 顯示聲道、位元與 Hz。

2. 設定介面與操作
重新分類為外觀設定、輸出裝置、輸入裝置、裝置行為、通知與指示器、快捷鍵及支援。加寬設定視窗、修正文字換行與卡片擠壓，補上按鈕圖示。輸入／輸出頁保留資料，切換頁面不再重新掃描。

3. 即時音量與 ASIO
主輸出、應用程式及麥克風顯示實際音量動態條。ASIO 應用程式使用正式圖示並置底；無法透過 Windows 調整音量時，提示改用程式、驅動或音訊介面本體。Ableton 透過既有本機 Live MCP 橋接推送真實主輸出電平，實測更新間隔約 47 毫秒。原版 SonoBus 沒有可讀的獨立電平來源時不顯示假動畫；載入的 ASIO 驅動與已確認使用的驅動會明確區分。

4. 混音器穩定性
系統音效固定在各播放裝置清單底部，修正工作階段失效時反覆出現或消失。保留自繪玻璃標題列、系統匣喚回及工作列範圍內最大化，並加強 ASIO 區塊邊框對比。

5. 更新與日誌
支援頁提供「查看更新」「更新」及自動更新選項，預設不自動安裝。新版安裝前驗證官方倉庫資產 SHA-256，保留設定並重新啟動。更新按鈕補上下載圖示；已是最新版時，日誌視窗只顯示「關閉」。本版日誌改為編號與分段排版，並隨安裝檔附帶，避免顯示舊版內容。

English

1. Advanced device settings
Separate output/input pages configure sample rate, bit depth, exclusive control, priority and driver-provided enhancements, with Windows Sonic on output devices. Compact single-line menus use Windows-style channel, bit-depth and Hz labels.

2. Settings and navigation
Reorganized Appearance, Output devices, Input devices, Device behavior, Notifications & indicators, Shortcuts and Support. Widened settings, fixed wrapping and compressed cards, and added button icons. Device pages retain their data instead of rescanning on every tab switch.

3. Live meters and ASIO
Master output, applications and microphones show real level meters. ASIO applications use their own icons and appear last; unsupported Windows volume control directs users to application, driver or audio-interface controls. Ableton sends real master-output levels through the existing local Live MCP bridge, with measured updates around 47 ms apart. Unmodified SonoBus without a readable independent meter source never shows fabricated activity. Loaded drivers and confirmed active drivers remain clearly distinguished.

4. Mixer stability
Keep System Sounds at the bottom of each output-device list and prevent flicker when its session expires. Retain the custom glass title bar, tray restoration and taskbar-aware maximization, with improved ASIO border contrast.

5. Updates and release notes
Support provides View updates, Update and optional automatic updates, off by default. Installation validates the owned GitHub asset's SHA-256, retains settings and restarts the app. Fixed the download icon; up-to-date dialogs only show Close. Release notes now use numbered, spaced sections and are bundled with the installer to avoid stale content.

安裝檔尚未簽章，Windows 仍可能顯示安全提示。
The installer is unsigned; Windows may still show a security prompt.

原始作者 / Original developer: Gabriel Leocadio (Leocadio94)
https://github.com/Leocadio94/fluent-sound-switcher
修改者 / Modified by: AuNight · MIT License
