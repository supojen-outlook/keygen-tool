# MyKeyGenerator (keygen-tool) 🔐

一個基於 **.NET 8** 撰寫的輕量化命令列工具（CLI），專門用於快速生成開發所需的加密金鑰（RSA 與 AES）。

[](https://dotnet.microsoft.com/)
[](https://www.gnu.org/licenses/gpl-3.0)

## 📖 簡介

本工具旨在簡化開發過程中生成金鑰的繁瑣步驟。透過簡單的指令，即可產出符合密碼學安全標準的金鑰檔案，特別適合用於 JWT 簽名、資料加密或測試環境設定。

-----

## ⚡ 快速上手 (Quick Start)

只需簡單兩步，即可在您的系統中啟用並使用此工具：

1.  **安裝工具**：
    在專案根目錄執行：

    ```bash
    make install
    ```

    *(此指令會自動打包並將工具全域安裝至您的系統路徑中)*

2.  **立即使用**：
    安裝完成後，您可以在**任何路徑**下的終端機直接輸入：

    ```bash
    keygen-tool --rsa
    ```

-----

## 🚀 使用指南 (Usage)

安裝完成後，可直接在終端機使用 `keygen-tool` 指令。

### 1\. 生成 RSA 金鑰對

預設生成 2048-bit PKCS\#8 格式金鑰。

  - **預設名稱**：產出 `id_rsa.v1`
  - **範例指令**：
    ```bash
    keygen-tool --rsa
    ```
  - **自定義名稱**：
    ```bash
    keygen-tool --rsa --output my_private_key
    ```

### 2\. 生成 AES 金鑰

預設生成 256-bit (32 bytes) 強度金鑰。

  - **預設名稱**：產出 `id_aes`
  - **範例指令**：
    ```bash
    keygen-tool --aes
    ```
  - **自定義名稱**：
    ```bash
    keygen-tool --aes --output session.key
    ```

### 3\. 查看說明

```bash
keygen-tool --help
```

-----

## 🛠️ 開發與維護

### 必要條件

  - 已安裝 [.NET 8.0 SDK](https://dotnet.microsoft.com/download)
  - 已安裝 `make` 工具

### Makefile 指令說明

  * **`make install`**：自動打包並全域安裝工具至系統。
  * **`make uninstall`**：從系統中移除 `keygen-tool`。
  * **`make build`**：僅執行 `dotnet pack` 產出封裝檔。
  * **`make clean`**：清理所有編譯產物（bin, obj, nupkg）。

-----

## 📦 獨立執行檔發佈 (Linux Deployment)

如果您需要將此工具部署到**未安裝 .NET Runtime** 的 Linux 伺服器，可以使用專案內附的 `publish.sh`。

### 發佈腳本說明：

該腳本使用了 .NET 的單一檔案發佈與修剪技術，指令解析如下：

  * **Self-Contained**: 包含完整的執行環境，目標機器無需安裝 .NET。
  * **Single File**: 將所有程式庫打包成單一二進位執行檔。
  * **Trimmed**: 自動剔除未使用的代碼，極大化壓縮檔案體積。

### 執行發佈：

```bash
# 給予執行權限並執行
chmod +x publish.sh
./publish.sh
```

### 部署方式：

執行後，前往 `bin/Release/net9.0/linux-x64/publish/` 目錄，找到名為 `key_generator` 的檔案。您只需將這**單一個檔案**上傳到 Linux 伺服器即可直接執行：

```bash
./key_generator --aes
```

-----

## 📂 技術細節

  - **開發者**: Su Po Jen (蘇柏仁)
  - **實作技術**:
      - 使用 `System.CommandLine` 處理參數解析。
      - 使用 `System.Security.Cryptography` 提供密碼學等級的隨機數與金鑰生成。

-----

## ⚖️ 授權條款 (License)

本專案採用 **GNU General Public License v3.0 (GPL-3.0)** 授權。

這意味著：

  - **您可以**：自由地運行、複製、散佈及修改此程式碼。
  - **限制條件**：如果您基於此專案開發了衍生作品並進行發佈，您**必須**同樣以 GPL v3 協議公開您的原始碼。

詳情請參閱 [LICENSE](https://www.google.com/search?q=LICENSE) 檔案。

-----

**Su Po Jen (蘇柏仁)** - 致力於簡化開發流程。