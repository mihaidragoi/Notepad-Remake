# Advanced Notepad Remake 📝

## 📖 Overview
This repository contains a modern desktop text editor application built with C# and **Windows Presentation Foundation (WPF)**. It serves as an enhanced remake of the classic Notepad, introducing advanced features such as multi-tab support and file directory browsing, all structured around a clean architectural pattern.

## 🧩 Architecture & Project Structure
A key focus of this project was applying the **MVVM (Model-View-ViewModel)** design pattern to ensure a clean separation of concerns between the user interface and the business logic:

*   **UI Layer (`MainWindow.xaml`, `App.xaml`)**: Defines the visual layout and user interface elements using XAML.
*   **ViewModel Layer (`MainViewModel.cs`)**: Contains the presentation logic, acting as the intermediary between the View and the underlying data.
*   **Commands (`RelayCommand.cs`)**: Implements the `ICommand` interface to handle user interactions (like button clicks) cleanly within the MVVM paradigm, avoiding tightly coupled code-behind.
*   **Core Features**:
    *   `FileTab.cs`: Manages the state and logic for handling multiple open documents simultaneously in tabs.
    *   `DirectoryItem.cs`: Handles file system interaction, allowing users to browse and open files directly from a directory tree within the application.

## 🛠️ Technologies & Concepts
*   **Language:** C#
*   **Framework:** .NET / WPF (Windows Presentation Foundation)
*   **UI Markup:** XAML
*   **Design Pattern:** MVVM (Model-View-ViewModel)
