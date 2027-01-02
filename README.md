# exam-trainer

Aplicación de escritorio para preparar exámenes a partir de tus propios apuntes. Crea exámenes y
tarjetas, los corrige y responde dudas con Claude Code, que se ejecuta con la cuenta de quien la usa.

Un solo programa: servidor en C# (.NET 10) con la web de React dentro.

## Cómo está organizado

| Carpeta             | Qué es                                                        |
| ------------------- | ------------------------------------------------------------- |
| `apps/web`          | La pantalla: React y Vite                                     |
| `apps/server`       | El programa en C# que se instala, con la web dentro           |
| `apps/server-tests` | Las pruebas del servidor                                      |
| `packages/contract` | Los datos que la web recibe del servidor, comprobados con Zod |
| `packages/scripts`  | Crear y firmar versiones                                      |

pnpm une la web y los paquetes. El servidor es de .NET y sus dependencias van en
`apps/server/exam-trainer.csproj`.

## Qué no está aquí

Los apuntes, los exámenes, las tarjetas y los registros viven en `study-data/`, que git ignora. La
clave que firma las versiones está en `~/.config/exam-trainer/` y nunca entra en el repositorio.

## Desarrollo

Hace falta pnpm, el SDK de .NET de `global.json` en `.tools/dotnet` y
[Obscura](https://github.com/h4ckf0r0day/obscura) en `.tools/obscura`.

```sh
pnpm install
pnpm server   # servidor en 127.0.0.1:5318
pnpm dev      # web en 127.0.0.1:5317
pnpm check    # formato, lint, tipos, pruebas y fallow
```

Cada asignatura es una carpeta de `study-data/notes/` con los apuntes en `.txt`, un `plan.md` y un
`topics.json` con los temas. Si hay fotos para señalar zonas, `sketches.json` lleva la solución y el
margen de error de cada una. Si hay esquemas con casillas, `diagrams.json` lleva su sitio y su nombre.
Los estados de la aplicación están dibujados en `docs/states/`.

`pnpm material` comprime esas carpetas en `dist/apuntes.zip`. En la aplicación se añade desde «Más»,
«Apuntes y soluciones»: sustituye los archivos con el mismo nombre y no borra ninguno.

## Publicar una versión

Con la versión nueva en `package.json`, y el commit ya subido:

```sh
pnpm release         # compila para Windows, comprime y firma en dist/signed/
pnpm publish:github  # crea la versión en GitHub Releases con esos archivos
```

La aplicación busca la última versión en GitHub y solo instala las firmadas con la clave que
corresponde a `apps/server/modules/updates/domain/release.cs`. Si haces tu propia copia, cambia esa clave pública y la
dirección de `apps/server/modules/core/app-settings.cs`.

## Componentes de otros

`apps/web/src/components/arc/` es de [Arc UI](https://uiarc.dev), con licencia MIT.

## Licencia

[MIT](LICENSE). Proyecto independiente, sin relación con Anthropic. Cada persona usa su propia cuenta
de Claude y acepta sus condiciones.
