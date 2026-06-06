Enlace del repositorio GitHub:
https://github.com/0995655988Paul/gestor-colas-microservicios

Descripción del proyecto entregado:

Se desarrolló un sistema distribuido basado en una arquitectura de microservicios para un Gestor de Colas Productor y Consumidor de Mensajería. El objetivo principal del proyecto fue mejorar la implementación inicial del productor y consumidor, separando responsabilidades, aplicando modularidad, comunicación asíncrona y despliegue independiente mediante contenedores.

El sistema implementado representa un escenario tipo SOC, Security Operations Center, donde se generan, procesan y almacenan alertas de seguridad. Para ello, se construyeron dos microservicios principales y un servicio de mensajería. El primer microservicio corresponde al Productor API, encargado de recibir alertas mediante una petición HTTP y enviarlas a una cola de RabbitMQ. El segundo microservicio corresponde al SOC Consumidor API, encargado de consumir los mensajes desde la cola, almacenarlos en una base de datos SQLite y exponer una API REST para consultar las alertas procesadas.

La comunicación entre el productor y el consumidor se realiza mediante RabbitMQ, lo que permite garantizar una comunicación asíncrona y desacoplada. Esto significa que el productor no necesita depender directamente del consumidor para funcionar, ya que los mensajes se almacenan en la cola hasta que el consumidor pueda procesarlos. Este enfoque permite mayor flexibilidad, tolerancia a fallos y una mejor organización del sistema distribuido.

El proyecto fue desarrollado en C# utilizando .NET y ASP.NET Core Minimal API. Para el almacenamiento propio del consumidor se utilizó SQLite, permitiendo guardar las alertas consumidas de forma persistente. Además, se utilizó Docker para contenerizar cada servicio y Docker Compose para levantar toda la arquitectura con un solo comando.

El repositorio contiene la siguiente estructura:

- Microservicio Productor API.
- Microservicio SOC Consumidor API.
- Servicio RabbitMQ configurado mediante Docker Compose.
- Dockerfile independiente para cada microservicio.
- Archivo docker-compose.yml para levantar todo el sistema.
- README.md profesional con explicación detallada del proyecto.
- Código organizado en carpetas Models, Config y Services.
- Implementación de interfaces, servicios y repositorios para mejorar la modularidad.

El Productor API expone un endpoint que permite enviar alertas de seguridad hacia RabbitMQ. Cada alerta contiene información como tipo, mensaje, nivel de criticidad y fecha de generación. Al recibir la alerta, el productor la serializa en formato JSON y la publica en la cola llamada alertas_seguridad.

El SOC Consumidor API funciona como un servicio en segundo plano que escucha la cola de RabbitMQ. Cuando recibe una alerta, la deserializa, la almacena en SQLite y permite consultarla posteriormente mediante una API REST. Este microservicio expone un endpoint para obtener todas las alertas consumidas y almacenadas.

Para ejecutar el proyecto, se debe abrir Docker Desktop y luego ejecutar el siguiente comando desde la carpeta principal del proyecto:

docker compose up --build

Este comando levanta automáticamente los tres servicios necesarios:

1. RabbitMQ, disponible en http://localhost:15672
2. Productor API, disponible en http://localhost:8000
3. SOC Consumidor API, disponible en http://localhost:8001

Las credenciales para acceder a RabbitMQ Management son:

Usuario: guest
Contraseña: guest

Para verificar el funcionamiento del Productor API se utiliza:

curl http://localhost:8000/

Para verificar el funcionamiento del SOC Consumidor API se utiliza:

curl http://localhost:8001/

Para enviar una alerta al productor se utiliza:

curl -X POST http://localhost:8000/alertas \
-H "Content-Type: application/json" \
-d '{
  "tipo": "Acceso no autorizado",
  "mensaje": "Se detectó un intento de acceso sospechoso al sistema",
  "nivel": "Alto"
}'

Para consultar las alertas consumidas y almacenadas se utiliza:

curl http://localhost:8001/alertas

El proyecto cumple con los requisitos solicitados en la actividad porque cada componente se encuentra separado como microservicio, la comunicación entre productor y consumidor es asíncrona mediante RabbitMQ, el consumidor cuenta con almacenamiento propio usando SQLite y se expone una API REST para consultar los mensajes consumidos por el SOC.

Además, se corrigió la falta de modularidad observada en la entrega anterior. En esta versión, el código ya no se encuentra concentrado en una sola clase principal, sino que fue organizado en carpetas y clases con responsabilidades específicas. Se separaron los modelos, la configuración, los servicios de publicación, los servicios de consumo y el repositorio de almacenamiento. También se aplicaron principios de Programación Orientada a Objetos mediante el uso de clases, interfaces, servicios y repositorios.

En conclusión, el entregable presenta una solución funcional, modular y profesional, alineada con los conceptos de arquitectura distribuida vistos en la materia. El sistema demuestra el uso de microservicios, comunicación asíncrona, almacenamiento propio, APIs REST, Docker, RabbitMQ y buenas prácticas básicas de diseño de software.
