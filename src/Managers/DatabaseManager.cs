using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using MySqlConnector;
using SharpAdmin.Interfaces;
using SharpAdmin.Models.Configuration;

namespace SharpAdmin.Managers;

public class DatabaseManager : IManager
{
    // private readonly DbConfiguration _dbConfig;
    private readonly ILogger<DatabaseManager> _logger;
    private readonly string _connectionString;

    public DatabaseManager(DbConfiguration dbConfig, ILogger<DatabaseManager> logger)
    {
        // _dbConfig = dbConfig;
        _logger = logger;

        // Good defaults. Pooling on, 100 max connections, SSL/TLS preferred.
        // Change as required.
        var connectionStringBuilder = new MySqlConnectionStringBuilder
        {
            Server = dbConfig.Host,
            Port = (uint)dbConfig.Port,
            UserID = dbConfig.Username,
            Password = dbConfig.Password,
            Database = dbConfig.Name,
        };

        _connectionString = connectionStringBuilder.ConnectionString;
    }

    public MySqlConnection CreateConnection()
    {
        var conn = new MySqlConnection(_connectionString);
        return conn;
    }

    public string GetConnectionString()
    {
        return _connectionString;
    }

    public async Task CreateAllTablesAsync()
    {
        await using MySqlConnection connection = CreateConnection();
        try
        {
            await connection.OpenAsync();
            _logger.LogInformation("Database connection established for table creation.");

            const string createPunishmentsTableSql = """
                CREATE TABLE IF NOT EXISTS Punishments (
                    ID INT AUTO_INCREMENT PRIMARY KEY,
                    Type ENUM('BAN', 'MUTE', 'GAG', 'SILENCE', 'KICK', 'WARN') NOT NULL,
                    IssuerSteamID BIGINT UNSIGNED NOT NULL,
                    IssuerName VARCHAR(32) NOT NULL,
                    TargetSteamID BIGINT UNSIGNED NOT NULL,
                    TargetName VARCHAR(32) NOT NULL,
                    Reason TEXT NULL,
                    IssuedDate DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                    ExpiryDate DATETIME NULL,
                    LastModificationDate TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
                    IsActive BOOLEAN NOT NULL DEFAULT TRUE,

                    INDEX idx_target_steamid (TargetSteamID),
                    INDEX idx_active_actions (TargetSteamID, IsActive, Type)
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
                """;

            const string createPunishmentHistoryTableSql = """
                CREATE TABLE IF NOT EXISTS PunishmentHistory (
                    HistoryID INT AUTO_INCREMENT PRIMARY KEY,
                    PunishmentID INT NOT NULL,
                    AdminSteamID BIGINT UNSIGNED NOT NULL,
                    AdminName VARCHAR(32) NOT NULL,
                    ActionType ENUM('CREATE', 'EDIT_EXPIRY', 'EDIT_REASON', 'REMOVE', 'RESCIND', 'EXPIRE') NOT NULL,
                    OldValue TEXT NULL,
                    NewValue TEXT NULL,
                    ChangeReason TEXT NOT NULL,
                    ActionDate DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                    
                    FOREIGN KEY (ActionID) REFERENCES Punishments(ID) ON DELETE CASCADE
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
                """;
            // Use INET_ATON() to store IP addresses as integers for efficiency.
            // https://www.datacamp.com/doc/mysql/mysql-inet-aton
            const string createPlayerLoginsTableSql = """
                CREATE TABLE IF NOT EXISTS PlayerLogins (
                    ID INT AUTO_INCREMENT PRIMARY KEY,
                    SteamID BIGINT UNSIGNED NOT NULL,
                    Username VARCHAR(64) NOT NULL,
                    IpAddress INT UNSIGNED NOT NULL,
                    LoginTime DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                    
                    INDEX idx_steamid_logins (SteamID),
                    INDEX idx_steamid_logins (IpAddress)
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
                """;

            const string createPlayerFlagsTableSql = """
                CREATE TABLE IF NOT EXISTS PlayerFlags(
                    ID INT AUTO_INCREMENT PRIMARY KEY,
                    SteamID BIGINT UNSIGNED NOT NULL,
                    Flag VARCHAR(64) NOT NULL,
                    Server INT UNSIGNED NULL,
                    
                    UNIQUE KEY uq_player_flag (SteamID, Flag)
                );
                """;
            const string createPlayerGroupsTableSql = """
                CREATE TABLE IF NOT EXISTS PlayerGroups(
                    ID INT AUTO_INCREMENT PRIMARY KEY,
                    SteamID BIGINT UNSIGNED NOT NULL,
                    GroupName VARCHAR(64) NOT NULL,
                    Server INT UNSIGNED NULL,
                    
                    UNIQUE KEY uq_player_group (SteamID, GroupName)
                );
                """;

            const string createBlockedIPsTableSql = """
                CREATE TABLE IF NOT EXISTS BlockedIPs (
                    ID INT AUTO_INCREMENT PRIMARY KEY,
                    IPAddress INT UNSIGNED NOT NULL,
                    Reason TEXT NULL,
                    AdminSteamID BIGINT UNSIGNED NOT NULL,
                    BlockDate DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                    
                    UNIQUE KEY uq_ip_address (IPAddress)
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
                """;

            var tablesToCreate = new List<(string sql, string tableName)>
            {
                (createPunishmentsTableSql, "Punishments"),
                (createPunishmentHistoryTableSql, "Punishment History"),
                (createPlayerLoginsTableSql, "Player Logins"),
                (createPlayerFlagsTableSql, "Player Flags"),
                (createPlayerGroupsTableSql, "Player Groups"),
                (createBlockedIPsTableSql, "Blocked IPs"),
            };

            Console.WriteLine("Beginning database schema setup...");

            foreach (var (sql, tableName) in tablesToCreate)
            {
                await using MySqlCommand command = new(sql, connection);
                await command.ExecuteNonQueryAsync();
                Console.WriteLine($"{tableName} table created or verified.");
            }
        }
        catch (MySqlException ex)
        {
            _logger.LogError(ex, "MySQL error during table creation.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating tables in the database.");
        }
        finally
        {
            await connection.CloseAsync();
        }
    }

    public Task MigrateTables()
    {
        throw new NotImplementedException();
    }

    public bool Init()
    {
        _ = CreateAllTablesAsync();

        return true;
    }

    public void Shutdown()
    {
        throw new NotImplementedException();
    }
}
