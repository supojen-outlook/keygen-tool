using System.CommandLine;
using System.Security.Cryptography;

#region 1. 定義命令列選項 (Options)

// --rsa 選項：布林值，如果使用者輸入了這個參數，則為 true
var rsaOption = new Option<bool>(
    name: "--rsa",
    description: "生成 RSA 金鑰對 (非對稱加密)");

// --aes 選項：布林值
var aesOption = new Option<bool>(
    name: "--aes",
    description: "生成 AES 金鑰 (對稱加密)");

// --output 選項：字串，允許為 null
// 這裡故意不給 getDefaultValue，是為了在程式執行時根據 rsa/aes 狀態動態決定預設檔名
var outputOption = new Option<string?>(
    name: "--output",
    description: "輸出文件名稱 (預設: AES 為 id_aes, RSA 為 id_rsa.v1)");

#endregion

#region 2. 初始化根命令 (Root Command)

// RootCommand 代表程式本身，括號內是工具的說明文字
var rootCommand = new RootCommand("金鑰生成工具 - 快速生成加密用的金鑰檔案")
{
    rsaOption,
    aesOption,
    outputOption,
};

#endregion

#region 3. 設定執行邏輯 (Command Handler)

// 當使用者執行程式時，SetHandler 會負責接收解析後的參數
rootCommand.SetHandler((rsa, aes, output) =>
{
    try
    {
        // 參數互斥邏輯判斷
        if (rsa && aes)
        {
            Console.WriteLine("錯誤: 不能同時指定 --rsa 和 --aes。請選擇一種加密演算法。");
            return;
        }
        
        if (!rsa && !aes)
        {
            Console.WriteLine("錯誤: 必須指定 --rsa 或 --aes。");
            return;
        }

        // 決定最終輸出的檔名
        // finalOutput 初始值為使用者輸入的 output (可能為 null)
        string? finalOutput = output;

        if (rsa)
        {
            // 如果使用者沒提供 --output (即 null)，則賦值為 "id_rsa.v1"
            finalOutput ??= "id_rsa.v1"; 
            GenerateRsaKeys(finalOutput);
            Console.WriteLine($"[RSA] 成功：已生成非對稱金鑰於檔案「{finalOutput}」。");
        }
        else if (aes)
        {
            // 如果使用者沒提供 --output (即 null)，則賦值為 "id_aes"
            finalOutput ??= "id_aes"; 
            GenerateAesKey(finalOutput);
            Console.WriteLine($"[AES] 成功：已生成對稱金鑰於檔案「{finalOutput}」。");
        }
    }
    catch (Exception ex)
    {
        // 捕捉可能的檔案寫入權限問題或加密硬體異常
        Console.WriteLine($"[執行失敗]: {ex.Message}");
    }
    
}, rsaOption, aesOption, outputOption);

#endregion

#region 4. 啟動程式

// 將作業系統傳入的 args 轉交給 System.CommandLine 進行解析並執行 Handler
return rootCommand.Invoke(args);

#endregion

#region 5. 核心加密邏輯方法 (Methods)

/// <summary>
/// 生成 RSA 2048 位元私鑰檔案
/// </summary>
/// <param name="fileName">輸出的檔案路徑</param>
static void GenerateRsaKeys(string fileName)
{
    // 使用 RSA.Create 建立加密演算法實例，2048 是目前建議的最小安全長度
    using var rsaKey = RSA.Create(2048);
    
    // 匯出 PKCS#8 格式的私鑰（通用格式）
    // 如果需要匯出公鑰，可以使用 ExportSubjectPublicKeyInfo()
    byte[] privateKey = rsaKey.ExportPkcs8PrivateKey();
    
    // 將位元組陣列寫入二進位檔案
    File.WriteAllBytes(fileName, privateKey);
}

/// <summary>
/// 生成 AES 256 位元對稱金鑰
/// </summary>
/// <param name="fileName">輸出的檔案路徑</param>
static void GenerateAesKey(string fileName)
{
    // 準備 32 bytes (256 bits) 的緩衝區
    byte[] key = new byte[32];
    
    // 使用密碼學等級的亂數產生器填充緩衝區，確保金鑰無法被預測
    RandomNumberGenerator.Fill(key);
    
    // 將隨機生成的金鑰寫入檔案
    File.WriteAllBytes(fileName, key);
}

#endregion