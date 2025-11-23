using System;
using System.Collections.Generic;
using Sharp.Shared.Enums;
using Sharp.Shared.Objects;

namespace SharpAdmin.Services;

public enum QueryType
{
    SingleTarget,
    GroupTarget,
}

public enum QueryResultStatus
{
    /// <summary>
    /// When the query was intended to find a single target and did so successfully
    /// </summary>
    SingleQueryMatched,

    /// <summary>
    /// When the query was intended to find a group of targets and did so successfully
    /// </summary>
    GroupQueryMatched,

    /// <summary>
    /// When the query was intended to find a single target but matched multiple targets
    /// such as multiple people with a name containing the query substring
    /// </summary>
    AmbiguousSingleQueryMatched,

    /// <summary>
    /// When no targets were found matching the query
    /// </summary>
    NoMatches,
}

public record QueryResult
{
    public QueryResultStatus Status { get; init; }
    public IReadOnlyCollection<IGameClient> Matches { get; init; } = [];

    private QueryResult() { }

    public static QueryResult SingleMatch(IGameClient match) =>
        new() { Status = QueryResultStatus.SingleQueryMatched, Matches = [match] };

    public static QueryResult GroupMatch(IReadOnlyCollection<IGameClient> matches) =>
        new() { Status = QueryResultStatus.GroupQueryMatched, Matches = matches };

    public static QueryResult AmbiguousMatch(IReadOnlyCollection<IGameClient> matches) =>
        new() { Status = QueryResultStatus.AmbiguousSingleQueryMatched, Matches = matches };

    public static QueryResult NoMatches() =>
        new() { Status = QueryResultStatus.NoMatches, Matches = [] };
}

public interface ITargetingService
{
    QueryType GetQueryType(string query);
    QueryResult ResolveQuery(IGameClient caller, string query);
    QueryResult ResolveQuery(
        IGameClient caller,
        string query,
        Func<IGameClient, bool> excludeFilter
    );
}

public class TargetingService : ITargetingService
{
    private readonly Dictionary<string, Func<IGameClient, bool>> _groupTargetKeywords = new()
    {
        { "@all", _ => true },
        { "@ct", target => target.GetPlayerController()?.Team == CStrikeTeam.CT },
        { "@t", target => target.GetPlayerController()?.Team == CStrikeTeam.TE },
        { "@spec", target => target.GetPlayerController()?.Team == CStrikeTeam.Spectator },
        { "@dead", target => target.GetPlayerController()?.IsAlive == false },
        { "@alive", target => target.GetPlayerController()?.IsAlive == true },
        { "@bots", caller => caller.IsFakeClient },
    };

    public QueryType GetQueryType(string query)
    {
        throw new NotImplementedException();
    }

    public QueryResult ResolveQuery(IGameClient caller, string query)
    {
        throw new NotImplementedException();
    }

    public QueryResult ResolveQuery(
        IGameClient caller,
        string query,
        Func<IGameClient, bool> excludeFilter
    )
    {
        throw new NotImplementedException();
    }
}
