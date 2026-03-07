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

<h3>3. Arquitectura del Sistema (Programación Orientada a Objetos)</h3>

<p align="justify">
El sistema fue desarrollado utilizando el lenguaje de programación C# bajo el paradigma de Programación Orientada a Objetos (POO). Esta metodología permite estructurar el programa en clases que representan entidades del sistema y separan claramente las responsabilidades entre los distintos componentes del software.
</p>

<b>Libro.cs (Modelo)</b><br>
<p align="justify">
Esta clase representa la entidad principal del sistema: el libro. Define los atributos necesarios para almacenar la información bibliográfica, tales como ISBN, título, autor y categoría. Cada objeto de esta clase corresponde a un registro dentro del catálogo bibliográfico.
</p>

<b>BibliotecaManager.cs (Gestión del sistema)</b><br>
<p align="justify">
Esta clase contiene la lógica principal para la administración del catálogo de libros. En ella se implementan las estructuras de datos utilizadas en el sistema, incluyendo un Dictionary que almacena los libros utilizando el ISBN como clave y un HashSet que permite evitar duplicaciones dentro de la colección. Además, esta clase gestiona las operaciones de registro, búsqueda y visualización de los libros almacenados.
</p>

<b>Program.cs (Punto de entrada)</b><br>
<p align="justify">
Esta clase corresponde al punto de inicio de la aplicación. Desde aquí se ejecuta el programa y se establece la interacción con el usuario mediante la consola, permitiendo acceder a las funcionalidades implementadas dentro del sistema.
</p>

<br>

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
