# HomeVideoPlayer

## Run locally with hot reload

Requirements: Docker Engine and Compose plugin 2.24 or later.

1. Copy `.env.example` to `.env`. Set `APP_UID` and `APP_GID` to the host user and group that own the data directories (`id -u` and `id -g` on macOS/Linux).
2. Create the directories configured in `.env`, for example:

   ```sh
   mkdir -p data/{database,input,library,backup,quarantine}
   ```

3. Start the development services:

   ```sh
   docker compose -f compose.yaml -f compose.dev.yaml up --build
   ```

Open the UI at <http://localhost:5173>. The API listens on <http://localhost:5100>; its OpenAPI and Scalar pages are available in Development. UI and API source changes are watched and reloaded.

Stop the services with `Ctrl+C`, or run `docker compose -f compose.yaml -f compose.dev.yaml down`. Database and media files remain in the configured host directories.

## Deploy with Docker Compose

On the server, install Docker Engine and the Compose plugin, copy the repository, and configure `.env` with the server's data paths and the UID/GID that can access those paths. Create the directories before starting the services. For example:

```sh
mkdir -p data/{database,input,library,backup,quarantine}
docker compose up --build -d
```

The UI is served on port `APP_PORT` (8080 by default), and `/api` requests are reverse-proxied to the API. Put new supported source videos in the configured input directory; ingestion processes `.MTS` files, creates backups, stores the library and thumbnails, and moves failed files to quarantine. Keep the database and media directories backed up.

To follow service logs, use `docker compose logs -f`. To stop the deployment, use `docker compose down`; this keeps the host-mounted database and media data. Do not remove the configured host directories when updating images.

The default database location is `./data/database/videos.db`. To keep an existing local catalog, close the current app, back up its `videos.db`, and place it in the configured database directory before starting the container for the first time. Point the library, backup, and other media variables at the corresponding existing directories so stored relative media paths continue to resolve.

## Configuration

Copy `.env.example` to `.env` and adjust the following:

| Variable | Purpose | Default |
| --- | --- | --- |
| `APP_UID`, `APP_GID` | User/group used by the API to access mounted data | `1000` |
| `APP_PORT` | Host port for the production UI | `8080` |
| `API_PORT` | Host port for the API in local development | `5100` |
| `DEV_UI_PORT` | Host port for the Vite UI in local development | `5173` |
| `DATABASE_DIR` | Host directory containing the SQLite database file | `./data/database` |
| `VIDEO_INPUT_DIR` | Host directory watched for incoming videos | `./data/input` |
| `VIDEO_LIBRARY_DIR` | Host directory for videos and thumbnails | `./data/library` |
| `VIDEO_BACKUP_DIR` | Host directory for original-video backups | `./data/backup` |
| `VIDEO_QUARANTINE_DIR` | Host directory for failed videos | `./data/quarantine` |

The API container runs as the configured UID/GID, so ensure it has read/write access to the database and media directories. Database migrations are applied automatically when the API starts. The API image includes FFmpeg and ExifTool, which are required by video ingestion.
