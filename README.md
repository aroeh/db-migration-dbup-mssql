# Overview
This is a quick start repository for working with the DbUp Migration Tool and MSSQL.


# Getting Started
1. Add the following configuration settings to your application.  Use a secure vault or secrets.
```json
"SqlOptions": {
  "ConnectionString": "YourConnectionString"
}
```

2. Add an env file for containerized databases
- Create a new file in the same directory as the `compose.yaml` file and name it `dev.env`
- Add the following content to the `dev.env` file
```
ACCEPT_EULA=Y
MSSQL_SA_PASSWORD=YourStrong@Passw0rd
MSSQL_USER=sa
MSSQL_PID=Developer
```

3. Start the SQL Container.

```
docker compose --env-file dev.env up -d
```

4. Connect to the SQL Server and verify the database does not exist

5. Run the migration
- Run using your preferred IDE or using the command line

```
dotnet run --launch-profile dev
```

6. Check the SQL Server to verify the following
- DB named `RestuarantRecords` exists
- DB `RestuarantRecords` has 2 tables
    - `Restuarant`
    - `SchemaVersions`


# References
- [DbUp](https://dbup.readthedocs.io/en/latest/)
- [DbUp Github](https://github.com/dbup/dbup)