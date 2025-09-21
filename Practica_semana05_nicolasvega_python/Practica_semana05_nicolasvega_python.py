def ejer1():
    #Variables
    precio_producto=float(input("Ingrese el precio del producto: "))
    print("Ingresar que tipo que tipo de codigo tiene usted: ")
    print("Estudiante")
    print("Empleado")
    print("Cliente Frecuente")
    tipo_de_persona=input("\nIngrese el tipo de codigo: ")

    #Inicializacion de descuento
    descuento_1=0
    descuento_2=0

    #Condicionales
    match tipo_de_persona.lower():
        case "estudiante":
            descuento_1 = 0.1
        case "empleado":
            descuento_1 = 0.15
        case "cliente frecuente":
            descuento_1 = 0.2
        case _: 
            print("Tipo de codigo no valido")
    
    if precio_producto >500:
        descuento_2 = 0.05
    else :
        descuento_2 = 0

    #Calculo del precio final
    descuento_1_apli = precio_producto - (precio_producto*descuento_1)
    descuento_2_apli = descuento_1_apli - (descuento_1_apli*descuento_2)

    #Salida
    print(f"El precio final del producto es: {round(descuento_2_apli,2)}")

def ejer2():

    #Variables
    nota=int(input("Ingrese su nota (0 - 20): "))

    #Proceso
    match nota:
        case n if 0 <= n <= 10:
            tip_estudiante ="Desaprobado"
        case n if 11 <= n <= 13:
            tip_estudiante ="Regular"
        case n if 14 <= n <= 17:
            tip_estudiante ="Bueno"
        case n if 18 <= n <= 20:
            tip_estudiante ="Excelente"
        case _:
            tip_estudiante ="Nota no valida"

    if 0 <= nota <= 20:
        if 14 <= nota <= 20:
            estudiante_es = "Tiene un buen desempeño"
        else:
            estudiante_es = "Necesita reforzar"
    else:
        estudiante_es = ""

    #Salida
    print("\nLa nota del estudiante es: ", nota)
    print("\nEl tipo de estudiante es: ", tip_estudiante)
    print(estudiante_es)

ejer2()