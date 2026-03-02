# Next-Generation-MES · 江川智联制造执行系统

> 工业级、微服务、开源 MES 系统 —— 由江川智联科技股份有限公司研发

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)
[![.NET](https://img.shields.io/badge/.NET-8.0-blue)](https://dotnet.microsoft.com)
[![Vue](https://img.shields.io/badge/Vue-3.x-brightgreen)](https://vuejs.org)
[![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16-blue)](https://www.postgresql.org)

---

## 目录

- [系统简介](#系统简介)
- [技术架构](#技术架构)
- [功能模块](#功能模块)
- [快速开始](#快速开始)
- [编译构建](#编译构建)
- [部署指南](#部署指南)
- [贡献指南](#贡献指南)
- [版权说明](#版权说明)

---

## 系统简介

Next-Generation-MES 是面向电子制造（SMT / DIP / 装配）行业的开源工业级制造执行系统，
采用**微服务 + 分库**架构，支持 Docker Compose 单机与 Kubernetes 集群双模式部署。

**核心特点：**
- 7大业务模块独立数据库，互不干扰，易于扩展
- API Gateway 统一认证，JWT 无状态鉴权
- ELK 全链路日志观测
- 积木报表在线可视化数据看板
- Linux 通用一键安装脚本（Ubuntu / Debian / CentOS）

---

## 技术架构

| 层次 | 技术 |
|------|------|
| 前端 | Vue 3 + Element Plus + Vite + Pinia |
| 网关 | ASP.NET Core 8 + YARP |
| 后端 | ASP.NET Core 8 Web API + EF Core 8 |
| 数据库 | PostgreSQL 16（7个独立库） |
| 缓存 | Redis 7 |
| 日志 | ELK（Elasticsearch + Logstash + Kibana）+ Serilog |
| 报表 | 积木报表（JimuReport） |
| 部署 | Docker / Docker Compose / Kubernetes |

---

## 功能模块

| 模块 | 状态 | 数据库 | 说明 |
|------|------|--------|------|
| 系统管理 | ✅ 完整 | mes_system | 用户/角色/权限/菜单/组织/字典/日志 |
| 工艺管理 | 🚧 骨架 | mes_process | 工艺路线/工序/BOM/参数 |
| 物料管理 | 🚧 骨架 | mes_material | 物料主数据/供应商/分类 |
| 生产管理 | 🚧 骨架 | mes_production | 工单/排产/记录/追溯 |
| 质量管理 | 🚧 骨架 | mes_quality | 检验/不良/SPC |
| 设备管理 | 🚧 骨架 | mes_equipment | 台账/点检/保养/故障 |
| 仓库管理 | 🚧 骨架 | mes_warehouse | 库存/入出库/盘点 |

---

## 快速开始

### 前置条件

- Docker >= 24.0
- Docker Compose >= 2.20

### 一键部署（Linux）

```bash
# 克隆仓库
git clone https://github.com/calmplain/Next-Generation-MES.git
cd Next-Generation-MES

# 复制环境变量配置
cp deploy/docker-compose/.env.example deploy/docker-compose/.env
# 编辑 .env 修改密码等配置
vi deploy/docker-compose/.env

# 一键安装（自动检测 OS 并安装 Docker）
chmod +x deploy/scripts/install.sh
bash deploy/scripts/install.sh
```

安装完成后访问：
- **前端界面**：`http://<服务器IP>`
- **API 文档**：`http://<服务器IP>:8080/swagger`
- **Kibana 日志**：`http://<服务器IP>:5601`
- **积木报表**：`http://<服务器IP>/report`

---

## 编译构建

详见 [docs/build-guide.md](docs/build-guide.md)

**前端：**
```bash
cd src/frontend
npm install
npm run dev      # 开发模式 http://localhost:5173
npm run build    # 生产构建，产物在 dist/
```

**后端（以系统管理服务为例）：**
```bash
dotnet restore src/backend/JC.MES.System.Api/
dotnet build   src/backend/JC.MES.System.Api/ -c Release
dotnet publish src/backend/JC.MES.System.Api/ -c Release -o publish/system-api
```

---

## 部署指南

- [Docker Compose 部署](docs/deployment/docker-compose-guide.md)
- [Kubernetes 部署](docs/deployment/k8s-guide.md)

---

## 贡献指南

欢迎 Issue 和 Pull Request。请阅读 [CONTRIBUTING.md](CONTRIBUTING.md) 了解贡献规范。

代码规范：
- C# 遵循 [Microsoft C# 编码约定](https://learn.microsoft.com/zh-cn/dotnet/csharp/fundamentals/coding-style/coding-conventions)
- Vue 遵循 [Vue 3 风格指南](https://cn.vuejs.org/style-guide/)
- 所有公共 API 必须附带 XML 文档注释

---

## 版权说明

版权所有 © 2026 江川智联科技股份有限公司。本项目采用 [MIT License](LICENSE) 开源协议。

> Next-Generation-MES 由江川智联科技股份有限公司制造执行系统团队研发，创建于 2026-03-02。
