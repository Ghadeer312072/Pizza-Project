# 🍕 Pizza Ordering System (Windows Forms)

A simple Windows Forms application for customizing and ordering pizzas. Users can choose pizza size, crust type, toppings, eating method, and quantity. The interface dynamically updates the total price and displays the selected options in a summary area.

## 📸 Screenshot Preview

*![alt text](image.png)*

## ✨ Features

- **Pizza Size** – Small, Medium, Large (prices loaded from `Tag` properties)
- **Crust Type** – Thin Crust or Thick Crust
- **Toppings** – Extra Cheese, Mushrooms, Tomatoes, Olives, Onion, Green Peppers (each with an individual price)
- **Where to Eat** – Eat In or Take Out
- **Quantity Selector** – Numeric up-down control to order multiple pizzas
- **Real-time Summary** – Displays:
  - Selected size, crust, toppings, and eating method
  - Total price (including all options × quantity)
- **Order Confirmation** – Modal dialogs confirm the order; upon confirmation all input groups are disabled.
- **Reset Form** – Resets all selections to default values and re-enables controls.

## 🛠️ Technical Overview

- **Language**: C#
- **Framework**: .NET Windows Forms (.NET Framework or .NET Core/5+ depending on your project)
- **UI Controls**: Radio buttons, Checkboxes, NumericUpDown, Labels, Buttons, GroupBoxes
- **Event Handling**: All interactive controls trigger price recalc and summary updates.
- **Helper Methods**:
  - `getSizePrice()`, `getCrustTypePrice()`, `getToppingsPrins()` – extract prices stored in control `Tag` properties.
  - `getTotalPrice()` – calculates total (base price + crust + toppings) × quantity.
  - `TotalPrice()` – updates the price label.
  - `UpdateSize()`, `UpdateCrust()`, `UpdateWhereToEat()`, `UpdateToppings()` – refresh summary labels and recalc price.
- **Order Placement**: Disables all selection groups and the order button after successful confirmation.

## 🚀 Getting Started

### Prerequisites
- Windows OS (or any platform that supports .NET WinForms via Mono or .NET Core with Windows Compatibility Pack)
- [.NET Framework 4.6.1+](https://dotnet.microsoft.com/en-us/download/dotnet-framework) or [.NET 6.0+ (Windows)](https://dotnet.microsoft.com/en-us/download/dotnet)

### Running the Project

1. Clone or download the repository.
2. Open the solution file (`.sln`) in **Visual Studio** (2022 or later recommended).
3. Build the solution (`Ctrl+Shift+B`).
4. Run the application (`F5`).

### File Structure
```
Pizza_Project/
├── PizzaOrder.cs // Main form code-behind (provided)
├── PizzaOrder.Designer.cs // Auto-generated designer code (not shown)
├── Program.cs // Application entry point
└── README.md // This file
```
Enjoy your virtual pizza! 🍕
