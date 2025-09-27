# 🆔 Request ID Middleware in ASP.NET Core

This project demonstrates how to generate and attach a unique **Request ID** to each incoming HTTP request in an ASP.NET Core WebApp.  
The Request ID is provided via a middleware and added to the **response headers**.

---

## 🚀 Features
- ✅ Custom middleware in ASP.NET Core  
- ✅ Scoped service for generating unique Request IDs  
- ✅ Attaches `X-Request-Id` to every HTTP response  
- ✅ Minimal and easy-to-understand code  

---

## 📂 Project Structure
```
Test (rename to your preferred name)
 ┣ Service
 ┃ ┣ IRequestIdService.cs
 ┃ ┣ RequestIdService.cs
 ┃ ┗ MyMiddleware.cs
 ┣ Pages
 ┃ ┗ Index.cshtml   <-- simple home page
 ┣ Program.cs
 ┗ README.md
```

---

## 🛠 How It Works
1. A **Scoped service** (`RequestIdService`) generates a unique `Guid` for each request.  
2. The **middleware** (`MyMiddleware`) retrieves this ID and attaches it to the response headers.  
3. Clients receive the `X-Request-Id` header with each response.

Example response header:
```
X-Request-Id: 3a4b2e10-8c6b-4b6a-9f2a-12ac2b8e5c9f
```

---

## ▶️ Running the Project
```bash
# Restore dependencies
dotnet restore

# Build the project
dotnet build

# Run the project
dotnet run
```

Then navigate to:  
👉 `https://localhost:5001/`

---

## 🧪 Testing with cURL
You can use curl to verify that the X-Request-Id header is correctly attached and changes with every new request.

Use the -i flag to show the response headers and pipe the output to grep (or findstr on Windows) to filter the Request ID:

```bash
# Replace 5001 with your application's port if different
curl -i https://localhost:5001/ | grep X-Request-Id
```

---

## ✨ Demo
You can open the browser DevTools → Network tab, and you will see the `X-Request-Id` header in every response.  

---

## 📞 Contact Me
✨ I'd love to hear your feedback, suggestions, or potential contributions! ✨

📧 Email: kaamranifard@gmail.com

🐙 GitHub: https://github.com/Motahare-KamraniFard

---

## 📖 License
This project is lovingly crafted ❤️ and released under the permissive MIT License.
