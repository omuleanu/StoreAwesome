# Store Awesome

Store web app built using ASP.NET Core and [ASP.NET Core Awesome Components](https://www.aspnetawesome.com) [![NuGet](https://img.shields.io/nuget/v/Omu.AwesomeMvc.svg)](https://www.nuget.org/packages/Omu.AwesomeMvc) to demonstrate how the Awesome components can be used to build a store or similar web application.

* **Live Demo:** [store.aspnetawesome.com](https://store.aspnetawesome.com)
* **Video Demo:** [Watch on YouTube](https://www.youtube.com/watch?v=tKOw5FEJXg8)

---

## 🚀 Getting Started

### Prerequisites
* [.NET SDK](https://dotnet.microsoft.com/download)

### Database Setup
#### Option A: SQL Server (Default)
1. Create the database by executing `DB.sql`.
2. Update the connection string in `appsettings.json`.

#### Option B: MongoDB
1. Open `Program.cs` and set `useMongoDb` to `true`.
2. Set the `MONGODB_URI` environment variable to your MongoDB connection string.
3. Verify the database name in `appsettings.json`.

### reCAPTCHA Configuration
In `appsettings.json`, update your Google reCAPTCHA v2 keys:
```json
"CaptchaSiteKey": "your_site_key",
"CaptchaSecret": "your_secret"
```

(reCaptcha is used in the contact us form, for now)

> **Note on ImageSharp Licensing:** This project uses [SixLabors.ImageSharp](https://github.com/SixLabors/ImageSharp), which is licensed under the Six Labors Split License. Without a license (commercial or free/community), the latest version can only be built in **Debug** mode (`dotnet run --configuration Debug`). You can obtain a license on the [Six Labors website](https://sixlabors.com).

---

## 🛠️ Built With

* **[ASP.NET Core](https://microsoft.com)** – Web framework
* **[ASP.NET Core Awesome Components](https://www.aspnetawesome.com)** – Rich UI controls and grid/ajax components
* **SQL Server / MongoDB** – Data persistence
* **[ImageSharp](https://github.com/SixLabors/ImageSharp)** – Image processing
* **[Cropper.js](https://github.io)** – Client-side image cropping
* **[Summernote](https://summernote.org)** – WYSIWYG rich text editor

---

## 🔗 Other Demos

* **[AwesomeRazorPagesDemo](https://github.com)** – ASP.NET Core Awesome Razor Pages demo
* **[AwesomeMinSetupCore](https://github.com)** – ASP.NET Core Awesome minimal setup demo

---

## 📄 License

Distributed under the MIT License. See `LICENSE` for more information. *(Note: Third-party libraries such as ASP.NET Core Awesome and ImageSharp are subject to their own respective licenses.)*
