
# Declaracion de variables
precio_producto = float(input("Bienvenidos a tiendas beba army :D\nIngrese el precio del producto: "))
cod_descuento = int(input("Ingrese su codigo de descuento: 1 = estudiante, 2 = empleado, 3 = cliente frecuente: "))

# Inicializamos el precio final con el precio original
precio_final = precio_producto

# Aplicar descuento segun codigo
if cod_descuento == 1:  # estudiante 10%
    precio_final = precio_producto - (precio_producto * 0.10)
    print("El precio final con descuento es:", round(precio_final, 2))
elif cod_descuento == 2:  # empleado 15%
    precio_final = precio_producto - (precio_producto * 0.15)
    print("El precio final con descuento es:", round(precio_final, 2))
elif cod_descuento == 3:  # cliente frecuente 20%
    precio_final = precio_producto - (precio_producto * 0.20)
    print("El precio final con descuento es:", round(precio_final, 2))
else:
    print("Codigo de descuento invalido")

# Descuento adicional si el precio es mayor o igual a 500
if precio_producto >= 500:
    precio_final = precio_producto - (precio_producto * 0.05)
    print("El precio final con descuento adicional es:", round(precio_final, 2))
else:
    precio_final = precio_producto