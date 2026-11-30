CREATE DATABASE CompanyDB
GO
USE CompanyDB
GO

CREATE SCHEMA Sales
GO

CREATE SEQUENCE Sales.emp_seq
START WITH 1
INCREMENT BY 1
GO

CREATE TABLE Sales.employees
(
employee_id INT,
first_name VARCHAR(50),
last_name VARCHAR(50),
salary DECIMAL(18,2),
)
GO

ALTER TABLE Sales.employees
ADD hire_date DATE;
GO

INSERT INTO Sales.employees (first_name,last_name,salary,hire_date) VALUES
('John', 'Smith', 45000, '2020-05-10'),
('Jane', 'Doe', 60000, '2019-11-15'),
('Michael', 'Johnson', 52000, '2021-03-20'),
('Alice', 'Adams', 40000, NULL),
('Bob', 'Brown', 75000, '2022-01-01'),
('Charlie', 'Davis', 50000, '2020-08-25')
GO

SELECT*
FROM Sales.employees;

SELECT first_name + ' ' + last_name AS full_name
FROM Sales.employees;

SELECT AVG(salary) AS AverageSalary
FROM Sales.employees;

SELECT*
FROM Sales.employees
WHERE salary > 50000;

SELECT*
FROM Sales.employees
WHERE YEAR(hire_date) = 2020;

SELECT*
FROM Sales.employees
WHERE last_name LIKE 'S%';

SELECT TOP 10 *
FROM Sales.employees
ORDER BY salary DESC;

SELECT *
FROM Sales.employees
WHERE salary BETWEEN 40000 AND 60000;

SELECT *
FROM Sales.employees
WHERE first_name LIKE '%man%' OR last_name LIKE '%man%';

SELECT *
FROM Sales.employees
WHERE hire_date IS NULL;

SELECT * 
FROM Sales.employees
WHERE salary IN (40000, 45000, 50000);

SELECT * 
FROM Sales.employees
WHERE hire_date BETWEEN '2020-01-01' AND '2021-01-01';

SELECT * 
FROM Sales.employees
ORDER BY salary DESC;

SELECT TOP 5 * 
FROM Sales.employees
ORDER BY last_name ASC;

SELECT * 
FROM Sales.employees
WHERE salary > 55000 AND YEAR(hire_date) = 2020;

SELECT * 
FROM Sales.employees
WHERE first_name IN ('John', 'Jane');

SELECT * 
FROM Sales.employees
WHERE salary <= 55000 AND hire_date > '2022-01-01';

SELECT * 
FROM Sales.employees 
WHERE salary > (SELECT AVG(salary) FROM Sales.employees);

SELECT * 
FROM Sales.employees 
ORDER BY salary DESC 
OFFSET 2 ROWS FETCH NEXT 5 ROWS ONLY;

SELECT * 
FROM Sales.employees 
WHERE hire_date > '2021-01-01' 
ORDER BY first_name ASC

SELECT * 
FROM Sales.employees 
WHERE salary > 50000 AND last_name NOT LIKE 'A%';

SELECT * 
FROM Sales.employees 
WHERE salary IS NOT NULL;

SELECT *
FROM Sales.employees
WHERE (first_name LIKE '%E%' OR first_name LIKE '%I%')
AND salary >45000;

