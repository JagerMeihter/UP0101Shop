CREATE DATABASE ShopDb;
GO
USE ShopDb;
GO
CREATE TABLE users(id BIGINT IDENTITY(1,1) PRIMARY KEY, fio NVARCHAR(200) NOT NULL, login NVARCHAR(50) NOT NULL UNIQUE, password NVARCHAR(100) NOT NULL, role NVARCHAR(20) NOT NULL CHECK(role IN (N'admin',N'manager',N'client')));
CREATE TABLE categories(id BIGINT IDENTITY(1,1) PRIMARY KEY, name NVARCHAR(200) NOT NULL UNIQUE);
CREATE TABLE manufacturers(id BIGINT IDENTITY(1,1) PRIMARY KEY, name NVARCHAR(200) NOT NULL UNIQUE);
CREATE TABLE suppliers(id BIGINT IDENTITY(1,1) PRIMARY KEY, name NVARCHAR(200) NOT NULL UNIQUE);
CREATE TABLE products(id BIGINT IDENTITY(1,1) PRIMARY KEY, name NVARCHAR(200) NOT NULL, category_id BIGINT NOT NULL REFERENCES categories(id), description NVARCHAR(1000), manufacturer_id BIGINT NOT NULL REFERENCES manufacturers(id), supplier_id BIGINT NOT NULL REFERENCES suppliers(id), price DECIMAL(10,2) NOT NULL CHECK(price>=0), unit NVARCHAR(20) NOT NULL, quantity BIGINT NOT NULL CHECK(quantity>=0), discount BIGINT NOT NULL CHECK(discount BETWEEN 0 AND 100), photo NVARCHAR(260));
CREATE TABLE statuses(id BIGINT IDENTITY(1,1) PRIMARY KEY, name NVARCHAR(200) NOT NULL UNIQUE);
CREATE TABLE orders(id BIGINT IDENTITY(1,1) PRIMARY KEY, article NVARCHAR(50) NOT NULL UNIQUE, status_id BIGINT NOT NULL REFERENCES statuses(id), address NVARCHAR(300) NOT NULL, order_date DATE NOT NULL, delivery_date DATE NOT NULL);
CREATE TABLE order_items(order_id BIGINT NOT NULL REFERENCES orders(id) ON DELETE CASCADE, product_id BIGINT NOT NULL REFERENCES products(id), quantity BIGINT NOT NULL CHECK(quantity>0), PRIMARY KEY(order_id, product_id));
INSERT INTO users(fio,login,password,role) VALUES (N'Иванов Иван Иванович',N'admin',N'admin',N'admin'),(N'Петрова Анна Сергеевна',N'manager',N'manager',N'manager'),(N'Сидоров Пётр Олегович',N'client',N'client',N'client');
INSERT INTO categories(name) VALUES (N'Женская обувь'),(N'Мужская обувь');
INSERT INTO manufacturers(name) VALUES (N'Kari'),(N'Rieker');
INSERT INTO suppliers(name) VALUES (N'Kari'),(N'Обувь для вас');
INSERT INTO products(name,category_id,description,manufacturer_id,supplier_id,price,unit,quantity,discount) VALUES (N'Ботинки',1,N'Демисезонные',1,1,4990,N'шт.',6,3),(N'Туфли',1,N'Кожаные',2,2,3200,N'шт.',0,10),(N'Кроссовки',2,N'Спортивные',2,1,5600.50,N'шт.',12,20);
INSERT INTO statuses(name) VALUES (N'Новый'),(N'Завершён');
INSERT INTO orders(article,status_id,address,order_date,delivery_date) VALUES (N'A100',1,N'г. Москва, ул. Мира, 1',N'2026-12-01',N'2026-12-08');
INSERT INTO order_items VALUES (1,1,1);
