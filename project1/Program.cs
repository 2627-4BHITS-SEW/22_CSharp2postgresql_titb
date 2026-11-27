using Npgsql;

var connString = "Host=localhost:5432;Username=beatriz;Password=Beatriz;Database=postgres";

var dataSourceBuilder = new NpgsqlDataSourceBuilder(connString);
var dataSource = dataSourceBuilder.Build();

var conn = await dataSource.OpenConnectionAsync();

// Insert some data
// await using (var cmd = new NpgsqlCommand("INSERT INTO data (some_field) VALUES (@p)", conn))
// {
//     cmd.Parameters.AddWithValue("p", "Hello world");
//     await cmd.ExecuteNonQueryAsync();
// }

// Retrieve all rows
await using (var cmd = new NpgsqlCommand("SELECT * FROM person", conn))
await using (var reader = await cmd.ExecuteReaderAsync())
{
    while (await reader.ReadAsync())
        Console.WriteLine(reader.GetString(0));
}

//docker run --hostname=6413583c2d49 --env=POSTGRES_PASSWORD=Beatriz --env=POSTGRES_USER=beatriz --env=PATH=/usr/local/sbin:/usr/local/bin:/usr/sbin:/usr/bin:/sbin:/bin:/usr/lib/postgresql/19/bin --env=GOSU_VERSION=1.20 --env=LANG=en_US.utf8 --env=PG_MAJOR=19 --env=PG_VERSION=19.0-1.pgdg13+1 --env=PGDATA=/var/lib/postgresql/19/docker --volume=/var/lib/postgresql --network=bridge -p 5432:5432 --restart=no --runtime=runc -d postgres:latest