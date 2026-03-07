<h1 align="center">Práctico Experimental 03</h1>
<h2 align="center">Implementación de Conjuntos y Mapas</h2>

<hr>

<h3>1. Información General</h3>

<b>Institución:</b> Universidad Estatal Amazónica (UEA) <br>
<b>Carrera:</b> Tecnologías de la Información <br>
<b>Asignatura:</b> Estructura de Datos <br>
<b>Autores:</b> Garcia Arreaga Jeison Teobaldo, Cornejo Olaya Lissi Antonella <br>
<b>Proyecto:</b> Sistema de Registro y Gestión de Libros <br>
<b>Estructuras de datos utilizadas:</b> HashSet y Dictionary (Mapas)

<br>

<h3>2. Descripción del Proyecto</h3>

<p align="justify">
El presente proyecto académico tiene como objetivo desarrollar un sistema de gestión de libros que permita registrar, almacenar y consultar información bibliográfica mediante el uso de estructuras de datos eficientes. La implementación se realiza con el propósito de aplicar de manera práctica los conceptos estudiados en la asignatura de Estructura de Datos, particularmente aquellos relacionados con conjuntos y mapas.
</p>

<p align="justify">
El sistema simula el funcionamiento de un catálogo bibliográfico digital donde cada libro es identificado mediante un código ISBN único. Para garantizar la integridad de los datos se utilizan estructuras que permiten evitar registros duplicados y facilitar el acceso rápido a la información almacenada.
</p>

<p align="justify">
A través de esta implementación se busca evidenciar cómo la correcta selección de estructuras de datos influye directamente en la organización, almacenamiento y recuperación de información dentro de un sistema informático, permitiendo optimizar el rendimiento de las operaciones de búsqueda y registro.
</p>

<br>

<h3>3. Arquitectura del Sistema </h3>

<p align="justify">
El sistema fue desarrollado utilizando el lenguaje de programación C# bajo el paradigma de Programación Orientada a Objetos (POO). Este enfoque permite organizar el software en clases que representan entidades del sistema y separan las responsabilidades entre los distintos componentes del programa. De esta manera se logra una estructura modular que facilita el mantenimiento, la reutilización del código y la comprensión general del sistema.
</p>

<b>Libro.cs (Modelo de datos)</b><br>
<p align="justify">
Esta clase representa la entidad fundamental del sistema: el libro. Define los atributos necesarios para almacenar la información bibliográfica, tales como ISBN, título, autor, código de clasificación Dewey y subcategoría. Además, sobrescribe los métodos Equals y GetHashCode para garantizar que dos libros se consideren iguales cuando poseen el mismo ISBN, lo que permite evitar duplicados al utilizar estructuras como HashSet.
</p>

<b>GeneradorDatos.cs (Generador de datos de prueba)</b><br>
<p align="justify">
Esta clase está diseñada para generar libros de forma automática utilizando datos aleatorios. Su objetivo es simular una base de datos bibliográfica real con múltiples registros. Para ello combina diferentes arreglos de palabras que permiten construir títulos, autores, códigos Dewey y subcategorías, generando así una gran variedad de libros que pueden ser utilizados para probar el funcionamiento y rendimiento del sistema.
</p>

<b>BibliotecaManager.cs (Gestión del catálogo)</b><br>
<p align="justify">
Esta clase administra el catálogo principal de la biblioteca. Utiliza un Dictionary para organizar los libros según su categoría principal del sistema Dewey y un HashSet para almacenar los libros dentro de cada categoría evitando duplicados. Además, mantiene un índice secundario basado en ISBN que permite realizar búsquedas optimizadas con complejidad O(1). También incluye métodos para registrar libros, obtener el catálogo completo y realizar búsquedas por ISBN o por título.
</p>

<b>ReporteBiblioteca.cs (Generación de reportes)</b><br>
<p align="justify">
Esta clase se encarga de generar y mostrar reportes del catálogo bibliográfico. Permite visualizar el catálogo completo organizado por categorías del sistema Dewey y mostrar estadísticas sobre la cantidad de libros en cada área del conocimiento. De esta forma facilita el análisis de la información almacenada en el sistema.
</p>

<b>Program.cs (Punto de entrada del sistema)</b><br>
<p align="justify">
Esta clase contiene el método principal Main, que representa el punto de inicio de la aplicación. Desde aquí se inicializan los componentes principales del sistema, se genera una base de datos de prueba con 1000 libros y se controla la interacción con el usuario mediante un menú en consola que permite registrar libros, realizar búsquedas y visualizar reportes del catálogo.
</p>

<h3>4. Análisis de las Estructuras de Datos Utilizadas</h3>

<p align="justify">
La implementación del sistema se basa en el uso de dos estructuras de datos fundamentales: los conjuntos y los mapas. El HashSet se utiliza para garantizar la unicidad de ciertos elementos dentro del sistema, evitando que se registren datos duplicados. Esta estructura resulta especialmente útil cuando se requiere mantener la integridad de la información almacenada.
</p>

<p align="justify">
Por otra parte, el Dictionary permite almacenar pares de datos clave–valor, donde el ISBN funciona como identificador único para cada libro. Esta estructura permite realizar búsquedas rápidas dentro del sistema, ya que el acceso a los elementos se realiza directamente mediante su clave.
</p>

<p align="justify">
Gracias a la utilización de estas estructuras, operaciones como el registro y la búsqueda de libros por ISBN presentan una complejidad promedio de O(1), lo que significa que el tiempo de ejecución permanece prácticamente constante incluso cuando el número de registros aumenta.
</p>

<br>

<h3>5. Conclusión</h3>

<p align="justify">
El desarrollo del presente proyecto permitió aplicar de manera práctica los conceptos relacionados con estructuras de datos, específicamente conjuntos y mapas, dentro de un contexto de programación real. La implementación de un sistema de gestión de libros evidenció la importancia de seleccionar adecuadamente las estructuras utilizadas para el almacenamiento y recuperación de información.
</p>

<p align="justify">
El uso de HashSet y Dictionary permitió optimizar el manejo de los datos, evitar duplicaciones y mejorar la eficiencia de las operaciones de búsqueda dentro del sistema. De esta manera, el proyecto cumple con los objetivos planteados en la asignatura de Estructura de Datos y demuestra cómo las estructuras adecuadas contribuyen al desarrollo de software más eficiente y organizado.
</p>

<hr>

<p align="center">
Proyecto académico desarrollado para la asignatura de <b>Estructura de Datos</b><br>
Carrera de Tecnologías de la Información<br>
Universidad Estatal Amazónica
</p>
