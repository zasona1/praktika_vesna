\c postgres

DROP DATABASE IF EXISTS novitskiy_partners;
DROP USER IF EXISTS app;

CREATE USER app WITH
    PASSWORD '123456789'
    LOGIN
    NOSUPERUSER
    NOCREATEDB
    NOCREATEROLE;

CREATE DATABASE novitskiy_partners
    WITH OWNER = app
    ENCODING = 'UTF8'
    CONNECTION LIMIT = -1;

\c novitskiy_partners

CREATE SCHEMA app AUTHORIZATION app;
ALTER ROLE app SET search_path TO app, public;
SET search_path TO app;

CREATE TABLE partner_types (
    id SERIAL PRIMARY KEY,
    name VARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE product_types (
    id SERIAL PRIMARY KEY,
    name VARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE products (
    id SERIAL PRIMARY KEY,
    product_type_id INT NOT NULL REFERENCES product_types(id),
    name VARCHAR(200) NOT NULL,
    article VARCHAR(50) NOT NULL UNIQUE,
    description TEXT,
    price DECIMAL(10,2) NOT NULL CHECK (price > 0)
);

CREATE TABLE partners (
    id SERIAL PRIMARY KEY,
    partner_type_id INT NOT NULL REFERENCES partner_types(id),
    name VARCHAR(200) NOT NULL,
    director_name VARCHAR(200) NOT NULL,
    email VARCHAR(100) NOT NULL,
    phone VARCHAR(20) NOT NULL,
    address TEXT NOT NULL,
    rating INT NOT NULL CHECK (rating >= 0 AND rating <= 10),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE sales (
    id SERIAL PRIMARY KEY,
    partner_id INT NOT NULL REFERENCES partners(id) ON DELETE CASCADE,
    product_id INT NOT NULL REFERENCES products(id),
    quantity INT NOT NULL CHECK (quantity > 0),
    sale_date DATE NOT NULL DEFAULT CURRENT_DATE,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE VIEW partner_discounts AS
SELECT 
    p.id AS partner_id,
    p.name AS partner_name,
    COALESCE(SUM(s.quantity * pr.price), 0) AS total_sales,
    CASE 
        WHEN COALESCE(SUM(s.quantity * pr.price), 0) < 10000 THEN 0
        WHEN COALESCE(SUM(s.quantity * pr.price), 0) < 50000 THEN 5
        WHEN COALESCE(SUM(s.quantity * pr.price), 0) < 300000 THEN 10
        ELSE 15
    END AS discount_percent
FROM partners p
LEFT JOIN sales s ON p.id = s.partner_id
LEFT JOIN products pr ON s.product_id = pr.id
GROUP BY p.id, p.name;

INSERT INTO partner_types (name) VALUES 
    ('ООО'),
    ('ИП'),
    ('ЗАО'),
    ('ОАО');

INSERT INTO product_types (name) VALUES 
    ('Молочная продукция'),
    ('Мясная продукция'),
    ('Бакалея'),
    ('Напитки'),
    ('Кондитерские изделия');

INSERT INTO products (product_type_id, name, article, description, price) VALUES
    (1, 'Молоко 3.2% 1л', 'MLK001', 'Молоко пастеризованное', 75.00),
    (1, 'Сметана 20% 300г', 'MLK002', 'Сметана классическая', 120.00),
    (1, 'Творог 9% 250г', 'MLK003', 'Творог рассыпчатый', 95.00),
    (2, 'Колбаса Докторская 500г', 'MST001', 'Вареная колбаса', 350.00),
    (2, 'Сосиски Молочные 400г', 'MST002', 'Сосиски высший сорт', 280.00),
    (3, 'Рис круглозерный 900г', 'GR001', 'Рис Краснодарский', 85.00),
    (3, 'Гречка 800г', 'GR002', 'Гречка ядрица', 95.00),
    (4, 'Сок апельсиновый 1л', 'DR001', 'Сок прямого отжима', 150.00),
    (4, 'Вода минеральная 1.5л', 'DR002', 'Газированная', 45.00),
    (5, 'Печенье Овсяное 300г', 'CNF001', 'С изюмом', 120.00),
    (5, 'Шоколад молочный 100г', 'CNF002', 'С орехами', 180.00);

INSERT INTO partners (partner_type_id, name, director_name, email, phone, address, rating) VALUES
    (1, 'ООО "Продукт-Сервис"', 'Иванов Иван Иванович', 'info@produkt-service.ru', '+7(495)111-11-11', 'г. Москва, ул. Ленина, д. 1', 8),
    (2, 'ИП Петров А.А.', 'Петров Алексей Александрович', 'petrov@mail.ru', '+7(495)222-22-22', 'г. Москва, ул. Мира, д. 15', 7),
    (1, 'ООО "Ритейл-Групп"', 'Сидорова Елена Владимировна', 'info@retail-group.ru', '+7(495)333-33-33', 'г. Москва, ул. Тверская, д. 5', 9),
    (3, 'ЗАО "Торговый Дом"', 'Козлов Петр Сергеевич', 'info@tdom.ru', '+7(495)444-44-44', 'г. Москва, ул. Арбат, д. 10', 6),
    (4, 'ОАО "Продукты Питания"', 'Николаев Андрей Викторович', 'info@foodprod.ru', '+7(495)555-55-55', 'г. Москва, ул. Новый Арбат, д. 20', 8),
    (1, 'ООО "Вкусный Мир"', 'Смирнова Ольга Павловна', 'info@tastyworld.ru', '+7(495)666-66-66', 'г. Москва, ул. Пушкина, д. 3', 9),
    (2, 'ИП Сидоров И.М.', 'Сидоров Игорь Михайлович', 'sidorov@yandex.ru', '+7(495)777-77-77', 'г. Москва, ул. Лермонтова, д. 8', 5),
    (3, 'ЗАО "Продукт-Маркет"', 'Васильев Дмитрий Алексеевич', 'info@product-market.ru', '+7(495)888-88-88', 'г. Москва, ул. Гагарина, д. 12', 7);

INSERT INTO sales (partner_id, product_id, quantity, sale_date) VALUES
    (1, 1, 100, '2026-01-15'),
    (1, 2, 50, '2026-01-20'),
    (1, 3, 75, '2026-02-10'),
    (2, 4, 30, '2026-01-25'),
    (2, 5, 40, '2026-02-05'),
    (3, 1, 200, '2026-01-10'),
    (3, 6, 120, '2026-01-18'),
    (3, 7, 150, '2026-02-01'),
    (4, 8, 60, '2026-01-12'),
    (4, 9, 200, '2026-01-22'),
    (5, 10, 80, '2026-01-28'),
    (5, 11, 150, '2026-02-08'),
    (6, 2, 90, '2026-01-05'),
    (6, 4, 45, '2026-01-30'),
    (7, 3, 30, '2026-02-12'),
    (8, 5, 25, '2026-02-15');

CREATE INDEX idx_partners_type ON partners(partner_type_id);
CREATE INDEX idx_partners_rating ON partners(rating);
CREATE INDEX idx_sales_partner ON sales(partner_id);
CREATE INDEX idx_sales_product ON sales(product_id);
CREATE INDEX idx_sales_date ON sales(sale_date);
CREATE INDEX idx_products_type ON products(product_type_id);

GRANT ALL PRIVILEGES ON SCHEMA app TO app;
GRANT ALL PRIVILEGES ON ALL TABLES IN SCHEMA app TO app;
GRANT ALL PRIVILEGES ON ALL SEQUENCES IN SCHEMA app TO app;
GRANT ALL PRIVILEGES ON ALL FUNCTIONS IN SCHEMA app TO app;
