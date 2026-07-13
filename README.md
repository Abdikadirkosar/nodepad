# Nodepad

A lightweight, feature-rich C# Windows Forms text editor (Notepad clone) that supports both Plain Text (.txt) and Rich Text (.rtf) formats.

## 🚀 Features

### 1. File Management
*   **New File**: Create a new document. Includes auto-detection of unsaved changes and prompts you to save.
*   **Open File**: Load existing files in `.txt` (plaintext) or `.rtf` (rich text) formats.
*   **Save & Save As**: Save your edits to the current file or write to a new file location with format filters.

### 2. Rich Editing Support
*   **Undo & Redo**: Full action history tracking to revert or reapply changes.
*   **Standard Actions**: Cut, Copy, Paste, Delete, and Select All.

### 3. View Controls
*   **Zoom In & Zoom Out**: Easily scale the text size up or down for better readability.

---

## 🛠️ Tech Stack & Requirements

*   **Language**: C#
*   **Framework**: .NET (Windows Forms)
*   **IDE**: Visual Studio 2022 / JetBrains Rider

---

## 📂 Project Structure

```text
nodepad/
├── Nodepadc$$/
│   ├── Nodepadc$$.slnx      # Solution file
│   └── Nodepadc$$/
│       ├── MainForm.cs      # Core application logic
│       ├── Program.cs       # Application entry point
│       ├── App.config       # App configuration
│       └── Nodepadc$$.csproj # C# project file
└── .gitignore               # Ignored build & VS user files
```

---

## 🚀 How to Run the Project

1.  **Clone the repository**:
    ```bash
    git clone https://github.com/Abdikadirkosar/nodepad.git
    cd nodepad
    ```
2.  **Open in Visual Studio**:
    *   Open `Nodepadc$$.slnx` or the `Nodepadc$$.csproj` file in **Visual Studio**.
3.  **Build and Run**:
    *   Press `F5` or click **Start** in Visual Studio to build and run the application.
