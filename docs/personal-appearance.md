# Apariencia personal

DholeAuth conserva la biblioteca, el tema activo y los fondos privados. DholeWeb usa el perfil de la identidad efectiva y las variables de Liquid Crystal. El evento de perfil existente invalida la vista en las sesiones abiertas y la lectura REST recupera el estado tras una reconexión.

## API

Las rutas usan el prefijo `/api/auth/profile/me` y los permisos actuales de consulta, edición de preferencias e imágenes.

| Método y ruta | Operación |
| --- | --- |
| `GET /` | Perfil, apariencia efectiva, revisión y biblioteca |
| `GET /themes`, `GET /themes/{id}` | Consultar la biblioteca o un tema |
| `POST /themes`, `PUT /themes/{id}` | Crear o editar con nombre, `theme`, `background`, versión y activación opcional |
| `POST /themes/{id}/duplicate` | Duplicar y reutilizar el fondo |
| `DELETE /themes/{id}?version=N` | Eliminar. Si era el activo, se selecciona el tema actualizado más recientemente o se aplican los valores de Dhole |
| `PUT /themes/{id}/active`, `DELETE /themes/active` | Elegir un tema o restaurar Dhole |
| `POST /themes/migrate` | Importar los valores pendientes atribuibles al propietario |
| `GET /images/appearance/{id}` | Leer un fondo autorizado. `?thumbnail=true` solicita la miniatura |

Para subir imágenes, creación y edición aceptan un formulario multipart con el JSON en `theme`, la imagen JPG, PNG o WEBP de hasta 25 MB en `image` y una miniatura opcional en `thumbnail`. Edición y eliminación devuelven `409` ante una versión obsoleta.

## Identidad y datos

Las consultas y escrituras toman el usuario del token. Durante la impersonación, las consultas se limitan a la apariencia y al tema activo de la identidad efectiva. Todas las escrituras del perfil se rechazan. Las referencias de imagen se comprueban dentro de la cuenta, y las imágenes sin referencias se limpian dentro de la misma transacción. La exportación JSON v1 incluye una copia de la imagen solo cuando se solicita expresamente y omite referencias internas.

La migración aditiva `20261231220000_AddPersonalAppearanceThemes` inicializa «Mi apariencia actual» con los datos de Auth. El cliente recupera preferencias pendientes de la cuenta y el servidor completa campos que faltan en el tema original. Los datos de navegador sin propietario se importan manualmente como borrador. La migración conserva los datos de perfil existentes.

Para staging, desplegar Auth y verificar la migración antes de actualizar Web. Un rollback de binarios conserva las tablas de temas y sus datos.
