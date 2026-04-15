#!/bin/bash

# 執行 .NET 發佈指令
dotnet publish \
  # [-c Release]
  # 設定編譯模式為「Release」(發佈模式)。
  # 這會啟用編譯器優化，移除除錯資訊，讓程式執行速度更快、檔案更小。
  -c Release \
  \
  # [-r linux-x64]
  # 指定「執行環境識別碼 (RID)」。
  # 這裡指定目標為 64 位元的 Linux 系統。這會讓編譯器針對該平台產出特定的機器碼。
  -r linux-x64 \
  \
  # [--self-contained true]
  # 啟用「自帶執行環境」。
  # 這會將整個 .NET Runtime (執行時環境) 直接打包進輸出資料夾中。
  # 優點：目標機器不需要安裝任何 .NET SDK 或 Runtime 即可直接執行程式。
  --self-contained true \
  \
  # [-p:PublishSingleFile=true]
  # 啟用「單一檔案發佈」。
  # 將所有的應用程式代碼、相依的 DLL 庫以及 .NET Runtime 全部壓縮包裝成「一個」執行檔。
  # 這樣你最後只需要複製這一個檔案到伺服器就能跑，非常方便管理。
  -p:PublishSingleFile=true \
  \
  # [-p:PublishTrimmed=true]
  # 啟用「程式碼修剪 (Trimming)」。
  # 這是一個強大的優化功能！編譯器會掃描你的程式碼，找出「完全沒用到」的程式庫片段並將其剔除。
  # 由於我們使用了 --self-contained，如果不開這項，檔案可能會高達 60MB+。
  # 開啟修剪後，檔案通常可以縮減至 10MB ~ 20MB 左右。
  -p:PublishTrimmed=true