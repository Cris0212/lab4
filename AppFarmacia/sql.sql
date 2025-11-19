-- Database: farmacia_lab4

-- DROP DATABASE IF EXISTS farmacia_lab4;

CREATE DATABASE farmacia_lab4
    WITH
    OWNER = postgres
    ENCODING = 'UTF8'
    LC_COLLATE = 'Spanish_Panama.1252'
    LC_CTYPE = 'Spanish_Panama.1252'
    LOCALE_PROVIDER = 'libc'
    TABLESPACE = pg_default
    CONNECTION LIMIT = -1
    IS_TEMPLATE = False;

	-- OPCIONAL: si ya intentaste algo antes y quieres limpiar, descomenta estas líneas:
-- DROP TABLE IF EXISTS detalle_pedido CASCADE;
-- DROP TABLE IF EXISTS pedidos CASCADE;
-- DROP TABLE IF EXISTS medicamentos CASCADE;
-- DROP TABLE IF EXISTS usuarios CASCADE;
-- DROP TABLE IF EXISTS roles CASCADE;

-----------------------------------------------------------
-- TABLAS
-----------------------------------------------------------

CREATE TABLE IF NOT EXISTS roles (
    id_rol SERIAL PRIMARY KEY,
    nombre VARCHAR(20) NOT NULL -- 'Admin' o 'Cliente'
);

CREATE TABLE IF NOT EXISTS usuarios (
    id_usuario SERIAL PRIMARY KEY,
    usuario    VARCHAR(50) UNIQUE NOT NULL,
    contrasena VARCHAR(100) NOT NULL,
    id_rol     INT NOT NULL REFERENCES roles(id_rol)
);

CREATE TABLE IF NOT EXISTS medicamentos (
    id_medicamento SERIAL PRIMARY KEY,
    nombre   VARCHAR(100) NOT NULL,
    imagen   VARCHAR(255),
    cantidad INT NOT NULL,
    precio   NUMERIC(10,2) NOT NULL
);

CREATE TABLE IF NOT EXISTS pedidos (
    id_pedido  SERIAL PRIMARY KEY,
    id_cliente INT NOT NULL REFERENCES usuarios(id_usuario),
    fecha      TIMESTAMP NOT NULL DEFAULT NOW(),
    total      NUMERIC(10,2) NOT NULL
);

CREATE TABLE IF NOT EXISTS detalle_pedido (
    id_detalle     SERIAL PRIMARY KEY,
    id_pedido      INT NOT NULL REFERENCES pedidos(id_pedido),
    id_medicamento INT NOT NULL REFERENCES medicamentos(id_medicamento),
    cantidad       INT NOT NULL,
    precio_unitario NUMERIC(10,2) NOT NULL
);

-----------------------------------------------------------
-- DATOS INICIALES
-----------------------------------------------------------

-- ROLES
INSERT INTO roles(nombre)
SELECT 'Admin'
WHERE NOT EXISTS (SELECT 1 FROM roles WHERE nombre = 'Admin');

INSERT INTO roles(nombre)
SELECT 'Cliente'
WHERE NOT EXISTS (SELECT 1 FROM roles WHERE nombre = 'Cliente');

-- USUARIO ADMIN POR DEFECTO
INSERT INTO usuarios(usuario, contrasena, id_rol)
SELECT 'admin', '1234', r.id_rol
FROM roles r
WHERE r.nombre = 'Admin'
  AND NOT EXISTS (SELECT 1 FROM usuarios WHERE usuario = 'admin');

-- INVENTARIO INICIAL
INSERT INTO medicamentos(nombre, imagen, cantidad, precio)
SELECT * FROM (
    VALUES
        ('Paracetamol', NULL, 100, 0.50),
        ('Ibuprofeno',  NULL,  50, 1.20),
        ('Amoxicilina', NULL,  30, 2.50),
        ('Loratadina',  NULL,  75, 0.75),
        ('Omeprazol',   NULL, 200, 0.60)
) AS v(nombre, imagen, cantidad, precio)
WHERE NOT EXISTS (SELECT 1 FROM medicamentos);

-----------------------------------------------------------
-- BORRAR FUNCIONES/PROCEDIMIENTOS SI EXISTEN
-----------------------------------------------------------

DROP FUNCTION IF EXISTS fn_login(VARCHAR, VARCHAR);
DROP FUNCTION IF EXISTS fn_registrar_cliente(VARCHAR, VARCHAR);
DROP FUNCTION IF EXISTS fn_listar_medicamentos();
DROP FUNCTION IF EXISTS fn_crear_pedido(INT, NUMERIC);
DROP FUNCTION IF EXISTS fn_listar_pedidos();

DROP PROCEDURE IF EXISTS sp_agregar_medicamento(VARCHAR, VARCHAR, INT, NUMERIC);
DROP PROCEDURE IF EXISTS sp_modificar_medicamento(INT, VARCHAR, VARCHAR, INT, NUMERIC);
DROP PROCEDURE IF EXISTS sp_eliminar_medicamento(INT);
DROP PROCEDURE IF EXISTS sp_reabastecer_medicamento(INT, INT);
DROP PROCEDURE IF EXISTS sp_agregar_detalle_pedido(INT, INT, INT, NUMERIC);
DROP PROCEDURE IF EXISTS sp_descontar_inventario(INT, INT);

-----------------------------------------------------------
-- FUNCIÓN LOGIN
-----------------------------------------------------------

CREATE OR REPLACE FUNCTION fn_login(
    p_usuario VARCHAR,
    p_contra  VARCHAR
)
RETURNS TABLE(
    id_usuario INT,
    usuario    VARCHAR,
    rol        VARCHAR
) AS
$$
BEGIN
    RETURN QUERY
    SELECT u.id_usuario,
           u.usuario,
           r.nombre AS rol
    FROM usuarios u
    JOIN roles r ON u.id_rol = r.id_rol
    WHERE u.usuario   = p_usuario
      AND u.contrasena = p_contra;
END;
$$ LANGUAGE plpgsql;

-----------------------------------------------------------
-- REGISTRO DE CLIENTE
-----------------------------------------------------------

CREATE OR REPLACE FUNCTION fn_registrar_cliente(
    p_usuario VARCHAR,
    p_contra  VARCHAR
)
RETURNS INT AS
$$
DECLARE
    v_id INT;
    v_idrol_cliente INT;
BEGIN
    SELECT id_rol INTO v_idrol_cliente
    FROM roles
    WHERE nombre = 'Cliente';

    IF v_idrol_cliente IS NULL THEN
        RAISE EXCEPTION 'No existe rol Cliente';
    END IF;

    INSERT INTO usuarios(usuario, contrasena, id_rol)
    VALUES (p_usuario, p_contra, v_idrol_cliente)
    RETURNING id_usuario INTO v_id;

    RETURN v_id;
END;
$$ LANGUAGE plpgsql;

-----------------------------------------------------------
-- LISTAR MEDICAMENTOS
-----------------------------------------------------------

CREATE OR REPLACE FUNCTION fn_listar_medicamentos()
RETURNS TABLE(
    id_medicamento INT,
    nombre   VARCHAR,
    imagen   VARCHAR,
    cantidad INT,
    precio   NUMERIC
) AS
$$
BEGIN
    RETURN QUERY
    SELECT m.id_medicamento,
           m.nombre,
           m.imagen,
           m.cantidad,
           m.precio
    FROM medicamentos m
    ORDER BY m.nombre;
END;
$$ LANGUAGE plpgsql;

-----------------------------------------------------------
-- AGREGAR MEDICAMENTO
-----------------------------------------------------------

CREATE OR REPLACE PROCEDURE sp_agregar_medicamento(
    p_nombre   VARCHAR,
    p_imagen   VARCHAR,
    p_cantidad INT,
    p_precio   NUMERIC
)
LANGUAGE plpgsql
AS
$$
BEGIN
    INSERT INTO medicamentos(nombre, imagen, cantidad, precio)
    VALUES (p_nombre, p_imagen, p_cantidad, p_precio);
END;
$$;

-----------------------------------------------------------
-- MODIFICAR MEDICAMENTO
-----------------------------------------------------------

CREATE OR REPLACE PROCEDURE sp_modificar_medicamento(
    p_id        INT,
    p_nombre    VARCHAR,
    p_imagen    VARCHAR,
    p_cantidad  INT,
    p_precio    NUMERIC
)
LANGUAGE plpgsql
AS
$$
BEGIN
    UPDATE medicamentos
    SET nombre   = p_nombre,
        imagen   = p_imagen,
        cantidad = p_cantidad,
        precio   = p_precio
    WHERE id_medicamento = p_id;
END;
$$;

-----------------------------------------------------------
-- ELIMINAR MEDICAMENTO
-----------------------------------------------------------

CREATE OR REPLACE PROCEDURE sp_eliminar_medicamento(
    p_id INT
)
LANGUAGE plpgsql
AS
$$
BEGIN
    DELETE FROM medicamentos
    WHERE id_medicamento = p_id;
END;
$$;

-----------------------------------------------------------
-- REABASTECER MEDICAMENTO
-----------------------------------------------------------

CREATE OR REPLACE PROCEDURE sp_reabastecer_medicamento(
    p_id       INT,
    p_cantidad INT
)
LANGUAGE plpgsql
AS
$$
BEGIN
    UPDATE medicamentos
    SET cantidad = cantidad + p_cantidad
    WHERE id_medicamento = p_id;
END;
$$;

-----------------------------------------------------------
-- CREAR PEDIDO (DEVUELVE ID)
-----------------------------------------------------------

CREATE OR REPLACE FUNCTION fn_crear_pedido(
    p_id_cliente INT,
    p_total      NUMERIC
)
RETURNS INT AS
$$
DECLARE
    v_id_pedido INT;
BEGIN
    INSERT INTO pedidos(id_cliente, total)
    VALUES (p_id_cliente, p_total)
    RETURNING id_pedido INTO v_id_pedido;

    RETURN v_id_pedido;
END;
$$ LANGUAGE plpgsql;

-----------------------------------------------------------
-- AGREGAR DETALLE DE PEDIDO
-----------------------------------------------------------

CREATE OR REPLACE PROCEDURE sp_agregar_detalle_pedido(
    p_id_pedido       INT,
    p_id_medicamento  INT,
    p_cantidad        INT,
    p_precio_unitario NUMERIC
)
LANGUAGE plpgsql
AS
$$
BEGIN
    INSERT INTO detalle_pedido(id_pedido, id_medicamento, cantidad, precio_unitario)
    VALUES (p_id_pedido, p_id_medicamento, p_cantidad, p_precio_unitario);
END;
$$;

-----------------------------------------------------------
-- DESCONTAR INVENTARIO
-----------------------------------------------------------

CREATE OR REPLACE PROCEDURE sp_descontar_inventario(
    p_id_medicamento INT,
    p_cantidad       INT
)
LANGUAGE plpgsql
AS
$$
DECLARE
    v_actual INT;
BEGIN
    SELECT cantidad INTO v_actual
    FROM medicamentos
    WHERE id_medicamento = p_id_medicamento
    FOR UPDATE;

    IF v_actual IS NULL THEN
        RAISE EXCEPTION 'Medicamento no existe';
    END IF;

    IF v_actual < p_cantidad THEN
        RAISE EXCEPTION 'Inventario insuficiente. Disponible: %, solicitado: %',
                        v_actual, p_cantidad;
    END IF;

    UPDATE medicamentos
    SET cantidad = cantidad - p_cantidad
    WHERE id_medicamento = p_id_medicamento;
END;
$$;

-----------------------------------------------------------
-- LISTAR PEDIDOS (PARA EL FARMACÉUTICO)
-----------------------------------------------------------

CREATE OR REPLACE FUNCTION fn_listar_pedidos()
RETURNS TABLE(
    id_pedido INT,
    cliente   VARCHAR,
    fecha     TIMESTAMP,
    total     NUMERIC
) AS
$$
BEGIN
    RETURN QUERY
    SELECT p.id_pedido,
           u.usuario AS cliente,
           p.fecha,
           p.total
    FROM pedidos p
    JOIN usuarios u ON p.id_cliente = u.id_usuario
    ORDER BY p.fecha DESC;
END;
$$ LANGUAGE plpgsql;
