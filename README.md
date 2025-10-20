# Umbraco Commerce Get Started

This project serves as the accompanying material for the [Umbraco Commerce tutorial found on Skrift.io](https://skrift.io/), providing a complete e-commerce solution built with Umbraco CMS and Umbraco Commerce.

## 🚀 Project Overview

**Ess Tech** is a demonstration e-commerce website that showcases the capabilities of Umbraco Commerce (13). The project includes a fully functional online store with product catalog, shopping cart, and checkout functionality.

## ✨ Features

- **Product Management**: Complete product catalog with images, descriptions, and pricing
- **Shopping Cart**: Add/remove products with quantity management  
- **Checkout Process**: Integrated Umbraco Commerce checkout flow
- **Responsive Design**: Bootstrap 5-powered responsive layout
- **Stock Management**: Real-time stock level tracking
- **Store Configuration**: Complete commerce store setup with SQLite persistence

## 🛠️ Technology Stack

- **.NET 8.0**: Latest .NET framework
- **Umbraco CMS 13.11.0**: Content management system
- **Umbraco Commerce 13.2.4**: E-commerce functionality
- **Bootstrap 5.3.2**: Responsive UI framework
- **SQLite**: Lightweight database for commerce data
- **Razor Views**: Server-side rendering

## 📋 Prerequisites

Before running this project, ensure you have:

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) installed
- A code editor (Visual Studio 2022 recommended)
- Basic understanding of Umbraco CMS


## 🔧 Key Components

### Store Services
The `StoreServices` class handles all commerce operations:
- Adding products to basket
- Removing items from basket  
- Updating basket quantities
- Store management

### Content Types
- **Home**: Main landing page
- **Products**: Product listing page
- **Product**: Individual product pages
- **Basket**: Shopping cart functionality

### Commerce Integration
- **SQLite Persistence**: Lightweight database setup
- **Umbraco Commerce Checkout**: Integrated checkout process
- **Price Calculation**: Automatic tax and pricing calculations

## 🎨 Styling

The project uses:
- **Bootstrap 5.3.2** for responsive layout
- **Google Fonts (Exo 2)** for typography
- Custom CSS for branding and theme colors

## 📦 Dependencies

### Core Packages
- `Umbraco.Cms` (13.11.0)
- `Umbraco.Commerce` (13.2.4)
- `Umbraco.Commerce.Checkout` (13.1.2)
- `Umbraco.Commerce.Persistence.Sqlite` (13.2.4)
- `Microsoft.ICU.ICU4C.Runtime` (72.1.0.3)

## 🤝 Contributing

This project is primarily for educational purposes. If you find issues or have suggestions:

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Submit a pull request

## 📚 Learning Resources

- [Umbraco Documentation](https://docs.umbraco.com/)
- [Umbraco Commerce Documentation](https://docs.umbraco.com/umbraco-commerce/)
- [Original Skrift.io Tutorial](https://skrift.io/)

## 📄 License

This project is provided as educational material. Please refer to the individual package licenses for commercial use.

## 🐛 Troubleshooting

### Common Issues

**Application won't start**:
- Ensure .NET 8.0 SDK is installed
- Run `dotnet restore` to restore packages

**Database errors**:
- The SQLite database is created automatically on first run
- Check file permissions in the project directory

**Umbraco installation**:
- If prompted for installation, use the provided credentials above
- The application should be pre-configured

## 📞 Support

For questions about this tutorial project:
- Check the [Umbraco Community](https://community.umbraco.com/)
- Review the [Umbraco Commerce documentation](https://docs.umbraco.com/umbraco-commerce/)
- Visit the original [Skrift.io tutorial](https://skrift.io/)

---

**Happy coding! 🚀**