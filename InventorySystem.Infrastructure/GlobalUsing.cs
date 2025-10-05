global using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
global using Microsoft.EntityFrameworkCore;
global using Microsoft.AspNetCore.Identity;
global using Microsoft.Extensions.Configuration;
global using Microsoft.IdentityModel.Tokens;
global using System.IdentityModel.Tokens.Jwt;
global using System.Security.Claims;
global using System.Text;
global using Microsoft.AspNetCore.Authentication.JwtBearer;
global using Microsoft.Extensions.DependencyInjection;
global using Microsoft.Data.SqlClient;
global using System.Data;
global using Dapper;


global using InventorySystem.Application.Contracts.Infrastructure.Auth;
global using InventorySystem.Infrastructure.Infrastructure.Auth;
global using InventorySystem.Application.Contracts.Persistence.Products;
global using InventorySystem.Domain;
global using InventorySystem.Infrastructure.Persistence.Context;
global using InventorySystem.Application.Contracts.Persistence.Customers;
global using InventorySystem.Infrastructure.Persistence.Repository.Customers;
global using InventorySystem.Infrastructure.Persistence.Repository.Products;
global using InventorySystem.Domain.Sales;
global using InventorySystem.Domain.Products;
global using InventorySystem.Application.Contracts.Persistence.Sales;
global using InventorySystem.Infrastructure.Persistence.Repository.Sales;
