using System.Collections.Generic;

namespace lt0vstool;

internal static class Loc
{
    public const int FollowSystem = 0;

    public const int ChineseSimplified = 1;

    public const int English = 2;

    private static readonly Dictionary<string, string[]> Table = new()
    {
        ["Nav_Home.Content"] = new[] { "首页", "Home", "首頁" },
        ["Nav_Tools.Content"] = new[] { "工具", "Tools", "工具" },
        ["Nav_Settings.Content"] = new[] { "设置", "Settings", "設定" },
        ["Nav_About.Content"] = new[] { "关于", "About", "關於" },

        ["Tools_Count_Format"] = new[] { "共 {0} 个工具", "{0} tools", "共 {0} 個工具" },
        ["Home_Browse_Title"] = new[] { "浏览工具", "Browse tools", "瀏覽工具" },
        ["Home_Browse_Desc"] = new[] { "按分类查找可用工具", "Find tools by category", "依分類尋找可用工具" },
        ["Home_Settings_Title"] = new[] { "偏好设置", "Preferences", "偏好設定" },
        ["Home_Settings_Desc"] = new[] { "主题、语言与行为", "Theme, language and behavior", "主題、語言與行為" },
        ["Home_About_Title"] = new[] { "关于应用", "About", "關於應用" },
        ["Home_About_Desc"] = new[] { "版本信息与说明", "Version info and notes", "版本資訊與說明" },
        ["Home_Featured_Title"] = new[] { "常用工具", "Frequently used", "常用工具" },
        ["Home_Categories_Title"] = new[] { "按分类浏览", "Browse by category", "依分類瀏覽" },
        ["Home_Category_Count_Format"] = new[] { "{0} 个工具", "{0} tools", "{0} 個工具" },

        ["Home_Title.Text"] = new[] { "工具", "Tools", "工具" },
        ["Home_Search.PlaceholderText"] = new[] { "搜索…", "Search…", "搜尋…" },
        ["Home_Empty.Text"] = new[] { "没有找到匹配的工具", "No matching tools found", "找不到符合的工具" },
        ["Home_Greeting_Format"] = new[] { "{0}，{1}！", "{1}, {0}!", "{0}，{1}！" },
        ["Home_Greeting_Morning"] = new[] { "早上好", "good morning", "早安" },
        ["Home_Greeting_Afternoon"] = new[] { "下午好", "good afternoon", "午安" },
        ["Home_Greeting_Evening"] = new[] { "晚上好", "good evening", "晚安" },
        ["Home_Greeting_Night"] = new[] { "夜深了，注意休息", "it is late, take a rest", "夜深了，早點休息" },
        ["Home_GreetingSub.Text"] = new[] { "今天想做点什么？", "What would you like to do today?", "今天想做點什麼？" },
        ["Home_Category_All"] = new[] { "全部", "All", "全部" },
        ["Home_Category_Dev"] = new[] { "开发", "Development", "開發" },
        ["Home_Category_System"] = new[] { "系统", "System", "系統" },
        ["Home_Category_Network"] = new[] { "网络", "Network", "網路" },
        ["Home_Category_Office"] = new[] { "办公", "Office", "辦公" },
        ["Home_Category_Media"] = new[] { "多媒体", "Media", "多媒體" },
        ["Home_Category_Security"] = new[] { "安全", "Security", "安全" },
        ["Home_Category_Other"] = new[] { "其他", "Other", "其他" },

        ["Settings_Title.Text"] = new[] { "设置", "Settings", "設定" },
        ["Settings_Language_Title.Text"] = new[] { "语言", "Language", "語言" },
        ["Settings_Language_Description.Text"] = new[] { "更改 lt0vstool 的显示语言，更改后自动重启", "Change the display language of lt0vstool. The app restarts automatically.", "變更 lt0vstool 的顯示語言，變更後自動重新啟動" },
        ["Settings_Language_Follow.Content"] = new[] { "跟随系统", "System default", "跟隨系統" },
        ["Settings_Language_Chinese.Content"] = new[] { "简体中文", "简体中文", "简体中文" },
        ["Settings_Language_English.Content"] = new[] { "English", "English", "English" },
        ["Settings_Theme_Title.Text"] = new[] { "主题", "Theme", "主題" },
        ["Settings_Theme_Description.Text"] = new[] { "设置程序的主题风格", "Set the theme style of the app", "設定程式的主題風格" },
        ["Settings_Theme_Follow.Content"] = new[] { "跟随系统", "System default", "跟隨系統" },
        ["Settings_Theme_Light.Content"] = new[] { "浅色", "Light", "淺色" },
        ["Settings_Theme_Dark.Content"] = new[] { "深色", "Dark", "深色" },
        ["Settings_Mica_Title.Text"] = new[] { "使用 Mica 窗口材质", "Mica window material", "使用 Mica 視窗材質" },
        ["Settings_Mica_Description.Text"] = new[] { "使用 Windows 11 Mica 窗口透明材质", "Use the Windows 11 Mica translucent window material", "使用 Windows 11 Mica 視窗透明材質" },
        ["Settings_Mica_Unsupported.Text"] = new[] { "当前系统不支持，需要 Windows 11", "Not supported on this system, Windows 11 required", "目前系統不支援，需要 Windows 11" },
        ["Settings_Update_Title.Text"] = new[] { "自动查找更新", "Check for updates automatically", "自動檢查更新" },
        ["Settings_Update_Description.Text"] = new[] { "每次打开时自动连接 GitHub 查找新版本", "Connect to GitHub and check for new versions on every launch", "每次開啟時自動連線 GitHub 檢查新版本" },
        ["Settings_State_On"] = new[] { "开", "On", "開" },
        ["Settings_State_Off"] = new[] { "关", "Off", "關" },

        ["Update_Title"] = new[] { "发现新版本", "New version available", "發現新版本" },
        ["Update_Version"] = new[] { "最新版本：{0}", "Latest version: {0}", "最新版本：{0}" },
        ["Update_Open"] = new[] { "前往下载", "Download", "前往下載" },
        ["Update_Later"] = new[] { "稍后", "Later", "稍後" },
        ["Tool_Placeholder"] = new[] { "该功能正在开发中。", "This feature is under development.", "此功能正在開發中。" },
        ["Common_Close"] = new[] { "关闭", "Close", "關閉" },

        ["About_Title.Text"] = new[] { "关于", "About", "關於" },
        ["About_Subtitle.Text"] = new[]
        {
            "适用于 Windows 10 及以上的 Windows 多功能工具箱",
            "A multi-purpose Windows toolbox for Windows 10 and later",
            "適用於 Windows 10 及以上的 Windows 多功能工具箱"
        },
        ["About_SectionInfo.Text"] = new[] { "应用信息", "Application", "應用程式資訊" },
        ["About_SectionLinks.Text"] = new[] { "相关链接", "Links", "相關連結" },
        ["About_Author.Text"] = new[] { "作者", "Author", "作者" },
        ["About_AuthorName.Text"] = new[] { "lt0vst", "lt0vst", "lt0vst" },
        ["About_Version.Text"] = new[] { "版本", "Version", "版本" },
        ["About_License.Text"] = new[] { "许可证", "License", "授權條款" },
        ["About_LicenseValue.Text"] = new[] { "Apache-2.0", "Apache-2.0", "Apache-2.0" },
        ["About_Platform.Text"] = new[] { "平台", "Platform", "平台" },
        ["About_Repo.Content"] = new[] { "GitHub 仓库", "GitHub repository", "GitHub 儲存庫" },
        ["About_RepoDesc.Text"] = new[] { "查看源代码与提交记录", "Browse the source code and commits", "檢視原始碼與提交紀錄" },
        ["About_LicenseUrl.Content"] = new[] { "许可证官网", "License website", "授權條款官網" },
        ["About_LicenseUrlDesc.Text"] = new[] { "Apache License 2.0 官方说明", "Official Apache License 2.0 page", "Apache License 2.0 官方說明" },
        ["About_LicenseFile.Content"] = new[] { "许可证全文", "Full license text", "授權條款全文" },
        ["About_LicenseFileDesc.Text"] = new[] { "本项目使用的许可证全文", "Full text of the license used by this project", "本專案使用的授權條款全文" },

        ["Tool_Json_Name"] = new[] { "JSON 格式化", "JSON Formatter", "JSON 格式化" },
        ["Tool_Json_Desc"] = new[] { "美化、压缩与校验", "Beautify, minify and validate", "美化、壓縮與驗證" },
        ["Tool_Base64_Name"] = new[] { "Base64 编解码", "Base64 Encode / Decode", "Base64 編解碼" },
        ["Tool_Base64_Desc"] = new[] { "文本与文件互转", "Convert between text and files", "文字與檔案互轉" },
        ["Tool_Encoding_Name"] = new[] { "编码转换", "Encoding Converter", "編碼轉換" },
        ["Tool_Encoding_Desc"] = new[] { "HTML / URL / Base64 实体互转", "HTML / URL / Base64 conversion", "HTML / URL / Base64 互轉" },
        ["Tool_Timestamp_Name"] = new[] { "时间戳转换", "Timestamp Converter", "時間戳轉換" },
        ["Tool_Timestamp_Desc"] = new[] { "Unix 时间与日期互转", "Unix time and date conversion", "Unix 時間與日期互轉" },
        ["Tool_Regex_Name"] = new[] { "正则测试", "Regex Tester", "正規表示式測試" },
        ["Tool_Regex_Desc"] = new[] { "实时匹配与分组", "Live matching and groups", "即時比對與群組" },
        ["Tool_Url_Name"] = new[] { "URL 编解码", "URL Encode / Decode", "URL 編解碼" },
        ["Tool_Url_Desc"] = new[] { "网址参数转义与还原", "Escape and restore URL parameters", "網址參數跳脫與還原" },
        ["Tool_Uuid_Name"] = new[] { "UUID 生成", "UUID Generator", "UUID 產生" },
        ["Tool_Uuid_Desc"] = new[] { "批量生成唯一标识", "Generate unique identifiers", "批次產生唯一識別碼" },
        ["Tool_Case_Name"] = new[] { "命名风格转换", "Case Converter", "命名風格轉換" },
        ["Tool_Case_Desc"] = new[] { "驼峰 / 下划线 / 短横线", "Camel / snake / kebab case", "駝峰 / 底線 / 短橫" },
        ["Tool_Password_Name"] = new[] { "随机密码生成", "Password Generator", "隨機密碼產生" },
        ["Tool_Password_Desc"] = new[] { "自定义长度与字符集", "Custom length and character set", "自訂長度與字元集" },
        ["Tool_Hash_Name"] = new[] { "哈希计算", "Hash Calculator", "雜湊計算" },
        ["Tool_Hash_Desc"] = new[] { "MD5 / SHA1 / SHA256", "MD5 / SHA1 / SHA256", "MD5 / SHA1 / SHA256" },
        ["Tool_TextDiff_Name"] = new[] { "文本对比", "Text Diff", "文字比對" },
        ["Tool_TextDiff_Desc"] = new[] { "逐行比对差异", "Line-by-line comparison", "逐行比對差異" },
        ["Tool_WordCount_Name"] = new[] { "字数统计", "Word Counter", "字數統計" },
        ["Tool_WordCount_Desc"] = new[] { "字符、单词与行数", "Characters, words and lines", "字元、單字與行數" },
        ["Tool_Color_Name"] = new[] { "颜色转换", "Color Converter", "顏色轉換" },
        ["Tool_Color_Desc"] = new[] { "HEX / RGB / HSL 互转", "HEX / RGB / HSL conversion", "HEX / RGB / HSL 互轉" },
        ["Tool_UnitConvert_Name"] = new[] { "单位换算", "Unit Converter", "單位換算" },
        ["Tool_UnitConvert_Desc"] = new[] { "长度、重量、温度", "Length, weight, temperature", "長度、重量、溫度" },
        ["Tool_Random_Name"] = new[] { "随机数生成", "Random Number", "隨機數產生" },
        ["Tool_Random_Desc"] = new[] { "指定范围内随机取值", "Random value in a range", "指定範圍內隨機取值" },
        ["Tool_SystemInfo_Name"] = new[] { "系统信息", "System Info", "系統資訊" },
        ["Tool_SystemInfo_Desc"] = new[] { "硬件与运行环境", "Hardware and runtime environment", "硬體與執行環境" },
        ["Tool_Cron_Name"] = new[] { "Cron 表达式解析", "Cron Parser", "Cron 運算式解析" },
        ["Tool_Cron_Desc"] = new[] { "查看下次执行时间", "Show upcoming run times", "查看下次執行時間" },
        ["Tool_SqlFormat_Name"] = new[] { "SQL 格式化", "SQL Formatter", "SQL 格式化" },
        ["Tool_SqlFormat_Desc"] = new[] { "压缩与缩进 SQL 语句", "Minify and indent SQL", "壓縮與縮排 SQL 語句" },
        ["Tool_Escape_Name"] = new[] { "转义字符转换", "Escape Converter", "跳脫字元轉換" },
        ["Tool_Escape_Desc"] = new[] { "JSON / 代码字符串转义", "JSON / code string escaping", "JSON / 程式字串跳脫" },
        ["Tool_Strength_Name"] = new[] { "密码强度检测", "Password Strength", "密碼強度偵測" },
        ["Tool_Strength_Desc"] = new[] { "评估密码安全等级", "Evaluate password security", "評估密碼安全等級" },
        ["Tool_LineNumber_Name"] = new[] { "行号添加/去除", "Line Number Tool", "行號加入/移除" },
        ["Tool_LineNumber_Desc"] = new[] { "批量处理文本行号", "Batch process text line numbers", "批次處理文字行號" },
        ["Tool_DateCalc_Name"] = new[] { "日期计算", "Date Calculator", "日期計算" },
        ["Tool_DateCalc_Desc"] = new[] { "日期间隔与推算", "Date difference and offset", "日期間隔與推算" },
        ["Tool_SortText_Name"] = new[] { "文本排序", "Text Sorter", "文字排序" },
        ["Tool_SortText_Desc"] = new[] { "按行排序文本", "Sort text lines", "依行排序文字" },
        ["Tool_Dedup_Name"] = new[] { "文本去重", "Text Deduplicator", "文字重複移除" },
        ["Tool_Dedup_Desc"] = new[] { "移除重复行并统计", "Remove duplicate lines", "移除重複行並統計" },
        ["Tool_SizeConvert_Name"] = new[] { "图片尺寸换算", "Image Size Ratio", "圖片尺寸換算" },
        ["Tool_SizeConvert_Desc"] = new[] { "按比例缩放尺寸", "Scale dimensions by ratio", "依比例縮放尺寸" },
        ["Tool_SpeedConvert_Name"] = new[] { "速度换算", "Speed Converter", "速度換算" },
        ["Tool_SpeedConvert_Desc"] = new[] { "km/h、m/s、节", "km/h, m/s, knots", "km/h、m/s、節" },
        ["Tool_TimeLength_Name"] = new[] { "时长换算", "Duration Converter", "時長換算" },
        ["Tool_TimeLength_Desc"] = new[] { "秒、分、时、天", "Seconds, minutes, hours, days", "秒、分、時、天" },
        ["Tool_Bmi_Name"] = new[] { "BMI 计算", "BMI Calculator", "BMI 計算" },
        ["Tool_Bmi_Desc"] = new[] { "身高体重指数与健康区间", "Body mass index and range", "身高體重指數與健康區間" },
        ["Tool_Roman_Name"] = new[] { "罗马数字转换", "Roman Numerals", "羅馬數字轉換" },
        ["Tool_Roman_Desc"] = new[] { "阿拉伯数字与罗马数字互转", "Arabic and Roman conversion", "阿拉伯數字與羅馬數字互轉" },
        ["Tool_NumberBase_Name"] = new[] { "进制转换", "Number Base Converter", "進制轉換" },
        ["Tool_NumberBase_Desc"] = new[] { "2 / 8 / 10 / 16 进制互转", "Convert between 2 / 8 / 10 / 16", "2 / 8 / 10 / 16 進制互轉" },
        ["Tool_EnvPath_Name"] = new[] { "环境路径查看", "Environment Paths", "環境路徑查看" },
        ["Tool_EnvPath_Desc"] = new[] { "常用系统目录一览", "Common system directories", "常用系統目錄一覽" },
        ["Tool_Mouse_Name"] = new[] { "鼠标操控", "Mouse Control", "滑鼠操控" },
        ["Tool_Mouse_Desc"] = new[] { "移动光标、模拟点击与滚轮，可切换新旧 API", "Move cursor, simulate clicks and wheel, switchable API", "移動游標、模擬點擊與滾輪，可切換新舊 API" },
        ["Tool_HiddenPanels_Name"] = new[] { "Windows 隐藏功能", "Windows Hidden Panels", "Windows 隱藏功能" },
        ["Tool_HiddenPanels_Desc"] = new[] { "一键打开系统隐藏的管理界面", "Open hidden system management panels with one click", "一鍵開啟系統隱藏的管理介面" },
        ["Tool_HiddenPanels_Failed"] = new[] { "打开失败：", "Failed to open: ", "開啟失敗：" },
        ["Panels_GodMode_Name"] = new[] { "上帝模式", "God Mode", "上帝模式" },
        ["Panels_GodMode_Desc"] = new[] { "计算机全部设置项汇总面板（约 200 项）", "All-in-one control panel with about 200 settings", "電腦全部設定項彙總面板（約 200 項）" },
        ["Panels_DeviceManager_Name"] = new[] { "设备管理器", "Device Manager", "裝置管理員" },
        ["Panels_DeviceManager_Desc"] = new[] { "查看与管理系统硬件、驱动、冲突设备", "View and manage hardware, drivers and conflicting devices", "檢視與管理系統硬體、驅動程式、衝突裝置" },
        ["Panels_DiskManager_Name"] = new[] { "磁盘管理", "Disk Management", "磁碟管理" },
        ["Panels_DiskManager_Desc"] = new[] { "分区、格式化、调整卷大小", "Partition, format and resize volumes", "分割、格式化、調整磁碟區大小" },
        ["Panels_Services_Name"] = new[] { "服务管理器", "Services", "服務管理員" },
        ["Panels_Services_Desc"] = new[] { "管理后台服务与启动类型", "Manage background services and startup types", "管理背景服務與啟動類型" },
        ["Panels_GroupPolicy_Name"] = new[] { "组策略编辑器", "Group Policy Editor", "群組原則編輯器" },
        ["Panels_GroupPolicy_Desc"] = new[] { "调整系统高级策略与限制项", "Adjust advanced system policies and restrictions", "調整系統進階原則與限制項" },
        ["Panels_AdvancedPower_Name"] = new[] { "高级电源设置", "Advanced Power Settings", "進階電源設定" },
        ["Panels_AdvancedPower_Desc"] = new[] { "处理器状态、睡眠、硬盘超时等隐藏项", "Hidden options for processor state, sleep and disk timeout", "處理器狀態、睡眠、硬碟逾時等隱藏項" },
        ["Panels_Network_Name"] = new[] { "网络连接", "Network Connections", "網路連線" },
        ["Panels_Network_Desc"] = new[] { "管理网卡、适配器与连接配置", "Manage adapters and connection settings", "管理網卡、介面卡與連線設定" },
        ["Panels_Startup_Name"] = new[] { "当前用户启动项", "User Startup Folder", "目前使用者啟動項" },
        ["Panels_Startup_Desc"] = new[] { "打开当前用户的开机自启目录", "Open the current user startup folder", "開啟目前使用者的開機自啟目錄" },
        ["Panels_EnvUser_Name"] = new[] { "环境变量编辑器", "Environment Variables", "環境變數編輯器" },
        ["Panels_EnvUser_Desc"] = new[] { "编辑 PATH 等用户与系统环境变量", "Edit user and system variables such as PATH", "編輯 PATH 等使用者與系統環境變數" },
        ["Panels_SystemProperties_Name"] = new[] { "系统属性高级设置", "Advanced System Properties", "系統內容進階設定" },
        ["Panels_SystemProperties_Desc"] = new[] { "性能选项、虚拟内存、远程、系统还原", "Performance options, virtual memory, remote access", "效能選項、虛擬記憶體、遠端、系統還原" },
        ["Panels_StartupApps_Name"] = new[] { "启动应用管理", "Startup Apps", "啟動應用程式管理" },
        ["Panels_StartupApps_Desc"] = new[] { "查看并禁用开机自启的应用程序", "View and disable apps launched at sign-in", "檢視並停用開機自啟的應用程式" },
        ["Panels_Fonts_Name"] = new[] { "字体管理", "Fonts", "字型管理" },
        ["Panels_Fonts_Desc"] = new[] { "查看、安装与删除系统字体", "View, install and remove fonts", "檢視、安裝與刪除字型" },
        ["Panels_Sound_Name"] = new[] { "声音设备面板", "Sound Devices", "音效裝置面板" },
        ["Panels_Sound_Desc"] = new[] { "播放/录制设备、音效与采样率设置", "Playback, recording devices and sound settings", "播放/錄製裝置、音效與取樣率設定" },
        ["Panels_DevicesPrinters_Name"] = new[] { "设备与打印机", "Devices and Printers", "裝置與印表機" },
        ["Panels_DevicesPrinters_Desc"] = new[] { "管理打印机、扫描仪与外设", "Manage printers, scanners and peripherals", "管理印表機、掃描器與周邊裝置" },
        ["Panels_StorageSense_Name"] = new[] { "存储感知", "Storage Sense", "儲存感知" },
        ["Panels_StorageSense_Desc"] = new[] { "自动清理临时文件与回收站", "Automatically clean temp files and recycle bin", "自動清理暫存檔與資源回收筒" },
        ["Panels_OptionalFeatures_Name"] = new[] { "可选功能管理", "Optional Features", "選用功能管理" },
        ["Panels_OptionalFeatures_Desc"] = new[] { "安装或移除 .NET、语言包等系统组件", "Install or remove system components such as .NET", "安裝或移除 .NET、語言包等系統元件" },
        ["Panels_SystemInfoApp_Name"] = new[] { "系统信息报告", "System Information", "系統資訊報告" },
        ["Panels_SystemInfoApp_Desc"] = new[] { "打开 msinfo32 查看完整硬件与环境报告", "Open msinfo32 for a full hardware report", "開啟 msinfo32 檢視完整硬體與環境報告" },
        ["Panels_DriverStore_Name"] = new[] { "已安装驱动包列表", "Installed Driver Packages", "已安裝驅動程式包清單" },
        ["Panels_DriverStore_Desc"] = new[] { "列出系统内所有驱动包及 OEM 编号", "List all driver packages and OEM numbers", "列出系統內所有驅動程式包及 OEM 編號" },
        ["Panels_Reliability_Name"] = new[] { "可靠性监视器", "Reliability Monitor", "可靠性監視器" },
        ["Panels_Reliability_Desc"] = new[] { "查看崩溃、安装与错误的历史记录", "View history of crashes, installs and errors", "檢視當機、安裝與錯誤的歷史記錄" },
        ["Panels_EventViewer_Name"] = new[] { "事件查看器", "Event Viewer", "事件檢視器" },
        ["Panels_EventViewer_Desc"] = new[] { "查看系统、应用与安全日志的详细记录", "Inspect system, application and security logs", "檢視系統、應用程式與安全性記錄的詳細內容" },
        ["Panels_TaskScheduler_Name"] = new[] { "任务计划程序", "Task Scheduler", "工作排程器" },
        ["Panels_TaskScheduler_Desc"] = new[] { "管理系统定时任务与触发条件", "Manage scheduled tasks and triggers", "管理系統排程工作與觸發條件" },
        ["Panels_LocalSecurity_Name"] = new[] { "本地安全策略", "Local Security Policy", "本機安全性原則" },
        ["Panels_LocalSecurity_Desc"] = new[] { "配置密码、审核与账户安全策略", "Configure password, audit and account policies", "設定密碼、稽核與帳戶安全性原則" },
        ["Panels_Registry_Name"] = new[] { "注册表编辑器", "Registry Editor", "登錄編輯器" },
        ["Panels_Registry_Desc"] = new[] { "打开 regedit 修改系统深层配置", "Open regedit to modify deep system settings", "開啟 regedit 修改系統深層設定" },
        ["Panels_PerfMon_Name"] = new[] { "性能监视器", "Performance Monitor", "效能監視器" },
        ["Panels_PerfMon_Desc"] = new[] { "实时监控 CPU、内存与磁盘计数器", "Monitor CPU, memory and disk counters in real time", "即時監控 CPU、記憶體與磁碟計數器" },
        ["Panels_ResourceMonitor_Name"] = new[] { "资源监视器", "Resource Monitor", "資源監視器" },
        ["Panels_ResourceMonitor_Desc"] = new[] { "按进程查看 CPU、磁盘与网络占用", "View per-process CPU, disk and network usage", "依處理程序檢視 CPU、磁碟與網路使用量" },
        ["Panels_ComputerMgmt_Name"] = new[] { "计算机管理", "Computer Management", "電腦管理" },
        ["Panels_ComputerMgmt_Desc"] = new[] { "集中管理设备、磁盘、服务与用户", "Centralize device, disk, service and user management", "集中管理裝置、磁碟、服務與使用者" },
        ["Panels_Firewall_Name"] = new[] { "高级防火墙设置", "Windows Firewall", "進階防火牆設定" },
        ["Panels_Firewall_Desc"] = new[] { "配置入站出站规则与端口开放", "Configure inbound/outbound rules and ports", "設定輸入輸出規則與連接埠開放" },
        ["Panels_LocalUsers_Name"] = new[] { "本地用户与组", "Local Users and Groups", "本機使用者與群組" },
        ["Panels_LocalUsers_Desc"] = new[] { "管理账户、权限与用户组", "Manage accounts, permissions and groups", "管理帳戶、權限與使用者群組" },
        ["Panels_SysRestore_Name"] = new[] { "系统还原", "System Restore", "系統還原" },
        ["Panels_SysRestore_Desc"] = new[] { "从还原点恢复系统状态", "Restore the system from a restore point", "從還原點還原系統狀態" },
        ["Panels_CleanMgr_Name"] = new[] { "磁盘清理工具", "Disk Cleanup", "磁碟清理工具" },
        ["Panels_CleanMgr_Desc"] = new[] { "清理临时文件、系统缓存与旧版本", "Clean temp files, caches and old versions", "清理暫存檔、系統快取與舊版本" },
        ["Panels_SharedFolders_Name"] = new[] { "共享文件夹管理", "Shared Folders", "共用資料夾管理" },
        ["Panels_SharedFolders_Desc"] = new[] { "查看已共享目录、会话与打开的文件", "View shares, sessions and open files", "檢視已共用目錄、工作階段與開啟的檔案" },
        ["Panels_OdbcAdmin_Name"] = new[] { "ODBC 数据源管理", "ODBC Data Sources", "ODBC 資料來源管理" },
        ["Panels_OdbcAdmin_Desc"] = new[] { "配置数据库驱动与连接数据源", "Configure database drivers and data sources", "設定資料庫驅動程式與連線資料來源" },

        ["ToolDetail_InputJson"] = new[] { "输入 JSON", "Input JSON", "輸入 JSON" },
        ["ToolDetail_InputJsonPlaceholder"] = new[] { "粘贴 JSON 文本…", "Paste JSON text…", "貼上 JSON 文字…" },
        ["ToolDetail_Output"] = new[] { "输出", "Output", "輸出" },
        ["ToolDetail_OutputJsonPlaceholder"] = new[] { "格式化结果…", "Formatted result…", "格式化結果…" },
        ["ToolDetail_Format"] = new[] { "格式化", "Format", "格式化" },
        ["ToolDetail_Compress"] = new[] { "压缩", "Minify", "壓縮" },
        ["ToolDetail_Copy"] = new[] { "复制结果", "Copy result", "複製結果" },
        ["Mouse_X"] = new[] { "横坐标 X", "X coordinate", "橫座標 X" },
        ["Mouse_Y"] = new[] { "纵坐标 Y", "Y coordinate", "縱座標 Y" },
        ["Mouse_Current"] = new[] { "当前光标位置：X = {0}，Y = {1}", "Cursor position: X = {0}, Y = {1}", "目前游標位置：X = {0}，Y = {1}" },
        ["Mouse_Read"] = new[] { "读取坐标", "Read position", "讀取座標" },
        ["Mouse_Move"] = new[] { "移动光标", "Move cursor", "移動游標" },
        ["Mouse_MovedTo"] = new[] { "光标已移动到 X = {0}，Y = {1}", "Cursor moved to X = {0}, Y = {1}", "游標已移動到 X = {0}，Y = {1}" },
        ["Mouse_MoveFailed"] = new[] { "移动失败：坐标超出屏幕范围或权限不足", "Move failed: coordinate out of range or permission denied", "移動失敗：座標超出螢幕範圍或權限不足" },
        ["Mouse_Left"] = new[] { "左键单击", "Left click", "左鍵單擊" },
        ["Mouse_Right"] = new[] { "右键单击", "Right click", "右鍵單擊" },
        ["Mouse_Middle"] = new[] { "中键单击", "Middle click", "中鍵單擊" },
        ["Mouse_Double"] = new[] { "左键双击", "Double click", "左鍵雙擊" },
        ["Mouse_Clicked"] = new[] { "已发送点击事件", "Click event sent", "已送出點擊事件" },
        ["Mouse_ScrollUp"] = new[] { "向上滚动", "Scroll up", "向上捲動" },
        ["Mouse_ScrollDown"] = new[] { "向下滚动", "Scroll down", "向下捲動" },
        ["Mouse_Scrolled"] = new[] { "已发送滚动事件", "Scroll event sent", "已送出捲動事件" },
        ["Mouse_Legacy"] = new[] { "使用旧版 API（mouse_event）", "Use legacy API (mouse_event)", "使用舊版 API（mouse_event）" },
        ["Mouse_LegacyOn"] = new[] { "旧版", "Legacy", "舊版" },
        ["Mouse_LegacyOff"] = new[] { "新版", "Modern", "新版" },
        ["Mouse_LegacyDesc"] = new[] { "新版使用 SendInput，兼容现代程序与游戏；旧版使用 mouse_even", "Modern uses SendInput, compatible with modern apps and games; legacy uses mouse_event", "新版使用 SendInput，相容現代程式與遊戲；舊版使用 mouse_even" },
        ["Mouse_ApiLegacy"] = new[] { "已切换为旧版 API（mouse_event）", "Switched to legacy API (mouse_event)", "已切換為舊版 API（mouse_event）" },
        ["Mouse_ApiModern"] = new[] { "已切换为新版 API（SendInput）", "Switched to modern API (SendInput)", "已切換為新版 API（SendInput）" },
        ["Hotkey_Add"] = new[] { "+ 快捷键", "+ Hotkey", "+ 快速鍵" },
        ["Hotkey_Title"] = new[] { "添加全局快捷键", "Add Global Hotkey", "新增全域快速鍵" },
        ["Hotkey_DialogDesc"] = new[] { "勾选修饰键并选择主键，保存后在任意窗口按下即可执行该操作", "Choose modifier keys and a main key, then press it in any window to run this action", "勾選修飾鍵並選擇主鍵，儲存後在任意視窗按下即可執行該操作" },
        ["Hotkey_Close"] = new[] { "关闭", "Close", "關閉" },
        ["Hotkey_Duplicate"] = new[] { "该组合键已绑定到其他功能", "This combination is already bound to another function", "該組合鍵已綁定到其他功能" },
        ["Hotkey_None"] = new[] { "未设置", "Not set", "未設定" },
        ["Mouse_HotkeyTitle"] = new[] { "全局快捷键", "Global Hotkey", "全域快速鍵" },
        ["Mouse_HotkeyDesc"] = new[] { "在任意窗口按下组合键即可读取光标坐标，无需切回本工具", "Press the hotkey in any window to read the cursor position without switching back", "在任意視窗按下組合鍵即可讀取游標座標，無需切回本工具" },
        ["Mouse_HotkeyKey"] = new[] { "主键", "Main key", "主鍵" },
        ["Mouse_HotkeyCurrent"] = new[] { "当前快捷键：{0}", "Current hotkey: {0}", "目前快速鍵：{0}" },
        ["Mouse_HotkeyNone"] = new[] { "尚未设置快捷键", "No hotkey set", "尚未設定快速鍵" },
        ["Mouse_HotkeySave"] = new[] { "保存快捷键", "Save hotkey", "儲存快速鍵" },
        ["Mouse_HotkeyClear"] = new[] { "清除", "Clear", "清除" },
        ["Mouse_HotkeySaved"] = new[] { "快捷键已生效", "Hotkey is now active", "快速鍵已生效" },
        ["Mouse_HotkeyCleared"] = new[] { "快捷键已清除", "Hotkey cleared", "快速鍵已清除" },
        ["Mouse_HotkeyInvalid"] = new[] { "请至少选择一个修饰键（Ctrl / Alt / Shift / Win）", "Select at least one modifier key (Ctrl / Alt / Shift / Win)", "請至少選擇一個修飾鍵（Ctrl / Alt / Shift / Win）" },
        ["Mouse_HotkeyConflict"] = new[] { "快捷键注册失败，可能已被其他程序占用", "Failed to register hotkey, it may be taken by another program", "快速鍵登錄失敗，可能已被其他程式佔用" },
        ["ToolDetail_Refresh"] = new[] { "刷新", "Refresh", "重新整理" },
        ["ToolDetail_Loading"] = new[] { "正在读取系统信息…", "Reading system information…", "正在讀取系統資訊…" },
        ["ToolDetail_ParseFailed"] = new[] { "解析失败：", "Parse failed: ", "解析失敗：" },
        ["ToolDetail_InputText"] = new[] { "输入文本", "Input text", "輸入文字" },
        ["ToolDetail_InputBase64Placeholder"] = new[] { "要编码或解码的内容…", "Content to encode or decode…", "要編碼或解碼的內容…" },
        ["ToolDetail_OutputPlaceholder"] = new[] { "结果…", "Result…", "結果…" },
        ["ToolDetail_Encode"] = new[] { "编码", "Encode", "編碼" },
        ["ToolDetail_Decode"] = new[] { "解码", "Decode", "解碼" },
        ["ToolDetail_DecodeInvalidBase64"] = new[] { "解码失败：不是有效的 Base64 字符串。", "Decode failed: not a valid Base64 string.", "解碼失敗：不是有效的 Base64 字串。" },
        ["ToolDetail_DecodeFailed"] = new[] { "解码失败。", "Decode failed.", "解碼失敗。" },
        ["ToolDetail_CurrentTimestamp"] = new[] { "当前时间戳", "Current timestamp", "目前時間戳" },
        ["ToolDetail_Timestamp"] = new[] { "时间戳", "Timestamp", "時間戳" },
        ["ToolDetail_TimestampPlaceholder"] = new[] { "例如 1700000000", "e.g. 1700000000", "例如 1700000000" },
        ["ToolDetail_Time"] = new[] { "时间", "Time", "時間" },
        ["ToolDetail_TimePlaceholder"] = new[] { "例如 2023-11-15 06:13:20", "e.g. 2023-11-15 06:13:20", "例如 2023-11-15 06:13:20" },
        ["ToolDetail_ToTime"] = new[] { "转时间", "To time", "轉時間" },
        ["ToolDetail_ToTimestamp"] = new[] { "转时间戳", "To timestamp", "轉時間戳" },
        ["ToolDetail_InvalidTimestamp"] = new[] { "无效的时间戳。", "Invalid timestamp.", "無效的時間戳。" },
        ["ToolDetail_InvalidTime"] = new[] { "无效的时间。", "Invalid time.", "無效的時間。" },
        ["ToolDetail_RegexPattern"] = new[] { "正则表达式", "Regular expression", "正規表示式" },
        ["ToolDetail_RegexPatternPlaceholder"] = new[] { @"例如 \d+", @"e.g. \d+", @"例如 \d+" },
        ["ToolDetail_TestText"] = new[] { "测试文本", "Test text", "測試文字" },
        ["ToolDetail_TestTextPlaceholder"] = new[] { "用于匹配的文本…", "Text to match against…", "用於比對的文字…" },
        ["ToolDetail_MatchResult"] = new[] { "匹配结果", "Match result", "比對結果" },
        ["ToolDetail_Match"] = new[] { "匹配", "Match", "比對" },
        ["ToolDetail_NoMatch"] = new[] { "没有匹配项。", "No matches.", "沒有符合項目。" },
        ["ToolDetail_MatchAt"] = new[] { "位置", "at index", "位置" },
        ["ToolDetail_MatchCountFormat"] = new[] { "共 {0} 个匹配：", "{0} matches:", "共 {0} 個符合：" },
        ["ToolDetail_RegexInvalid"] = new[] { "正则无效：", "Invalid regex: ", "正規表示式無效：" },
        ["ToolDetail_HashPlaceholder"] = new[] { "要计算哈希的内容…", "Content to hash…", "要計算雜湊的內容…" },
        ["ToolDetail_HashOutputPlaceholder"] = new[] { "哈希值…", "Hash value…", "雜湊值…" },
        ["ToolDetail_Number"] = new[] { "数值", "Value", "數值" },
        ["ToolDetail_NumberPlaceholder"] = new[] { "例如 1024", "e.g. 1024", "例如 1024" },
        ["ToolDetail_ConvertResult"] = new[] { "换算结果", "Conversion result", "換算結果" },
        ["ToolDetail_ConvertBytes"] = new[] { "换算字节", "Convert bytes", "換算位元組" },
        ["ToolDetail_InvalidNumber"] = new[] { "请输入有效数字。", "Please enter a valid number.", "請輸入有效數字。" },
        ["ToolDetail_Byte"] = new[] { "字节", "Bytes", "位元組" },
        ["ToolDetail_KiloByte"] = new[] { "千字节", "Kilobytes", "千位元組" },
        ["ToolDetail_MegaByte"] = new[] { "兆字节", "Megabytes", "兆位元組" },
        ["ToolDetail_GigaByte"] = new[] { "吉字节", "Gigabytes", "吉位元組" },
        ["ToolDetail_TeraByte"] = new[] { "太字节", "Terabytes", "太位元組" },
        ["ToolDetail_QrInput"] = new[] { "输入内容", "Input content", "輸入內容" },
        ["ToolDetail_QrPlaceholder"] = new[] { "要生成二维码的文本或链接…", "Text or link to generate a QR code…", "要產生 QR Code 的文字或連結…" },

        ["ToolDetail_UrlEncode"] = new[] { "编码", "Encode", "編碼" },
        ["ToolDetail_UrlDecode"] = new[] { "解码", "Decode", "解碼" },
        ["ToolDetail_UrlPlaceholder"] = new[] { "要转义的网址或参数…", "URL or parameter to escape…", "要跳脫的網址或參數…" },
        ["ToolDetail_UrlFailed"] = new[] { "解码失败：格式无效。", "Decode failed: invalid format.", "解碼失敗：格式無效。" },

        ["ToolDetail_UuidCount"] = new[] { "生成数量", "Count", "產生數量" },
        ["ToolDetail_Generate"] = new[] { "生成", "Generate", "產生" },
        ["ToolDetail_UuidOutput"] = new[] { "生成结果", "Generated UUIDs", "產生結果" },
        ["ToolDetail_InvalidCount"] = new[] { "请输入 1 到 100 之间的数量。", "Enter a count between 1 and 100.", "請輸入 1 到 100 之間的數量。" },

        ["ToolDetail_CaseInput"] = new[] { "输入文本", "Input text", "輸入文字" },
        ["ToolDetail_CasePlaceholder"] = new[] { "粘贴要转换的单词或句子…", "Paste words or a sentence to convert…", "貼上要轉換的單字或句子…" },
        ["ToolDetail_CaseOutput"] = new[] { "转换结果", "Conversion result", "轉換結果" },
        ["ToolDetail_CaseUpper"] = new[] { "全大写", "UPPERCASE", "全大寫" },
        ["ToolDetail_CaseLower"] = new[] { "全小写", "lowercase", "全小寫" },
        ["ToolDetail_CaseCamel"] = new[] { "驼峰命名", "camelCase", "駝峰命名" },
        ["ToolDetail_CasePascal"] = new[] { "首字母大写", "PascalCase", "首字母大寫" },
        ["ToolDetail_CaseSnake"] = new[] { "下划线命名", "snake_case", "底線命名" },
        ["ToolDetail_CaseKebab"] = new[] { "短横线命名", "kebab-case", "短橫線命名" },
        ["ToolDetail_CaseTitle"] = new[] { "单词首字母", "Title Case", "單字首字母" },

        ["ToolDetail_PasswordLength"] = new[] { "密码长度", "Length", "密碼長度" },
        ["ToolDetail_PasswordOptions"] = new[] { "字符集", "Character sets", "字元集" },
        ["ToolDetail_PasswordUpper"] = new[] { "大写字母", "Uppercase", "大寫字母" },
        ["ToolDetail_PasswordLower"] = new[] { "小写字母", "Lowercase", "小寫字母" },
        ["ToolDetail_PasswordDigits"] = new[] { "数字", "Digits", "數字" },
        ["ToolDetail_PasswordSymbols"] = new[] { "符号", "Symbols", "符號" },
        ["ToolDetail_PasswordOutput"] = new[] { "生成结果", "Generated password", "產生結果" },
        ["ToolDetail_PasswordNoSet"] = new[] { "请至少选择一种字符集。", "Select at least one character set.", "請至少選擇一種字元集。" },

        ["ToolDetail_DiffLeft"] = new[] { "原始文本", "Original text", "原始文字" },
        ["ToolDetail_DiffRight"] = new[] { "对比文本", "Compared text", "比對文字" },
        ["ToolDetail_DiffPlaceholder"] = new[] { "粘贴要对比的内容…", "Paste content to compare…", "貼上要比對的內容…" },
        ["ToolDetail_DiffOutput"] = new[] { "差异结果", "Differences", "差異結果" },
        ["ToolDetail_DiffCompare"] = new[] { "对比", "Compare", "比對" },
        ["ToolDetail_DiffSame"] = new[] { "两段文本完全一致。", "Both texts are identical.", "兩段文字完全一致。" },
        ["ToolDetail_DiffAdd"] = new[] { "新增", "Add", "新增" },
        ["ToolDetail_DiffRemove"] = new[] { "删除", "Remove", "刪除" },
        ["ToolDetail_DiffLine"] = new[] { "行", "Line", "行" },

        ["ToolDetail_WordInput"] = new[] { "输入文本", "Input text", "輸入文字" },
        ["ToolDetail_WordPlaceholder"] = new[] { "粘贴要统计的文本…", "Paste text to count…", "貼上要統計的文字…" },
        ["ToolDetail_WordOutput"] = new[] { "统计结果", "Statistics", "統計結果" },
        ["ToolDetail_WordChars"] = new[] { "字符数", "Characters", "字元數" },
        ["ToolDetail_WordCharsNoSpace"] = new[] { "字符数（不含空格）", "Characters (no spaces)", "字元數（不含空格）" },
        ["ToolDetail_WordWords"] = new[] { "单词数", "Words", "單字數" },
        ["ToolDetail_WordLines"] = new[] { "行数", "Lines", "行數" },
        ["ToolDetail_WordParagraphs"] = new[] { "段落数", "Paragraphs", "段落數" },

        ["ToolDetail_ColorInput"] = new[] { "颜色值", "Color value", "顏色值" },
        ["ToolDetail_ColorPlaceholder"] = new[] { "例如 #FF8800 或 rgb(255,136,0)", "e.g. #FF8800 or rgb(255,136,0)", "例如 #FF8800 或 rgb(255,136,0)" },
        ["ToolDetail_ColorOutput"] = new[] { "转换结果", "Conversion result", "轉換結果" },
        ["ToolDetail_ColorConvert"] = new[] { "转换", "Convert", "轉換" },
        ["ToolDetail_ColorInvalid"] = new[] { "无法识别的颜色值。", "Unrecognized color value.", "無法辨識的顏色值。" },
        ["ToolDetail_ColorHex"] = new[] { "HEX", "HEX", "HEX" },
        ["ToolDetail_ColorRgb"] = new[] { "RGB", "RGB", "RGB" },
        ["ToolDetail_ColorHsl"] = new[] { "HSL", "HSL", "HSL" },

        ["ToolDetail_RandomMin"] = new[] { "最小值", "Minimum", "最小值" },
        ["ToolDetail_RandomMax"] = new[] { "最大值", "Maximum", "最大值" },
        ["ToolDetail_RandomCount"] = new[] { "生成数量", "Count", "產生數量" },
        ["ToolDetail_RandomOutput"] = new[] { "生成结果", "Generated numbers", "產生結果" },
        ["ToolDetail_RandomInvalidRange"] = new[] { "最小值必须小于或等于最大值。", "Minimum must be less than or equal to maximum.", "最小值必須小於或等於最大值。" },

        ["ToolDetail_CronExpr"] = new[] { "Cron 表达式", "Cron expression", "Cron 運算式" },
        ["ToolDetail_CronExprPlaceholder"] = new[] { "例如 */5 * * * *", "e.g. */5 * * * *", "例如 */5 * * * *" },
        ["ToolDetail_CronMinutes"] = new[] { "预览条数", "Preview count", "預覽筆數" },
        ["ToolDetail_CronRun"] = new[] { "解析", "Parse", "解析" },
        ["ToolDetail_CronNext"] = new[] { "接下来的执行时间", "Upcoming run times", "接下來的執行時間" },
        ["ToolDetail_CronInvalid"] = new[] { "Cron 表达式无效（应为 5 段：分 时 日 月 周）。", "Invalid cron expression (expected 5 fields: minute hour day month weekday).", "Cron 運算式無效（應為 5 段：分 時 日 月 週）。" },
        ["ToolDetail_CronNone"] = new[] { "未来一年内没有匹配的时间点。", "No matching times within the next year.", "未來一年內沒有符合的時間點。" },

        ["ToolDetail_SqlInput"] = new[] { "输入 SQL", "Input SQL", "輸入 SQL" },
        ["ToolDetail_SqlPlaceholder"] = new[] { "粘贴 SQL 语句…", "Paste SQL statement…", "貼上 SQL 語句…" },
        ["ToolDetail_SqlOutput"] = new[] { "格式化结果", "Formatted SQL", "格式化結果" },
        ["ToolDetail_SqlFormat"] = new[] { "格式化", "Format", "格式化" },
        ["ToolDetail_SqlCompress"] = new[] { "压缩", "Minify", "壓縮" },

        ["ToolDetail_EscapeInput"] = new[] { "原始文本", "Original text", "原始文字" },
        ["ToolDetail_EscapePlaceholder"] = new[] { "粘贴要转义的内容…", "Paste content to escape…", "貼上要跳脫的內容…" },
        ["ToolDetail_EscapeOutput"] = new[] { "转换结果", "Result", "轉換結果" },
        ["ToolDetail_Escape"] = new[] { "转义", "Escape", "跳脫" },
        ["ToolDetail_Unescape"] = new[] { "反转义", "Unescape", "反跳脫" },
        ["ToolDetail_EscapeFailed"] = new[] { "反转义失败：格式无效。", "Unescape failed: invalid format.", "反跳脫失敗：格式無效。" },

        ["ToolDetail_StrengthInput"] = new[] { "待检测密码", "Password to check", "待偵測密碼" },
        ["ToolDetail_StrengthPlaceholder"] = new[] { "输入密码…", "Enter a password…", "輸入密碼…" },
        ["ToolDetail_StrengthOutput"] = new[] { "检测结果", "Result", "偵測結果" },
        ["ToolDetail_StrengthScore"] = new[] { "强度得分", "Score", "強度得分" },
        ["ToolDetail_StrengthLevel"] = new[] { "安全等级", "Level", "安全等級" },
        ["ToolDetail_StrengthLevels"] = new[] { "极弱/弱/一般/强/非常强", "Very weak/Weak/Fair/Strong/Very strong", "極弱/弱/一般/強/非常強" },
        ["ToolDetail_StrengthSuggest"] = new[] { "改进建议", "Suggestions", "改進建議" },
        ["ToolDetail_StrengthEmpty"] = new[] { "请输入密码。", "Please enter a password.", "請輸入密碼。" },
        ["ToolDetail_StrengthNeedLength"] = new[] { "长度至少 8 位", "At least 8 characters", "長度至少 8 位" },
        ["ToolDetail_StrengthNeedUpper"] = new[] { "加入大写字母", "Add uppercase letters", "加入大寫字母" },
        ["ToolDetail_StrengthNeedLower"] = new[] { "加入小写字母", "Add lowercase letters", "加入小寫字母" },
        ["ToolDetail_StrengthNeedDigit"] = new[] { "加入数字", "Add digits", "加入數字" },
        ["ToolDetail_StrengthNeedSymbol"] = new[] { "加入符号", "Add symbols", "加入符號" },

        ["ToolDetail_LineInput"] = new[] { "输入文本", "Input text", "輸入文字" },
        ["ToolDetail_LinePlaceholder"] = new[] { "粘贴多行文本…", "Paste multi-line text…", "貼上多行文字…" },
        ["ToolDetail_LineOutput"] = new[] { "处理结果", "Result", "處理結果" },
        ["ToolDetail_LineAdd"] = new[] { "添加行号", "Add numbers", "加入行號" },
        ["ToolDetail_LineRemove"] = new[] { "去除行号", "Remove numbers", "移除行號" },
        ["ToolDetail_LineStart"] = new[] { "起始行号", "Start number", "起始行號" },
        ["ToolDetail_LineSeparator"] = new[] { "分隔符", "Separator", "分隔符" },

        ["ToolDetail_DateFrom"] = new[] { "起始日期", "Start date", "起始日期" },
        ["ToolDetail_DateTo"] = new[] { "结束日期", "End date", "結束日期" },
        ["ToolDetail_DateDays"] = new[] { "相差天数", "Days between", "相差天數" },
        ["ToolDetail_DateOffset"] = new[] { "偏移天数", "Offset days", "偏移天數" },
        ["ToolDetail_DateResult"] = new[] { "推算结果", "Result", "推算結果" },
        ["ToolDetail_DateCalcBetween"] = new[] { "计算间隔", "Calculate difference", "計算間隔" },
        ["ToolDetail_DateCalcOffset"] = new[] { "日期推算", "Add / subtract days", "日期推算" },
        ["ToolDetail_DateInvalid"] = new[] { "日期格式无效。", "Invalid date format.", "日期格式無效。" },

        ["ToolDetail_SortInput"] = new[] { "输入文本", "Input text", "輸入文字" },
        ["ToolDetail_SortPlaceholder"] = new[] { "每行一条…", "One item per line…", "每行一筆…" },
        ["ToolDetail_SortOutput"] = new[] { "排序结果", "Sorted result", "排序結果" },
        ["ToolDetail_SortAsc"] = new[] { "升序", "Ascending", "遞增" },
        ["ToolDetail_SortDesc"] = new[] { "降序", "Descending", "遞減" },
        ["ToolDetail_SortLength"] = new[] { "按长度", "By length", "依長度" },
        ["ToolDetail_SortReverse"] = new[] { "反转顺序", "Reverse", "反轉順序" },

        ["ToolDetail_DedupInput"] = new[] { "输入文本", "Input text", "輸入文字" },
        ["ToolDetail_DedupPlaceholder"] = new[] { "每行一条…", "One item per line…", "每行一筆…" },
        ["ToolDetail_DedupOutput"] = new[] { "去重结果", "Deduplicated result", "重複移除結果" },
        ["ToolDetail_DedupRun"] = new[] { "去重", "Deduplicate", "移除重複" },
        ["ToolDetail_DedupTrim"] = new[] { "忽略空白", "Ignore whitespace", "忽略空白" },
        ["ToolDetail_DedupStats"] = new[] { "原始 {0} 行，去重后 {1} 行，移除 {2} 行", "{0} lines, {1} after dedupe, {2} removed", "原始 {0} 行，移除重複後 {1} 行，移除 {2} 行" },

        ["ToolDetail_SizeWidth"] = new[] { "原始宽度", "Original width", "原始寬度" },
        ["ToolDetail_SizeHeight"] = new[] { "原始高度", "Original height", "原始高度" },
        ["ToolDetail_SizeRatio"] = new[] { "缩放比例（%）", "Scale (%)", "縮放比例（%）" },
        ["ToolDetail_SizeOutput"] = new[] { "目标尺寸", "Target size", "目標尺寸" },
        ["ToolDetail_SizeCalc"] = new[] { "计算", "Calculate", "計算" },
        ["ToolDetail_SizeResult"] = new[] { "目标尺寸", "Target size", "目標尺寸" },
        ["ToolDetail_SizeAspect"] = new[] { "宽高比", "Aspect ratio", "寬高比" },
        ["ToolDetail_SizePixels"] = new[] { "像素量", "Pixel count", "像素量" },

        ["ToolDetail_SpeedValue"] = new[] { "数值", "Value", "數值" },
        ["ToolDetail_SpeedUnit"] = new[] { "单位", "Unit", "單位" },
        ["ToolDetail_SpeedOutput"] = new[] { "换算结果", "Result", "換算結果" },
        ["ToolDetail_SpeedCalc"] = new[] { "换算", "Convert", "換算" },

        ["ToolDetail_TimeValue"] = new[] { "数值", "Value", "數值" },
        ["ToolDetail_TimeUnit"] = new[] { "单位", "Unit", "單位" },
        ["ToolDetail_TimeOutput"] = new[] { "换算结果", "Result", "換算結果" },
        ["ToolDetail_TimeCalc"] = new[] { "换算", "Convert", "換算" },
        ["ToolDetail_UnitSecond"] = new[] { "秒", "Seconds", "秒" },
        ["ToolDetail_UnitMinute"] = new[] { "分", "Minutes", "分" },
        ["ToolDetail_UnitHour"] = new[] { "时", "Hours", "時" },
        ["ToolDetail_UnitDay"] = new[] { "天", "Days", "天" },
        ["ToolDetail_TimeFormat"] = new[] { "格式化", "Formatted", "格式化" },

        ["ToolDetail_BmiHeight"] = new[] { "身高（厘米）", "Height (cm)", "身高（公分）" },
        ["ToolDetail_BmiWeight"] = new[] { "体重（千克）", "Weight (kg)", "體重（公斤）" },
        ["ToolDetail_BmiOutput"] = new[] { "计算结果", "Result", "計算結果" },
        ["ToolDetail_BmiCalc"] = new[] { "计算", "Calculate", "計算" },
        ["ToolDetail_BmiInvalid"] = new[] { "请输入有效的身高和体重。", "Enter a valid height and weight.", "請輸入有效的身高和體重。" },
        ["ToolDetail_BmiVeryThin"] = new[] { "偏瘦", "Underweight", "偏瘦" },
        ["ToolDetail_BmiNormal"] = new[] { "正常", "Normal", "正常" },
        ["ToolDetail_BmiOver"] = new[] { "偏胖", "Overweight", "偏胖" },
        ["ToolDetail_BmiObese"] = new[] { "肥胖", "Obese", "肥胖" },
        ["ToolDetail_BmiValue"] = new[] { "BMI", "BMI", "BMI" },
        ["ToolDetail_BmiLevel"] = new[] { "等级", "Level", "等級" },
        ["ToolDetail_BmiIdeal"] = new[] { "理想体重", "Ideal weight", "理想體重" },

        ["ToolDetail_RomanInput"] = new[] { "输入", "Input", "輸入" },
        ["ToolDetail_RomanPlaceholder"] = new[] { "例如 2024 或 MMXXIV", "e.g. 2024 or MMXXIV", "例如 2024 或 MMXXIV" },
        ["ToolDetail_RomanOutput"] = new[] { "转换结果", "Result", "轉換結果" },
        ["ToolDetail_RomanToRoman"] = new[] { "数字转罗马", "Number to Roman", "數字轉羅馬" },
        ["ToolDetail_RomanToNumber"] = new[] { "罗马转数字", "Roman to number", "羅馬轉數字" },
        ["ToolDetail_RomanInvalid"] = new[] { "无法转换，请输入 1-3999 的数字或合法的罗马数字。", "Cannot convert. Enter 1-3999 or valid Roman numerals.", "無法轉換，請輸入 1-3999 的數字或合法的羅馬數字。" },

        ["ToolDetail_BaseValue"] = new[] { "数值", "Value", "數值" },
        ["ToolDetail_BaseFrom"] = new[] { "源进制", "Source base", "來源進制" },
        ["ToolDetail_BaseOutput"] = new[] { "转换结果", "Result", "轉換結果" },
        ["ToolDetail_BaseCalc"] = new[] { "转换", "Convert", "轉換" },
        ["ToolDetail_BaseInvalid"] = new[] { "数值无效。", "Invalid value.", "數值無效。" },

        ["ToolDetail_EnvOutput"] = new[] { "常用目录", "Common directories", "常用目錄" },
    };

    public static string Get(int language, string key)
    {
        if (string.IsNullOrEmpty(key) || !Table.TryGetValue(key, out var values))
        {
            return key;
        }

        return language switch
        {
            ChineseSimplified => values[0],
            English => values[1],
            _ => SystemResolved(values)
        };
    }

    private static string SystemResolved(string[] values)
    {
        var tag = SystemTag();
        if (tag.StartsWith("zh", System.StringComparison.OrdinalIgnoreCase))
        {
            return tag.Contains("TW", System.StringComparison.OrdinalIgnoreCase)
                ? values[2]
                : values[0];
        }

        return values[1];
    }

    public static string Get(string key) => Get(AppSettings.LanguageIndex, key);

    public static string Format(int language, string key, params object[] args) =>
        string.Format(Get(language, key), args);

    public static string TagFor(int language) => language switch
    {
        ChineseSimplified => "zh-CN",
        English => "en-US",
        _ => SystemTag()
    };

    private static string SystemTag()
    {
        if (RegistryUiLanguage() is { } registryTag)
        {
            return registryTag;
        }

        var uiTag = System.Globalization.CultureInfo.CurrentUICulture.Name;
        if (IsSupported(uiTag))
        {
            return uiTag;
        }

        return "en-US";
    }

    private static bool IsSupported(string tag) =>
        tag.StartsWith("zh", System.StringComparison.OrdinalIgnoreCase)
        || tag.StartsWith("en", System.StringComparison.OrdinalIgnoreCase);

    private static string? RegistryUiLanguage()
    {
        try
        {
            if (Microsoft.Win32.Registry.GetValue(
                    @"HKEY_LOCAL_MACHINE\SYSTEM\CurrentControlSet\Control\Nls\Language",
                    "Default",
                    null) is string lcidString)
            {
                var lcid = System.Convert.ToInt32(lcidString, 16);
                var primary = lcid & 0x3FF;

                return primary switch
                {
                    0x04 => ChineseVariant(lcid),
                    0x09 => "en-US",
                    _ => null
                };
            }
        }
        catch
        {
        }

        return null;
    }

    private static string ChineseVariant(int lcid) => lcid switch
    {
        0x0404 or 0x0C04 or 0x1404 => "zh-TW",
        _ => "zh-CN"
    };

    public static string Format(string format, params object[] args) => string.Format(format, args);

    public static string CategoryName(int language, string category) => category switch
    {
        "全部" => Get(language, "Home_Category_All"),
        "开发" => Get(language, "Home_Category_Dev"),
        "系统" => Get(language, "Home_Category_System"),
        "网络" => Get(language, "Home_Category_Network"),
        "办公" => Get(language, "Home_Category_Office"),
        "多媒体" => Get(language, "Home_Category_Media"),
        "安全" => Get(language, "Home_Category_Security"),
        _ => Get(language, "Home_Category_Other")
    };
}