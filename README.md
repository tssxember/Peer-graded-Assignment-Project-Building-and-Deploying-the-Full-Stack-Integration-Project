# InventoryHub

InventoryHub is a simple full-stack inventory management application built with ASP.NET Core (back-end) and Blazor (front-end). It demonstrates seamless integration between client and server, efficient data handling, and performance optimizations.

## Features

- View a list of products with categories
- Efficient API integration between front-end and back-end
- Error handling and user feedback
- Performance optimizations (caching, reduced redundant calls)

## Technologies Used

- ASP.NET Core Web API
- Blazor WebAssembly
- C#
- Visual Studio Code

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- Visual Studio Code (or Visual Studio)
- Node.js (optional, for front-end tooling)

### Running the Application

1. **Clone the repository:**
   ```sh
   git clone <your-repo-url>
   cd FullStackApp
   ```

2. **Start the back-end API:**
   ```sh
   cd ServerApp
   dotnet run
   ```
   The API will run at `http://localhost:5145`.

3. **Start the front-end app:**
   ```sh
   cd ../ClientApp
   dotnet run
   ```
   The front-end will run at `http://localhost:5260`.

4. **Open your browser and navigate to:**
   ```
   http://localhost:5260/fetchproducts
   ```

## Project Structure

```
FullStackApp/
│
├── ClientApp/      # Blazor front-end
│   └── Pages/
│       └── FetchProducts.razor
│
├── ServerApp/      # ASP.NET Core back-end
│   └── Program.cs
│
├── REFLECTION.md   # Reflective summary of Copilot's contributions
└── README.md       # Project documentation
```

## How Copilot Helped

See [REFLECTION.md](./REFLECTION.md) for a detailed summary of how GitHub Copilot assisted in building and optimizing this project.

## License

This project is