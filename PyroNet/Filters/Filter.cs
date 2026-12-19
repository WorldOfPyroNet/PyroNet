using System.Text.RegularExpressions;
using PyroNet.TL;

namespace PyroNet.Filters;

/// <summary>
/// Pyrogram-style composable message filters with &amp;, |, and ! operators.
/// </summary>
public abstract class Filter
{
    public abstract bool Matches(Message message);

    public static Filter operator &(Filter left, Filter right) => new AndFilter(left, right);
    public static Filter operator |(Filter left, Filter right) => new OrFilter(left, right);
    public static Filter operator !(Filter filter) => new NotFilter(filter);

    public static Filter All { get; } = new PredicateFilter(_ => true);
    public static Filter Private { get; } = new PredicateFilter(m => m.Chat.Type is ChatType.Private or ChatType.Bot);
    public static Filter Group { get; } = new PredicateFilter(m => m.Chat.Type is ChatType.Group or ChatType.Supergroup);
    public static Filter Channel { get; } = new PredicateFilter(m => m.Chat.Type == ChatType.Channel);
    public static Filter Text { get; } = new PredicateFilter(m => !string.IsNullOrEmpty(m.Text));
    public static Filter Media { get; } = new PredicateFilter(m => m.HasMedia);
    public static Filter Outgoing { get; } = new PredicateFilter(m => m.IsOutgoing);
    public static Filter Incoming { get; } = new PredicateFilter(m => !m.IsOutgoing);
    public static Filter Reply { get; } = new PredicateFilter(m => m.ReplyToMessageId.HasValue);

    public static Filter Command(string command, char prefix = '/')
        => Command([command], prefix);

    public static Filter Command(IEnumerable<string> commands, char prefix = '/')
    {
        var set = new HashSet<string>(commands, StringComparer.OrdinalIgnoreCase);
        return new PredicateFilter(m =>
        {
            if (string.IsNullOrWhiteSpace(m.Text) || m.Text[0] != prefix) return false;
            var spaceIdx = m.Text.IndexOf(' ');
            var token = (spaceIdx > 0 ? m.Text[1..spaceIdx] : m.Text[1..]).Split('@')[0];
            return set.Contains(token);
        });
    }

    public static Filter Regex(string pattern, RegexOptions options = RegexOptions.None)
    {
        var regex = new Regex(pattern, options | RegexOptions.Compiled);
        return new PredicateFilter(m => !string.IsNullOrEmpty(m.Text) && regex.IsMatch(m.Text));
    }

    public static Filter User(params long[] userIds)
    {
        var set = new HashSet<long>(userIds);
        return new PredicateFilter(m => m.FromUser is not null && set.Contains(m.FromUser.Id));
    }

    public static Filter Chat(params long[] chatIds)
    {
        var set = new HashSet<long>(chatIds);
        return new PredicateFilter(m => set.Contains(m.Chat.Id));
    }

    public static Filter Custom(Func<Message, bool> predicate) => new PredicateFilter(predicate);

    private sealed class PredicateFilter(Func<Message, bool> predicate) : Filter
    {
        public override bool Matches(Message message) => predicate(message);
    }

    private sealed class AndFilter(Filter left, Filter right) : Filter
    {
        public override bool Matches(Message message) => left.Matches(message) && right.Matches(message);
    }

    private sealed class OrFilter(Filter left, Filter right) : Filter
    {
        public override bool Matches(Message message) => left.Matches(message) || right.Matches(message);
    }

    private sealed class NotFilter(Filter inner) : Filter
    {
        public override bool Matches(Message message) => !inner.Matches(message);
    }
}
