# 🎙️ SpeechToWordApp

**แอปพลิเคชัน Windows สำหรับแปลงเสียงพูดเป็นไฟล์ Word (.docx) แบบ Real-time**  
*A Windows WinForms application that transcribes speech to Microsoft Word documents in real-time using Azure Cognitive Services.*

[![.NET](https://img.shields.io/badge/.NET-8.0-purple?logo=dotnet)](https://dotnet.microsoft.com/)
[![Platform](https://img.shields.io/badge/Platform-Windows-blue?logo=windows)](https://www.microsoft.com/windows)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)
[![Azure Speech](https://img.shields.io/badge/Azure-Speech%20SDK%201.37-0078D4?logo=microsoftazure)](https://azure.microsoft.com/en-us/products/ai-services/speech-to-text)

---

## ✨ Features / ฟีเจอร์

- 🎤 **Real-time transcription** — แสดงข้อความขณะพูด (Partial results + Final recognition)
- 📄 **Export to Word** — บันทึกเป็นไฟล์ `.docx` ด้วย font TH Sarabun New พร้อม timestamp
- 🌍 **Multi-language support** — รองรับหลายภาษา: ไทย, อังกฤษ, จีน, ญี่ปุ่น, เกาหลี
- 🔒 **Secure settings** — API Key เก็บใน `%APPDATA%` ไม่ผูกกับ Source Code
- ✏️ **Editable output** — แก้ไขข้อความก่อนบันทึกได้
- 📋 **Copy to clipboard** — คัดลอกข้อความได้ในคลิกเดียว

---

## 📋 Requirements / ความต้องการของระบบ

| Requirement | Version |
|---|---|
| Windows OS | Windows 10 / 11 |
| .NET Runtime | .NET 8.0 (Windows) |
| Azure Subscription | [Free tier available](https://azure.microsoft.com/free/) |
| Microphone | Any input device |

---

## 🚀 Getting Started / เริ่มต้นใช้งาน

### 1. Clone the repository

```bash
git clone https://github.com/<your-username>/SpeechToWordApp.git
cd SpeechToWordApp
```

### 2. Restore & Build

```bash
dotnet restore
dotnet build -c Release
```

### 3. Get Azure Speech API Key

1. ไปที่ [Azure Portal](https://portal.azure.com)
2. สร้าง Resource: **Azure AI services → Speech service**
3. คัดลอก **Key 1** และ **Location/Region** (เช่น `eastasia`)

> 💡 **Free tier (F0):** 5 ชั่วโมง/เดือน ไม่มีค่าใช้จ่าย

### 4. Configure the app

เปิดแอป → **ไฟล์ → ตั้งค่า** → กรอก API Key และ Region → บันทึก

> ⚠️ **Security Note:** API Key ถูกเก็บเฉพาะที่เครื่องของคุณใน `%APPDATA%\SpeechToWordApp\settings.json`  
> **ห้าม** commit ไฟล์นี้หรือ hardcode key ลงใน source code เด็ดขาด

### 5. Run

```bash
dotnet run
```

หรือ Double-click `SpeechToWordApp.exe` ในโฟลเดอร์ `bin/Release/net8.0-windows/`

---

## 🗂️ Project Structure / โครงสร้างโปรเจกต์

```
SpeechToWordApp/
├── Program.cs              # Entry point
├── Form1.cs                # Main UI + State machine (Idle/Connecting/Recording/Stopping)
├── Form1.Designer.cs       # WinForms designer-generated layout
├── Form1.resx              # Form resources
├── SettingsForm.cs         # Settings dialog (API Key, Region, Language)
├── AppSettings.cs          # Settings model + Load/Save to %APPDATA%
├── WordFileService.cs      # Builds .docx using DocumentFormat.OpenXml
├── SpeechToWordApp.csproj  # Project configuration
└── SpeechToWordApp.sln     # Solution file
```

### Key Architecture Decisions

**AppState Machine** (`Form1.cs`)  
```
Idle → [Start] → Connecting → [SDK OK] → Recording
                     │                        │
              [SDK Fail]               [Stop click]
                     │                        ↓
                     └──────── [SessionStopped] → Stopping → Idle
```

**Settings Storage** (`AppSettings.cs`)  
Settings are persisted to `%APPDATA%\SpeechToWordApp\settings.json` — never to the project folder — keeping credentials off the filesystem path that git watches.

---

## 📦 NuGet Dependencies

| Package | Version | Purpose |
|---|---|---|
| `Microsoft.CognitiveServices.Speech` | 1.37.0 | Azure Speech SDK |
| `DocumentFormat.OpenXml` | 3.0.2 | Create/write `.docx` files |

---

## 🛠️ Development / การพัฒนาต่อ

### Suggested IDE

- **Visual Studio 2022** (Community/Professional/Enterprise)
- **JetBrains Rider**
- **VS Code** with C# Dev Kit extension

### Adding a new recognition language

เปิด `SettingsForm.cs` แล้วเพิ่ม locale ใน `cmbLanguage.Items.AddRange(...)`:

```csharp
cmbLanguage.Items.AddRange(new object[]
{
    "th-TH (ไทย)",
    "en-US (อังกฤษ-สหรัฐ)",
    // เพิ่มตรงนี้ เช่น:
    "fr-FR (ฝรั่งเศส)",
});
```

รายชื่อ locale ทั้งหมด: [Azure Speech language support](https://learn.microsoft.com/azure/ai-services/speech-service/language-support)

### Roadmap / แนวทางพัฒนาต่อ

- [ ] Auto-save ทุก N นาที
- [ ] Export เป็น `.txt` หรือ `.pdf`
- [ ] System tray + hotkey สำหรับ Start/Stop
- [ ] รองรับไฟล์เสียง (batch transcription)
- [ ] Unit tests สำหรับ `WordFileService`
- [ ] Dark mode UI

---

## 🤝 Contributing / การมีส่วนร่วม

1. Fork the repository
2. Create a feature branch: `git checkout -b feature/your-feature-name`
3. Commit with a clear message: `git commit -m "feat: add auto-save every N minutes"`
4. Push: `git push origin feature/your-feature-name`
5. Open a Pull Request

Please use the Issue templates for bug reports and feature requests.

---

## 📄 License

This project is licensed under the **MIT License** — see [LICENSE](LICENSE) for details.

---

## 🙏 Acknowledgements

- [Microsoft Azure Cognitive Services Speech SDK](https://github.com/Azure-Samples/cognitive-services-speech-sdk)
- [DocumentFormat.OpenXml SDK](https://github.com/dotnet/Open-XML-SDK)
