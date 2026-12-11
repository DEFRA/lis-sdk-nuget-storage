// <copyright file="PostgresConnectionType.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Sdk.Storage.Postgres;

/// <summary>
/// Identifies one of the two connection pool types. Also used as the service key for the
/// keyed <see cref="Npgsql.NpgsqlDataSource"/> registrations.
/// </summary>
public enum PostgresConnectionType
{
    /// <summary>
    /// The read-write pool type, connected to the cluster's writer endpoint.
    /// </summary>
    ReadWrite,

    /// <summary>
    /// The read-only pool type, connected to the cluster's reader endpoint.
    /// </summary>
    ReadOnly,
}
