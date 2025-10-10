# Practica Evaluada 1 
**Universidad Fidélitas – Ingeniería en Sistemas de Computación**  
**Curso:** SC-701 Programación Avanzada en Web  
**Profesor:** Arce Vargas Richard  
**Periodo:** I Cuatrimestre, 2025  

---

## 👥 Integrantes del grupo
| Nombre completo | Rol en el equipo |
|------------------|------------------|
| **Ronald Joel Angulo Hernández** 
| **Marvin Gustavo Marín Lazo**
| **Sonia Sofía Umaña Piñar** 
| **Argenis David Cerrato Amador** 

---

## 🌐 Enlace del repositorio
🔗 https://github.com/Soniaumanap/Practica1.git

---

## 🧾 Especificación básica del proyecto

### 📌 Descripción general
El **Sistema Gestor de Números de Teléfono** es una aplicación desarrollada en **.NET (C#)** que permite administrar los registros de clientes y sus números telefónicos.  
El sistema fue diseñado para el **departamento de cartera**, brindando un control completo sobre la información de contacto de los clientes, con opciones para crear, modificar, visualizar y eliminar registros de manera eficiente.

---

## 🏗️ Arquitectura del proyecto
El proyecto implementa una **arquitectura por capas**, separando las responsabilidades de manera clara:

- **Capa de presentación:** formularios o vistas que permiten la interacción del usuario con la aplicación.  
- **Capa de lógica de negocio:** contiene las reglas y validaciones necesarias para las operaciones del sistema.  
- **Capa de acceso a datos:** gestiona la conexión con la base de datos y las operaciones CRUD (Create, Read, Update, Delete).

Esta estructura asegura un código mantenible, escalable y con bajo acoplamiento.

---

## 🧩 Libraries y paquetes NuGet utilizados
Los principales paquetes utilizados fueron:

- **System.Data.SqlClient:** para la conexión con la base de datos SQL Server.  
- **EntityFrameworkCore (si aplica):** ORM para la gestión de entidades.  
- **Microsoft.Extensions.Configuration:** manejo de configuraciones externas (appsettings.json).  
- **Newtonsoft.Json:** serialización y deserialización de objetos (si aplica).  

> Dependiendo del tipo de proyecto, pueden agregarse otros paquetes específicos.

---

## ⚙️ Funcionalidades principales

| Funcionalidad | Descripción |
|----------------|-------------|
| 🧾 Listado de clientes | Muestra toda la información registrada y los teléfonos asociados. |
| 🔍 Ver detalle | Permite consultar los datos específicos de un cliente y sus números telefónicos. |
| ➕ Registrar cliente | Crea nuevos clientes y asocia múltiples números telefónicos. |
| ✏️ Modificar cliente | Edita la información existente, agrega o elimina números de teléfono. |
| ❌ Eliminar cliente | Borra un cliente y todos los teléfonos asociados a su registro. |

---

## 🧠 Principios SOLID aplicados
El desarrollo siguió los principios de **SOLID** para asegurar un código limpio y escalable:

- **S (Single Responsibility):** cada clase tiene una única responsabilidad.  
- **O (Open/Closed):** el sistema está abierto a extensiones pero cerrado a modificaciones directas.  
- **L (Liskov Substitution):** las clases derivadas pueden sustituir a las clases base sin alterar el funcionamiento.  
- **I (Interface Segregation):** se implementaron interfaces específicas para evitar dependencias innecesarias.  
- **D (Dependency Inversion):** la lógica depende de abstracciones, no de implementaciones concretas.

---

## 🧱 Patrones de diseño utilizados
- **Repository Pattern:** para centralizar las operaciones de acceso a datos.  
- **MVC o n-capas:** separación clara entre la vista, la lógica y los datos.  
- **Dependency Injection:** para mejorar la modularidad y testeo.  

---

## 💡 Consideraciones finales
- El proyecto sigue las convenciones de **naming, coding y style** establecidas en clase.  
- Se validó la correcta **indentación** y **legibilidad** del código.  
- Se realizaron pruebas funcionales para garantizar el cumplimiento de los requerimientos.  

---

## 🧾 Evaluación
El proyecto cumple con los criterios establecidos en la rúbrica de la **Práctica Programada 1**, incluyendo:
- Funcionalidad completa del sistema.  
- Arquitectura en capas.  
- Aplicación de principios SOLID.  
- Uso adecuado de librerías y patrones de diseño.  

---


© 2025 Universidad Fidélitas – SC-701 Programación Avanzada en Web
