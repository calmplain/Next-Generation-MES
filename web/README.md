# MES Web 端（前端 + 后端 + 数据库）

与 APP、终端共用同一套接口与数据库。前后端分离，便于独立编译与部署。

## 目录结构

```
web/
├── frontend/     # Vue3 + Vite + Element Plus
├── backend/      # C# ASP.NET Core 8 Web API
│   └── Humes.WebApi/
└── database/     # MySQL 建库与初始数据
```

## 1. 数据库（MySQL）

1. 安装 MySQL 8.x，创建用户并授权。
2. 执行脚本（按顺序）：
   - `database/01_create_database.sql` — 建库与表
   - `database/02_seed_init.sql` — 可选初始数据（默认管理员）
3. 修改后端 `appsettings.json` 中 `ConnectionStrings:Default` 为实际连接串。

## 2. 后端（C#）

- 环境：.NET 8 SDK
- 运行：在 `backend/Humes.WebApi` 目录执行  
  `dotnet run`  
  默认地址：http://localhost:5000 ，Swagger：http://localhost:5000/swagger
- 接口约定：
  - 统一响应：`{ code: 0, message: "success", data: T, timestamp: number }`
  - 业务错误：`code !== 0`，前端用 `message` 提示

## 3. 前端（Vue3）

- 环境：Node 18+
- 安装并运行（在 `web/frontend` 下）：
  - `npm install`
  - `npm run dev`  
  默认：http://localhost:5173 ，通过 Vite 代理将 `/api` 转发到后端 5000 端口。
- 构建：`npm run build`，产物在 `dist/`，可部署到任意静态服务器；接口需配置 Nginx 等反向代理到后端。

## 4. 风格说明

- 主色：`#3B5BFC`，与 APP/终端一致。
- 圆角卡片 16px，轻阴影，浅灰背景 `#FAFAFA`，白色卡片。
- 状态标签：紧急红、警告橙、提示蓝（胶囊形）。
- 图标：手写 SVG path，Lucide 线条风格（见 `frontend/src/components/icons/LucideIcon.vue`）。

## 5. Git 与版本

- Web 仓库：https://github.com/knowledge754/humes.git
- 每次开发/修改完成后建议：
  - `git add .`
  - `git commit -m "描述本次修改"`
  - `git tag vx.y.z`（按版本打 tag，便于回滚）
  - `git push origin main --tags`

前端、后端、数据库脚本可放在同一仓库的不同目录（当前结构），或拆成多个仓库按需拉取。
