# Entity
### ¿Qué es una Entity o Entidad?

Una entidad es una **objeto** que representa un concepto de la _capa de Dominio_ de la aplicación. Dicho concepto debe ser único y perdurable en el tiempo.

>Muchos objetos no se definen por sus atributos sino por su continuidad en el tiempo y por su identidad. Eric Evans. Domain Drivern Design.

A nivel práctico significa que una Entidad contiene un identificador único. Ese identificador es una propiedad inmutable que solemos representar en c# con un int, long, guid o string. Es posible tener dos Entidades con diferentes atributos (propiedades en c#), pero si su identificador es el mismo, se trata de la misma Entidad.

Cada aplicación tiene Entidades propias relacionadas con su negocio. Por ejemplo, en un CRM, una Entidad podría ser un Cliente, y en una aplicación de facturas, una Factura.

Una Entidad:
* Tiene identidad única (ID).
* Tiene estado (propiedades).
* Tiene comportamiento (métodos del dominio).
* Sigue siendo la misma aunque cambien sus datos.
* Se distingue de otros objetos aunque tenga los mismos datos.
* Es capaz de ser buscada, almacenada y recuperada. (track, look it, retrieve and store)

#### Cómo reconocer una entidad
* ¿Necesita un ID único? → ✔️ Entidad
* ¿Importa su historial/cambios? → ✔️ Entidad
* ¿Dos iguales siguen siendo diferentes? → ✔️ Entidad