# Product Management System API - Lab 10

**Student:** Zoha Irfan (25-ST-058)
**Class:** BS Software Engineering (3rd Semester, B), PTUT Lahore
**Course:** Software Modeling Technologies (LAB)
**Submitted to:** Sir Umar Hayat

## About this project
This is my Lab 10 project for the SMT course. It is a **REST API** for products,
built with **ASP.NET Core Web API**. There are no pages in this project; other
applications can call its endpoints to read and manage products. Data is stored
in SQL Server and accessed through **Entity Framework Core**. The same products
table of Lab 08 and Lab 09 is used.

## Endpoints (route: api/products)
- `GET    /api/products` - list all products (optional `?search=` filter)
- `GET    /api/products/{id}` - get one product
- `POST   /api/products` - create a product (form data, photo required)
- `PUT    /api/products/{id}` - update a product (form data, photo optional)
- `DELETE /api/products/{id}` - delete a product (photo file is also deleted)

The API does not bind the Product entity directly. Separate request classes
(`CreateProductRequest` and `UpdateProductRequest`) receive the data, so the
client can only send the fields it is allowed to send.

## How to run
1. Run `database.sql` in SQL Server / LocalDB to create the database and sample data.
2. Open the `ProductStoreAPI` project and run it with `dotnet run`.
3. Test the endpoints with the `ProductStoreAPI.http` file or any API tool.

## Database
- Database name: `ProductStoreDB`
- Table: `dbo.products`
- Connection string is saved in `appsettings.json` with the name `DefaultConnection`.
