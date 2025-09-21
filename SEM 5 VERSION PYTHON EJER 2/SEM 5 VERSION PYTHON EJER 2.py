import math


# Entrada
nota = int(input("Ingrese la nota del estudiante (0 - 20): "))

# Validación
if nota < 0 or nota > 20:
    print("Error: la nota debe estar entre 0 y 20")
else:
    # Clasificación 
    if 0 <= nota <= 10:
        print("Desaprobado")
    elif 11 <= nota <= 13:
        print("Regular")
    elif 14 <= nota <= 17:
        print("Bueno")
    elif 18 <= nota <= 20:
        print("Excelente")

    # Condicionales adicionales
    if nota >= 14 and nota % 2 == 0:
        print("Buen desempeño con nota par")

    if nota % 2 != 0 or nota < 11:
        print("Necesita reforzar")

    # Cálculos
    raiz = math.sqrt(nota)
    cubo = math.pow(nota, 3)

    print(f"Raiz cuadrada: {raiz:.1f}")
    print(f"Potencia al cubo: {cubo}")