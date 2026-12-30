using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PyroNetApi
{
    private readonly PyroNetClient _client;

    public PyroNetApi(PyroNetClient client)
    {
        _client = client;
        Account = new AccountApi(client);
        Agent = new AgentApi(client);
        Aicompose = new AicomposeApi(client);
        Auth = new AuthApi(client);
        Bots = new BotsApi(client);
        Channels = new ChannelsApi(client);
        Chatlists = new ChatlistsApi(client);
        Communities = new CommunitiesApi(client);
        Contacts = new ContactsApi(client);
        Ephemeral = new EphemeralApi(client);
        Feed = new FeedApi(client);
        Folders = new FoldersApi(client);
        Fragment = new FragmentApi(client);
        Help = new HelpApi(client);
        Langpack = new LangpackApi(client);
        Messages = new MessagesApi(client);
        Payments = new PaymentsApi(client);
        Phone = new PhoneApi(client);
        Photos = new PhotosApi(client);
        Premium = new PremiumApi(client);
        Smsjobs = new SmsjobsApi(client);
        Stats = new StatsApi(client);
        Stickers = new StickersApi(client);
        Stories = new StoriesApi(client);
        Toncenter = new ToncenterApi(client);
        Updates = new UpdatesApi(client);
        Upload = new UploadApi(client);
        Users = new UsersApi(client);
        Wallet = new WalletApi(client);
    }

    public AccountApi Account { get; }
    public AgentApi Agent { get; }
    public AicomposeApi Aicompose { get; }
    public AuthApi Auth { get; }
    public BotsApi Bots { get; }
    public ChannelsApi Channels { get; }
    public ChatlistsApi Chatlists { get; }
    public CommunitiesApi Communities { get; }
    public ContactsApi Contacts { get; }
    public EphemeralApi Ephemeral { get; }
    public FeedApi Feed { get; }
    public FoldersApi Folders { get; }
    public FragmentApi Fragment { get; }
    public HelpApi Help { get; }
    public LangpackApi Langpack { get; }
    public MessagesApi Messages { get; }
    public PaymentsApi Payments { get; }
    public PhoneApi Phone { get; }
    public PhotosApi Photos { get; }
    public PremiumApi Premium { get; }
    public SmsjobsApi Smsjobs { get; }
    public StatsApi Stats { get; }
    public StickersApi Stickers { get; }
    public StoriesApi Stories { get; }
    public ToncenterApi Toncenter { get; }
    public UpdatesApi Updates { get; }
    public UploadApi Upload { get; }
    public UsersApi Users { get; }
    public WalletApi Wallet { get; }
}

public sealed partial class AccountApi
{
    private readonly PyroNetClient _client;
    internal AccountApi(PyroNetClient client) => _client = client;
}

public sealed partial class AgentApi
{
    private readonly PyroNetClient _client;
    internal AgentApi(PyroNetClient client) => _client = client;
}

public sealed partial class AicomposeApi
{
    private readonly PyroNetClient _client;
    internal AicomposeApi(PyroNetClient client) => _client = client;
}

public sealed partial class AuthApi
{
    private readonly PyroNetClient _client;
    internal AuthApi(PyroNetClient client) => _client = client;
}

public sealed partial class BotsApi
{
    private readonly PyroNetClient _client;
    internal BotsApi(PyroNetClient client) => _client = client;
}

public sealed partial class ChannelsApi
{
    private readonly PyroNetClient _client;
    internal ChannelsApi(PyroNetClient client) => _client = client;
}

public sealed partial class ChatlistsApi
{
    private readonly PyroNetClient _client;
    internal ChatlistsApi(PyroNetClient client) => _client = client;
}

public sealed partial class CommunitiesApi
{
    private readonly PyroNetClient _client;
    internal CommunitiesApi(PyroNetClient client) => _client = client;
}

public sealed partial class ContactsApi
{
    private readonly PyroNetClient _client;
    internal ContactsApi(PyroNetClient client) => _client = client;
}

public sealed partial class EphemeralApi
{
    private readonly PyroNetClient _client;
    internal EphemeralApi(PyroNetClient client) => _client = client;
}

public sealed partial class FeedApi
{
    private readonly PyroNetClient _client;
    internal FeedApi(PyroNetClient client) => _client = client;
}

public sealed partial class FoldersApi
{
    private readonly PyroNetClient _client;
    internal FoldersApi(PyroNetClient client) => _client = client;
}

public sealed partial class FragmentApi
{
    private readonly PyroNetClient _client;
    internal FragmentApi(PyroNetClient client) => _client = client;
}

public sealed partial class HelpApi
{
    private readonly PyroNetClient _client;
    internal HelpApi(PyroNetClient client) => _client = client;
}

public sealed partial class LangpackApi
{
    private readonly PyroNetClient _client;
    internal LangpackApi(PyroNetClient client) => _client = client;
}

public sealed partial class MessagesApi
{
    private readonly PyroNetClient _client;
    internal MessagesApi(PyroNetClient client) => _client = client;
}

public sealed partial class PaymentsApi
{
    private readonly PyroNetClient _client;
    internal PaymentsApi(PyroNetClient client) => _client = client;
}

public sealed partial class PhoneApi
{
    private readonly PyroNetClient _client;
    internal PhoneApi(PyroNetClient client) => _client = client;
}

public sealed partial class PhotosApi
{
    private readonly PyroNetClient _client;
    internal PhotosApi(PyroNetClient client) => _client = client;
}

public sealed partial class PremiumApi
{
    private readonly PyroNetClient _client;
    internal PremiumApi(PyroNetClient client) => _client = client;
}

public sealed partial class SmsjobsApi
{
    private readonly PyroNetClient _client;
    internal SmsjobsApi(PyroNetClient client) => _client = client;
}

public sealed partial class StatsApi
{
    private readonly PyroNetClient _client;
    internal StatsApi(PyroNetClient client) => _client = client;
}

public sealed partial class StickersApi
{
    private readonly PyroNetClient _client;
    internal StickersApi(PyroNetClient client) => _client = client;
}

public sealed partial class StoriesApi
{
    private readonly PyroNetClient _client;
    internal StoriesApi(PyroNetClient client) => _client = client;
}

public sealed partial class ToncenterApi
{
    private readonly PyroNetClient _client;
    internal ToncenterApi(PyroNetClient client) => _client = client;
}

public sealed partial class UpdatesApi
{
    private readonly PyroNetClient _client;
    internal UpdatesApi(PyroNetClient client) => _client = client;
}

public sealed partial class UploadApi
{
    private readonly PyroNetClient _client;
    internal UploadApi(PyroNetClient client) => _client = client;
}

public sealed partial class UsersApi
{
    private readonly PyroNetClient _client;
    internal UsersApi(PyroNetClient client) => _client = client;
}

public sealed partial class WalletApi
{
    private readonly PyroNetClient _client;
    internal WalletApi(PyroNetClient client) => _client = client;
}
