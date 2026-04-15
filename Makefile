# ========================================
# 變數定義
# ========================================
TOOL_NAME := MyKeyGenerator
COMMAND_NAME := keygen-tool
OUTPUT_DIR := ./nupkg

.PHONY: help install uninstall build clean

# 顏色輸出
ifneq (,$(findstring xterm,${TERM}))
    GREEN := \033[0;32m
    YELLOW := \033[1;33m
    BLUE := \033[0;34m
    RED := \033[0;31m
    NC := \033[0m
else
    GREEN := 
    YELLOW := 
    BLUE := 
    RED := 
    NC := 
endif

help:
	@echo "$(BLUE)========================================$(NC)"
	@echo "$(GREEN)金鑰生成工具 (Global Tool) 管理指令$(NC)"
	@echo "$(BLUE)========================================$(NC)"
	@echo "$(YELLOW)make install$(NC)   - 打包並全域安裝此工具 (可直接執行 $(COMMAND_NAME))"
	@echo "$(YELLOW)make uninstall$(NC) - 從全域系統中移除此工具"
	@echo "$(YELLOW)make build$(NC)     - 僅執行 dotnet pack 打包"
	@echo "$(YELLOW)make clean$(NC)     - 清除編譯與打包產出的檔案"
	@echo "$(YELLOW)make help$(NC)      - 顯示此說明"

build:
	@echo "$(GREEN)▶ 正在打包專案為 .nupkg...$(NC)"
	dotnet pack -c Release -o $(OUTPUT_DIR)

install: uninstall build
	@echo "$(GREEN)▶ 正在全域安裝工具...$(NC)"
	dotnet tool install --global --add-source $(OUTPUT_DIR) $(TOOL_NAME)
	@echo "$(GREEN)✓ 安裝完成！$(NC)"
	@echo "$(YELLOW)現在你可以在任何地方輸入: $(COMMAND_NAME) --rsa$(NC)"

uninstall:
	@echo "$(YELLOW)▶ 正在檢查並移除舊有工具...$(NC)"
	-dotnet tool uninstall --global $(TOOL_NAME) > /dev/null 2>&1
	@echo "$(GREEN)✓ 移除程序完成$(NC)"

clean:
	@echo "$(RED)▶ 清理編譯產物...$(NC)"
	rm -rf $(OUTPUT_DIR)
	rm -rf bin obj
	@echo "$(GREEN)✓ 清理完成$(NC)"

# 預設目標
.DEFAULT_GOAL := help