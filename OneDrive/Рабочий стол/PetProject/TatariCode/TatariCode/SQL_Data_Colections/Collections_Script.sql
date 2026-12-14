-- 1. Создаем базу данных (если её нет)
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'TatariCodeDB')
BEGIN
    CREATE DATABASE TatariCodeDB;
END
GO

-- Переключаемся на нашу базу
USE TatariCodeDB;
GO

-- 2. Удаляем старую таблицу (чтобы начать с чистого листа)
IF OBJECT_ID('dbo.Collections', 'U') IS NOT NULL
    DROP TABLE dbo.Collections;
GO

-- 3. Создаем таблицу
CREATE TABLE Collections (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    ImagePath NVARCHAR(200) NOT NULL,
    Collected INT NOT NULL
);
GO

-- 4. Заполняем данными (DML - INSERT) - ВСЕ 15 КОЛЛЕКЦИЙ
INSERT INTO Collections (Name, ImagePath, Collected) VALUES 
('Груня', '/TatariCollectionPicture/Grunya_albom.png', 5),
('Пиробей', '/TatariCollectionPicture/Pirobey_albom.png', 8),
('Каплянка', '/TatariCollectionPicture/Caplyanka_albom.png', 2),
('Стуквостик', '/TatariCollectionPicture/Stykvostic_albom.png', 5),
('Шокал', '/TatariCollectionPicture/Shokal_albom.png', 9),
('Кольцехвост', '/TatariCollectionPicture/Kolcehvost_albom.png', 7),
('Костюлька', '/TatariCollectionPicture/Kostulka_albom.png', 0),
('Айкидёнок', '/TatariCollectionPicture/Aikidenok_albom.png', 0),
('Игрунка', '/TatariCollectionPicture/Igrunka_albom.png', 7),
('Богомоляля', '/TatariCollectionPicture/Bogomolyalya_albom.png', 7),
('Пламяв', '/TatariCollectionPicture/Plamyav_albom.png', 8),
('Тресокот', '/TatariCollectionPicture/Tresokot_albom.png', 9),
('Веселапа', '/TatariCollectionPicture/Veselapa_albom.png', 3),
('Момопотам', '/TatariCollectionPicture/Momopotam_albom.png', 5),
('Вспыш', '/TatariCollectionPicture/Vspish_albom.png', 5);
GO

-- 5. Проверяем результат (DML - SELECT)
SELECT * FROM Collections;
GO

-- 6. Демонстрация UPDATE (Обновление)
-- Например, у Груни стало 6 карт (было 5)
UPDATE Collections SET Collected = 6 WHERE Name = 'Груня';

-- 7. Демонстрация DELETE (Удаление)
-- Например, удаляем Костюльку (у которой 0 карт)
DELETE FROM Collections WHERE Name = 'Костюлька';
GO

-- 8. Финальная проверка (должно остаться 14 строк, так как Костюльку удалили)
SELECT * FROM Collections;
GO