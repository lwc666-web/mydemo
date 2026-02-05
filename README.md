# Dapper CRUD + 登录示例（C#）

这是一个基于 **ASP.NET Core MVC + Dapper + SQLite** 的入门 Demo，包含：

- 登录界面（Cookie 鉴权）
- 商品增删改查（CRUD）
- 使用 Dapper 访问数据库

## 运行步骤

1. 安装 .NET 8 SDK
2. 还原并运行：

```bash
dotnet restore
dotnet run
```

3. 打开浏览器访问输出地址（通常是 `http://localhost:5000` 或 `https://localhost:5001`）

## 默认账号

- 用户名：`admin`
- 密码：`123456`

首次启动会自动创建 SQLite 数据库和表，并插入默认管理员。

## 目录说明

- `Controllers/AccountController.cs`：登录/登出
- `Controllers/ProductsController.cs`：商品 CRUD
- `Data/*`：数据库连接、初始化、仓储
- `Views/*`：Razor 页面
- `wwwroot/css/site.css`：简单样式
