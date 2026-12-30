using Customer.Domain;
using Npgsql;

namespace Customer.Infrastructure;

public sealed class CustomerStore(NpgsqlDataSource dataSource) : ICustomerRepository
{
    public async Task InitializeAsync(CancellationToken cancellationToken)
    {
        await using var command = dataSource.CreateCommand("""
            CREATE TABLE IF NOT EXISTS customers (
              identity_user_id text PRIMARY KEY,
              full_name varchar(120) NOT NULL DEFAULT '',
              phone varchar(32),
              gender varchar(16),
              date_of_birth date,
              notifications_enabled boolean NOT NULL DEFAULT true,
              created_at timestamptz NOT NULL DEFAULT now(),
              updated_at timestamptz NOT NULL DEFAULT now(),
              CONSTRAINT ck_customers_gender CHECK (gender IS NULL OR gender IN ('male','female','other'))
            );
            CREATE TABLE IF NOT EXISTS customer_addresses (
              id uuid PRIMARY KEY,
              identity_user_id text NOT NULL REFERENCES customers(identity_user_id) ON DELETE CASCADE,
              label varchar(40) NOT NULL,
              recipient_name varchar(120) NOT NULL,
              phone varchar(32) NOT NULL,
              street varchar(240) NOT NULL,
              city varchar(120) NOT NULL,
              province varchar(120),
              is_default boolean NOT NULL DEFAULT false,
              created_at timestamptz NOT NULL DEFAULT now(),
              updated_at timestamptz NOT NULL DEFAULT now()
            );
            CREATE INDEX IF NOT EXISTS ix_customer_addresses_identity_user_id
              ON customer_addresses(identity_user_id);
            CREATE UNIQUE INDEX IF NOT EXISTS ux_customer_addresses_one_default
              ON customer_addresses(identity_user_id) WHERE is_default;
            """);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<CustomerProfile> GetProfileAsync(string identityUserId, string? initialName, CancellationToken cancellationToken)
    {
        await using (var insert = dataSource.CreateCommand("""
            INSERT INTO customers(identity_user_id, full_name) VALUES (@user_id, @name)
            ON CONFLICT(identity_user_id) DO NOTHING;
            """))
        {
            insert.Parameters.AddWithValue("user_id", identityUserId);
            insert.Parameters.AddWithValue("name", string.IsNullOrWhiteSpace(initialName) ? "" : initialName.Trim());
            await insert.ExecuteNonQueryAsync(cancellationToken);
        }
        await using var command = dataSource.CreateCommand("""
            SELECT identity_user_id, full_name, phone, gender, date_of_birth, notifications_enabled, created_at, updated_at
            FROM customers WHERE identity_user_id=@user_id;
            """);
        command.Parameters.AddWithValue("user_id", identityUserId);
        command.Parameters.AddWithValue("name", string.IsNullOrWhiteSpace(initialName) ? "" : initialName.Trim());
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken)) throw new InvalidOperationException("Customer profile could not be created.");
        return ReadProfile(reader);
    }

    public async Task<CustomerProfile> UpdateProfileAsync(string identityUserId, string? initialName,
        CustomerProfileData request, CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("""
            INSERT INTO customers(identity_user_id, full_name) VALUES (@user_id, @initial_name)
            ON CONFLICT(identity_user_id) DO NOTHING;
            UPDATE customers SET full_name=@name, phone=@phone, gender=@gender, date_of_birth=@dob, updated_at=now()
            WHERE identity_user_id=@user_id;
            """, connection);
        AddProfileParameters(command, identityUserId, initialName, request);
        await command.ExecuteNonQueryAsync(cancellationToken);
        return await GetProfileAsync(identityUserId, initialName, cancellationToken);
    }

    public async Task<IReadOnlyList<CustomerAddress>> ListAddressesAsync(string identityUserId, CancellationToken cancellationToken)
    {
        await using var command = dataSource.CreateCommand("""
            SELECT id, label, recipient_name, phone, street, city, province, is_default, created_at, updated_at
            FROM customer_addresses WHERE identity_user_id=@user_id ORDER BY is_default DESC, created_at, id;
            """);
        command.Parameters.AddWithValue("user_id", identityUserId);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var addresses = new List<CustomerAddress>();
        while (await reader.ReadAsync(cancellationToken)) addresses.Add(ReadAddress(reader));
        return addresses;
    }

    public async Task<CustomerAddress?> SaveAddressAsync(string identityUserId, string? initialName,
        Guid? id, CustomerAddressData request, CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(System.Data.IsolationLevel.Serializable, cancellationToken);
        await EnsureCustomerAsync(connection, transaction, identityUserId, initialName, cancellationToken);
        if (request.IsDefault)
            await ClearDefaultAsync(connection, transaction, identityUserId, cancellationToken);

        var addressId = id ?? Guid.NewGuid();
        await using var command = new NpgsqlCommand(id is null ? """
            INSERT INTO customer_addresses(id, identity_user_id, label, recipient_name, phone, street, city, province, is_default)
            VALUES (@id,@user_id,@label,@recipient,@phone,@street,@city,@province,
              @is_default OR NOT EXISTS (SELECT 1 FROM customer_addresses WHERE identity_user_id=@user_id));
            """ : """
            UPDATE customer_addresses SET label=@label, recipient_name=@recipient, phone=@phone, street=@street,
              city=@city, province=@province,
              is_default=(@is_default OR (is_default AND NOT @make_default)), updated_at=now()
            WHERE id=@id AND identity_user_id=@user_id;
            """, connection, transaction);
        AddAddressParameters(command, addressId, identityUserId, request);
        command.Parameters.AddWithValue("make_default", request.IsDefault);
        var changed = await command.ExecuteNonQueryAsync(cancellationToken);
        if (changed == 0 && id is not null) return null;
        await using var read = new NpgsqlCommand("""
            SELECT id, label, recipient_name, phone, street, city, province, is_default, created_at, updated_at
            FROM customer_addresses WHERE id=@id AND identity_user_id=@user_id;
            """, connection, transaction);
        read.Parameters.AddWithValue("id", addressId);
        read.Parameters.AddWithValue("user_id", identityUserId);
        await using var reader = await read.ExecuteReaderAsync(cancellationToken);
        await reader.ReadAsync(cancellationToken);
        var result = ReadAddress(reader);
        await reader.DisposeAsync();
        await transaction.CommitAsync(cancellationToken);
        return result;
    }

    public async Task<bool> SetDefaultAddressAsync(string identityUserId, Guid id, CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(System.Data.IsolationLevel.Serializable, cancellationToken);
        await ClearDefaultAsync(connection, transaction, identityUserId, cancellationToken);
        await using var command = new NpgsqlCommand("""
            UPDATE customer_addresses SET is_default=true, updated_at=now()
            WHERE identity_user_id=@user_id AND id=@id;
            """, connection, transaction);
        command.Parameters.AddWithValue("user_id", identityUserId);
        command.Parameters.AddWithValue("id", id);
        var changed = await command.ExecuteNonQueryAsync(cancellationToken) > 0;
        if (changed) await transaction.CommitAsync(cancellationToken);
        return changed;
    }

    public async Task<bool> DeleteAddressAsync(string identityUserId, Guid id, CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("""
            DELETE FROM customer_addresses WHERE identity_user_id=@user_id AND id=@id RETURNING is_default;
            """, connection, transaction);
        command.Parameters.AddWithValue("user_id", identityUserId);
        command.Parameters.AddWithValue("id", id);
        var wasDefault = await command.ExecuteScalarAsync(cancellationToken);
        if (wasDefault is null) return false;
        if (wasDefault is true)
        {
            await using var replacement = new NpgsqlCommand("""
                UPDATE customer_addresses SET is_default=true, updated_at=now()
                WHERE id=(SELECT id FROM customer_addresses WHERE identity_user_id=@user_id ORDER BY created_at, id LIMIT 1);
                """, connection, transaction);
            replacement.Parameters.AddWithValue("user_id", identityUserId);
            await replacement.ExecuteNonQueryAsync(cancellationToken);
        }
        await transaction.CommitAsync(cancellationToken);
        return true;
    }

    public async Task<CustomerNotificationSettings> GetNotificationSettingsAsync(string identityUserId,
        string? initialName, CancellationToken cancellationToken)
    {
        var profile = await GetProfileAsync(identityUserId, initialName, cancellationToken);
        return new CustomerNotificationSettings(profile.NotificationsEnabled);
    }

    public async Task<CustomerNotificationSettings> UpdateNotificationSettingsAsync(string identityUserId,
        string? initialName, bool enabled, CancellationToken cancellationToken)
    {
        await using var command = dataSource.CreateCommand("""
            INSERT INTO customers(identity_user_id, full_name) VALUES (@user_id,@name)
            ON CONFLICT(identity_user_id) DO NOTHING;
            UPDATE customers SET notifications_enabled=@enabled, updated_at=now() WHERE identity_user_id=@user_id;
            """);
        command.Parameters.AddWithValue("user_id", identityUserId);
        command.Parameters.AddWithValue("name", string.IsNullOrWhiteSpace(initialName) ? "" : initialName.Trim());
        command.Parameters.AddWithValue("enabled", enabled);
        await command.ExecuteNonQueryAsync(cancellationToken);
        return new CustomerNotificationSettings(enabled);
    }

    private static async Task EnsureCustomerAsync(NpgsqlConnection connection, NpgsqlTransaction transaction,
        string identityUserId, string? initialName, CancellationToken cancellationToken)
    {
        await using var command = new NpgsqlCommand("""
            INSERT INTO customers(identity_user_id, full_name) VALUES (@user_id,@name)
            ON CONFLICT(identity_user_id) DO NOTHING;
            """, connection, transaction);
        command.Parameters.AddWithValue("user_id", identityUserId);
        command.Parameters.AddWithValue("name", string.IsNullOrWhiteSpace(initialName) ? "" : initialName.Trim());
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static async Task ClearDefaultAsync(NpgsqlConnection connection, NpgsqlTransaction transaction,
        string identityUserId, CancellationToken cancellationToken)
    {
        await using var command = new NpgsqlCommand(
            "UPDATE customer_addresses SET is_default=false WHERE identity_user_id=@user_id AND is_default", connection, transaction);
        command.Parameters.AddWithValue("user_id", identityUserId);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static void AddProfileParameters(NpgsqlCommand command, string identityUserId,
        string? initialName, CustomerProfileData request)
    {
        command.Parameters.AddWithValue("user_id", identityUserId);
        command.Parameters.AddWithValue("initial_name", string.IsNullOrWhiteSpace(initialName) ? "" : initialName.Trim());
        command.Parameters.AddWithValue("name", request.FullName?.Trim() ?? "");
        command.Parameters.AddWithValue("phone", (object?)EmptyToNull(request.Phone) ?? DBNull.Value);
        command.Parameters.AddWithValue("gender", (object?)EmptyToNull(request.Gender) ?? DBNull.Value);
        command.Parameters.AddWithValue("dob", (object?)request.DateOfBirth ?? DBNull.Value);
    }

    private static void AddAddressParameters(NpgsqlCommand command, Guid id, string identityUserId,
        CustomerAddressData request)
    {
        command.Parameters.AddWithValue("id", id);
        command.Parameters.AddWithValue("user_id", identityUserId);
        command.Parameters.AddWithValue("label", request.Label.Trim());
        command.Parameters.AddWithValue("recipient", request.RecipientName.Trim());
        command.Parameters.AddWithValue("phone", request.Phone.Trim());
        command.Parameters.AddWithValue("street", request.Street.Trim());
        command.Parameters.AddWithValue("city", request.City.Trim());
        command.Parameters.AddWithValue("province", (object?)EmptyToNull(request.Province) ?? DBNull.Value);
        command.Parameters.AddWithValue("is_default", request.IsDefault);
    }

    private static CustomerProfile ReadProfile(NpgsqlDataReader reader) => new(
        reader.GetString(0), reader.GetString(1), reader.IsDBNull(2) ? null : reader.GetString(2),
        reader.IsDBNull(3) ? null : reader.GetString(3), reader.IsDBNull(4) ? null : reader.GetFieldValue<DateOnly>(4),
        reader.GetBoolean(5), reader.GetFieldValue<DateTime>(6), reader.GetFieldValue<DateTime>(7));

    private static CustomerAddress ReadAddress(NpgsqlDataReader reader) => new(
        reader.GetGuid(0), reader.GetString(1), reader.GetString(2), reader.GetString(3), reader.GetString(4),
        reader.GetString(5), reader.IsDBNull(6) ? null : reader.GetString(6), reader.GetBoolean(7),
        reader.GetFieldValue<DateTime>(8), reader.GetFieldValue<DateTime>(9));

    private static string? EmptyToNull(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
