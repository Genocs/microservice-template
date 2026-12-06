# Working with Docker-Compose

There are some prerequisites for using the included docker-compose.yml files:

1. Make sure you have docker installed (on windows install docker desktop)
2. Create and install an https certificate:

    ```bash
    dotnet dev-certs https -ep $env:USERPROFILE\.aspnet\https\cert.pfx -p <<your_password>>
    ```

3. It's possible that the above step gives you an `A valid HTTPS certificate is already present` error.
   In that case you will have to run the following command, and then  `Re-Run Step 2`

    ```bash
     dotnet dev-certs https --clean
    ```

4. Trust the certificate

    ```bash
     dotnet dev-certs https --trust
    ```


## Docker-Compose Commands

Genocs Microservice .NET WebAPI Template includes 3 Docker-Compose Files!
- WebAPI + MSSQL (default)
- WebAPI + PostgreSQL
- WebAPI + MYSQL

1) WebAPI + MSSQL (default)
```bash
docker-compose -f docker-compose-infrastructure.mssql.yml up -d
docker-compose -f docker-compose-infrastructure.mssql.yml down
```

2) WebAPI + PostgreSQL
```bash
docker-compose -f docker-compose-infrastructure.postgresql.yml up -d
docker-compose -f docker-compose-infrastructure.postgresql.yml down
```

3) WebAPI + MYSQL
```bash
docker-compose -f docker-compose-infrastructure.mysql.yml up -d
docker-compose -f docker-compose-infrastructure.mysql.yml down
```

Your API should be available at `https://localhost:5101/swagger` and `http://localhost:5100/swagger`

## Specifications

Let's first examine the Environment Variables passed into the dotnet-webapi container.

- ASPNETCORE_ENVIRONMENT : Custom Environment Name.
- ASPNETCORE_URLS : Enter in the Port list.
- ASPNETCORE_HTTPS_PORT : Custom SSL Port.
- DatabaseSettings__ConnectionString : Valid Connection String.
- HangfireSettings__Storage__ConnectionString : Valid Connection String.
- DatabaseSettings__DBProvider : This will the database engine.
- HangfireSettings__Storage__StorageProvider : This will the database engine.

Each of the docker-compose will have the same exact variables with values suited to the context.

Note that the default Docker Image that will be pulled is `genocs/dotnet-webapi:latest`. This is my public Image Repository.