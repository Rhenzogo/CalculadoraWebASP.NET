# Calculadora Web ASP.NET MVC — Examen Final POO

Proyecto desarrollado para el **Examen Final del curso de Programación Orientada a Objetos** en la **Universidad Panamericana (UPANA)**.

**URL del Repositorio en GitHub:** [https://github.com/Rhenzogo/CalculadoraWebASP.NET](https://github.com/Rhenzogo/CalculadoraWebASP.NET)

---

## 📋 Requerimientos Implementados

### 1. Diagrama de Clases UML
El modelo `Calculadora` se implementó siguiendo fielmente el diagrama UML de clases:

```
«model»
Calculadora
-----------------------------
+double Numero1
+double Numero2
-----------------------------
+double Sumar()
+double Restar()
+double Multiplicar()
+double Dividir()
```

Ubicación del código: [`Models/Calculadora.cs`](file:///c:/Users/TRON/Documents/UPANA/Segundo%20semestre/Programaci%C3%B3n%20Orientada%20a%20Objetos/Examen%20final%20POO/Models/Calculadora.cs).

### 2. Requerimientos Funcionales
1. **Interfaz Web**: Permite ingresar **Número 1**, **Número 2**, y seleccionar una **operación** (Suma, Resta, Multiplicación o División).
2. **Botón Calcular**: Muestra el resultado de forma destacada y guarda la operación en un historial con el formato solicitado: `HH:mm:ss -> 4 x 3 = 12`.
3. **Botón "AC" (All Clear)**:
   - Limpia los campos de Número 1 y Número 2.
   - Borra el historial completo.
4. **Botón "Exportar a CSV"**: Genera y descarga un archivo `.csv` con todo el historial de cálculos formateado y compatible con Excel (codificación UTF-8 con BOM).
5. **Diseño Ordenado y Legible**: Interfaz responsive construida con Bootstrap 5, tarjetas separadas para la calculadora y el historial, badges dinámicos y estilos limpios.
6. **Validación de División entre Cero**: Muestra una advertencia clara cuando el usuario intenta dividir entre cero (`No se puede dividir entre cero.`), previniendo caídas o excepciones no controladas.
7. **Pruebas Unitarias (xUnit)**: Proyecto de pruebas incluido en [`CalculadoraTests`](file:///c:/Users/TRON/Documents/UPANA/Segundo%20semestre/Programaci%C3%B3n%20Orientada%20a%20Objetos/Examen%20final%20POO/CalculadoraTests) que valida cada método del modelo UML y la excepción de división por cero.

---

## 📸 Capturas de Pantalla de la Aplicación

Las capturas de pantalla tomadas durante las pruebas se encuentran almacenadas en la carpeta [`capturas/`](file:///c:/Users/TRON/Documents/UPANA/Segundo%20semestre/Programaci%C3%B3n%20Orientada%20a%20Objetos/Examen%20final%20POO/capturas):

1. **Cálculo y Resultado (`4 x 3 = 12`)**:  
   `capturas/1_calculo_multiplicacion.png`

2. **Historial de Operaciones y Contador**:  
   `capturas/2_historial_operaciones.png`

3. **Validación de División entre Cero (`10 / 0`)**:  
   `capturas/3_validacion_division_cero.png`

4. **Acción AC (All Clear) — Limpieza Completa**:  
   `capturas/4_all_clear_ac.png`

---

## 🚀 Cómo Ejecutar el Proyecto

### Requisitos
- SDK de .NET 8.0 / .NET 10.0 instalado.

### Comandos de ejecución:
```bash
# Restaurar dependencias y compilar
dotnet build

# Ejecutar pruebas unitarias
dotnet test CalculadoraTests/CalculadoraTests.csproj

# Ejecutar la aplicación web
dotnet run --launch-profile http
```

La aplicación estará disponible en: [http://localhost:5190](http://localhost:5190)
