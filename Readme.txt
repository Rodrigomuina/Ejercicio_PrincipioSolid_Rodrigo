para este ejercicio implementamos los dos principios SOLID de SRP y DIP

Responsabilidad Única:

El script CambiarColor solo se encarga de cambiar el color del cuadrado. No detecta clics ni hace otras cosas.

Inversión de Dependencias:

El script DetectarClick no sabe qué acción se va a ejecutar. Solo llama a una función.
si en algun momento quiero que en vez de cambiar color se reproduzca un sonido, puedo cambiar el script "CambiarColor" sin modificar el de clik.