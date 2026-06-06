# Folder Traverser and Visualizer

## Overview
Folder Traverser and Visualizer is a Windows Forms application developed using **VB.NET** and **Visual Studio 2022**.

The application allows the user to select a folder, recursively scan all files and subfolders, calculate folder sizes, and visualize the folder structure using two different visualization styles:

- Tree Visualization
- Bar Chart Visualization

## Features

- Browse and select any folder on the computer
- Recursively traverse files and subfolders
- Calculate folder sizes automatically
- Display file names, extensions, and sizes
- Display folder names and total sizes
- Switch between Tree and Bar Chart views
- Scrollable visualization panel for large folder structures
- Responsive interface that adapts to window resizing

## Design Patterns

### Composite Pattern

The file system structure is implemented using the Composite Design Pattern.

Components:

- `FileSystemComponent` → Abstract base component
- `File` → Leaf object
- `Folder` → Composite object containing files and folders

This allows files and folders to be treated uniformly while calculating sizes and traversing the hierarchy.

### Strategy Pattern

The visualization functionality is implemented using the Strategy Design Pattern.

Strategies:

- `TreeViz`
- `BarChartViz`

The application can switch between visualization methods at runtime without modifying the underlying folder structure.

## Main Classes

### Form1
Main application window that:
- Selects folders
- Builds the file system model
- Displays Tree and Bar Chart visualizations

### DiskFileSystemBuilder
Scans directories and builds the folder/file hierarchy.

### FileSystemComponent
Abstract parent class containing:
- Name
- Size
- CalculateSize()

### Folder
Composite node that:
- Stores child files and folders
- Calculates total folder size

### File
Leaf node that:
- Stores file size
- Stores file extension

### TreeViz
Displays the folder hierarchy as connected nodes.

### BarChartViz
Displays folder contents as size-based horizontal bars.

## Technologies

- VB.NET
- Windows Forms
- Visual Studio 2022
- Object-Oriented Programming (OOP)

## How the Program Works

1. Click **Browse**.
2. Select a folder.
3. The application scans all files and subfolders recursively.
4. Folder sizes are calculated using `CalculateSize()`.
5. The structure is displayed in the selected visualization mode.
6. Users can switch between Tree and Bar Chart views at any time.

## Screenshots

### Tree Visualization

![Tree visualization](Tree-visualization.png)

### Bar Chart Visualization

![Bar Chart visualization](Bar-Chart-visualization.png)

## Author

**Raneem Alshahrani**  
KFUPM – SWE 316  
Assignment 2
