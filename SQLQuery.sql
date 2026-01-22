use CleanArch

INSERT INTO Categories (Name)
VALUES
('Administración'),
('IT'),
('Recursos Humanos'),
('Finanzas'),
('Ventas');

INSERT INTO Employees (FullName, Email, CategoryId)
VALUES
('Juan Pérez', 'juan.perez@empresa.com', 2),     -- IT
('María López', 'maria.lopez@empresa.com', 1),  -- Administración
('Carlos Gómez', 'carlos.gomez@empresa.com', 3),-- RRHH
('Ana Martínez', 'ana.martinez@empresa.com', 4),-- Finanzas
('Luis Torres', 'luis.torres@empresa.com', 5),  -- Ventas
('Sofía Ramírez', 'sofia.ramirez@empresa.com', 2),
('Pedro Sánchez', 'pedro.sanchez@empresa.com', 1);


select e.FullName from Employees e inner join Categories c on e.CategoryId = c.Id