# 06 — Módulo Usuarios y cuenta corriente

Vive en [legacy/modulos/usuarios/](../legacy/modulos/usuarios/) y maneja
**tanto clientes** (con cuenta corriente) **como operadores** del sistema.

## 06.1 Modelo de usuario

`usuarios.tipoUser`:

| Valor | Rol                                                                    |
| ----- | ---------------------------------------------------------------------- |
| 1     | Cliente (no se loguea, solo se le imputan ventas).                     |
| 2     | Vendedor.                                                              |
| 3     | Administrador.                                                         |
| 4     | Super Administrador (read-only en edición).                            |

`usuarios.lista` (lista de precios aplicada al cliente):

| Valor | Significado                          |
| ----- | ------------------------------------ |
| 1     | Normal.                              |
| 2     | Especial.                            |
| 3     | −5 %.                                |
| 4     | −10 %.                               |

## 06.2 Listado — `index.php`

Tabla de usuarios con filtros y enlaces a edición / cuenta corriente.

## 06.3 Alta rápida — `nuevo.php`

Crea un cliente con datos mínimos:

```sql
INSERT INTO usuarios (
    tipoUser, nombre, apellido, user, dni, nacimiento,
    domicilio, tel, cel, mail, acuerdo, lista
) VALUES (1, ..., 1)  -- tipoUser=Cliente, lista=Normal
```

`user` se compone como `nombre + ' ' + apellido`. Tras crear, ofrece
link a edición para asignar privilegios (cambiar `tipoUser`, definir
contraseña, etc.).

## 06.4 Edición — `editar.php`

Dos columnas:

- **Datos personales**: nombre, apellido, dni, nacimiento, domicilio,
  tel, cel, mail, **acuerdo**, **saldo**.
- **Datos de sistema**: `tipoUser` (1/2/3, _solo lectura si 4_), `user`,
  `pass` (texto plano), `lista` (1..4).

## 06.5 Cuenta corriente — `cuenta-corriente.php`

Es el archivo más rico del módulo. Muestra el extracto del cliente con
filtros por mes o por rango de fechas.

### Tipos de movimiento (`ventas.tipo`)

| Tipo | Significado            | Efecto en saldo                                           |
| ---- | ---------------------- | --------------------------------------------------------- |
| 1    | Venta                  | Suma al saldo lo cargado a `c_corriente`.                 |
| 2    | Devolución             | Resta del saldo.                                          |
| 3    | Pago / Anticipo        | `c_corriente` negativo: resta saldo (registra el pago).   |
| 4    | Reprecio (`actualizar`)| Recalcula con la lista actual del cliente y registra el delta. |
| 5    | Ajuste manual          | Importe + detalle libre.                                  |

### Acciones (vía GET)

| Param                                         | Acción                                                                     |
| --------------------------------------------- | -------------------------------------------------------------------------- |
| `?pago=Cargar&efectivo=X&tarjetas=Y`          | Inserta `ventas` tipo=3 con `c_corriente = -(X+Y)` y descuenta saldo.      |
| `?ajuste=Cargar&detalle=...&importe=Z`        | Inserta `ventas` tipo=5; ajusta saldo.                                     |
| `?actualizar=Actualizar`                      | Recorre ventas no pagadas y recalcula con `usuarios.lista` actual del cliente; emite `ventas` tipo=4 con la diferencia. |

### Display

- Datos del cliente: nombre, DNI, domicilio, celular.
- Métricas: **Saldo**, **Acuerdo**, **Disponibilidad** (= acuerdo − saldo).
- Tabla de movimientos del período.

### Regla de negocio crítica

> En cualquier inserción que aumente el saldo (incluida la venta normal
> con `c_corriente > 0`), se valida `saldo + nuevo > acuerdo` y se aborta
> si lo supera.
