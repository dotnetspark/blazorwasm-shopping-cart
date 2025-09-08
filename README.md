# Blazor WebAssembly Shopping Cart

A modern e-commerce shopping cart application built with Blazor WebAssembly, featuring a responsive design and Stripe payment integration.

## 🚀 Features

- **Product Catalog**: Browse products with images, pricing, and ratings
- **Shopping Cart**: Add, update, and remove items with real-time updates
- **Responsive Design**: Mobile-first design with desktop optimizations
- **Payment Integration**: Secure checkout with Stripe via Azure Functions
- **Modern UI**: Clean, professional design using Tailwind CSS
- **Real-time Updates**: Cart notifications and state management

## 🛠️ Tech Stack

- **Frontend**: Blazor WebAssembly (.NET 8)
- **Styling**: Tailwind CSS
- **Payment**: Stripe Checkout Sessions
- **Backend**: Azure Functions (for payment processing)
- **Deployment**: GitHub Pages

## 🏃‍♂️ Quick Start

### Prerequisites

- .NET 8 SDK
- Visual Studio 2022 or VS Code with C# extension

### Installation

1. Clone the repository:
   ```bash
   git clone https://github.com/your-username/blazorwasm-shopping-cart.git
   cd blazorwasm-shopping-cart
   ```

2. Restore dependencies:
   ```bash
   dotnet restore
   ```

3. Run the application:
   ```bash
   dotnet run
   ```

4. Open your browser to `https://localhost:5001`

## 🔧 Configuration

### Payment Setup (Optional)

To enable Stripe payments, you'll need to:

1. Create an Azure Function for payment processing
2. Update the Azure Function URL in `Pages/Checkout.razor`
3. Configure your Stripe keys in the Azure Function

### Deployment

The project includes GitHub Actions for automatic deployment to GitHub Pages:

1. Enable GitHub Pages in your repository settings
2. Update the repository name in `blazorwasm-shopping-cart.csproj`
3. Push to the main branch to trigger deployment

## 📱 Mobile Features

- **Mobile Footer**: Compact action bar with slide-up navigation
- **Touch-friendly**: Optimized button sizes and spacing
- **Responsive Grid**: Adaptive product layouts

## 🏗️ Project Structure

```
├── Components/           # Reusable UI components
├── Layout/              # Application layout components
├── Models/              # Data models (Product, CartItem)
├── Pages/               # Blazor pages (Products, Cart, Checkout)
├── Services/            # Business logic services
├── Shared/              # Shared components and utilities
└── wwwroot/             # Static assets
```

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🙏 Acknowledgments

- Product images from Unsplash
- Icons from Heroicons
- UI inspiration from modern e-commerce sites

## 🔗 Live Demo

[View Live Demo](https://your-username.github.io/blazorwasm-shopping-cart)
