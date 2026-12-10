namespace RouteKeeper.Core;

/// <summary>Source-ordered kill events and delayed regional settlement. Combat
/// victory/RNG is assumed, never claimed executed; ordinary EXP stays unknown.</summary>
public sealed class GenocideTransitionModel
{
    readonly Dictionary<int,int> flags=[];
    readonly List<string> events=[];
    int kills,pending,area;
    bool sans;
    public IReadOnlyDictionary<int,int> Flags=>flags.AsReadOnly();
    public IReadOnlyList<string> Events=>events.AsReadOnly();
    public int Stage=>MurderStage(flags);
    int Get(int n)=>flags.GetValueOrDefault(n);
    public static int MurderStage(IReadOnlyDictionary<int,int> f)
    {
        int G(int n)=>f.GetValueOrDefault(n);int stage=0;
        if(G(202)>=20)stage=1;else return stage;
        if(G(45)==4)stage=2;else return stage;
        if(G(52)==1)stage=3;else return stage;
        if(G(53)==1)stage=4;else return stage;
        if(G(54)==1)stage=5;else return stage;
        if(G(57)==2)stage=6;else return stage;
        if(G(203)>=16)stage=7;else return stage;
        if(G(67)==1)stage=8;else return stage;
        if(G(81)==1)stage=9;else return stage;
        if(G(252)==1)stage=10;else return stage;
        if(G(204)>=18)stage=11;else return stage;
        if(G(251)==1&&G(350)==1)stage=12;else return stage;
        if(G(402)==1)stage=13;else return stage;
        if(G(397)==1)stage=14;else return stage;
        if(G(205)>=40)stage=15;else return stage;
        if(G(425)==1&&G(27)==0)stage=16;
        return stage;
    }
    void Kill(int count,string name){kills+=count;pending+=count;events.Add(name+":kills+"+count);}
    public void Settle(){flags[202+area]=Get(202+area)+pending;events.Add("overworld-return:region="+area+":delta="+pending);pending=0;}
    public void Ordinary(int count) => Ordinary(count, settleLastKill: true);

    // A mixed encounter can be observed after an ordinary kill and before the
    // overworld settles its delta. Earlier kills in the batch settle as usual.
    public void Ordinary(int count, bool settleLastKill)
    {
        if (count < 1 || pending != 0 || (long)Get(202 + area) + count > new[] { 20, 16, 18, 40 }[area])
            throw new InvalidOperationException("No remaining modeled population.");
        for (int i = 0; i < count; i++)
        {
            Kill(1, "ordinary-encounter:region=" + area);
            if (settleLastKill || i < count - 1) Settle();
        }
    }
    public void Toriel()
    {
        if(area!=0||pending!=0||Get(202)<19)throw new InvalidOperationException("Ruins deadline missed.");
        flags[45]=4;Kill(1,"Toriel");Settle();if(Stage!=2)throw new InvalidOperationException();area=1;
    }
    public void Unique(int flag,int expectedStage,int count,string name)
    {
        bool supported=(flag,expectedStage,count,area) is (52,2,1,1) or (53,3,2,1) or (54,4,1,1) or (57,5,1,1) or (81,8,1,2) or (252,9,1,2) or (402,12,2,3) or (397,13,1,3);
        if(!supported)throw new InvalidOperationException("Unverified unique event.");
        if(pending!=0||Stage!=expectedStage)throw new InvalidOperationException("Required event order violated: "+name);
        flags[flag]=flag==57?2:1;Kill(count,name);Settle();
    }
    public void Papyrus(){if(Stage!=7)throw new InvalidOperationException("Snowdin deadline missed.");flags[67]=1;Kill(1,"Papyrus");Settle();area=2;}
    public void Undying(){if(Stage!=11)throw new InvalidOperationException("Waterfall deadline missed.");flags[251]=flags[350]=1;Kill(1,"Undying");Settle();area=3;}
    public void Neo()
    {
        if(Stage<12||pending!=0||Get(425)!=0)throw new InvalidOperationException("Not an unresolved NEO branch.");
        // The abandonment check occurs BEFORE the later overworld delta update.
        if(Get(205)<40)flags[27]=1;
        flags[425]=1;Kill(1,"NEO-before-regional-settlement");
    }
    public void Sans(){if(sans||Stage!=16||pending!=0)throw new InvalidOperationException("Sans unavailable or already resolved.");sans=true;events.Add("Sans-death-c35:EXP-floor99999");}
    // The ordinary witness has no live Snowdrake between modeled events.
    public GameState Snapshot(bool sold) => Snapshot(sold, snowdrakePresent: false);

    // A caller sampling the final multi-enemy encounter can supply its instance
    // observation. Outside that observation, the model cannot infer the actor's presence.
    public GameState Snapshot(bool sold, bool? snowdrakePresent)
    {
        int stage = Stage;
        bool aborted = Get(27) != 0;
        bool snowdrakeKilled = Get(57) == 2;
        int? snowdrakeLost = Get(203) < 16 || snowdrakeKilled ? 0 : snowdrakePresent switch
        {
            true => 0,
            false => 1,
            null => null
        };
        var facts = new Dictionary<string, int?>
        {
            ["kills"] = kills,
            ["kills_total"] = kills,
            // The global kill count includes the pending battle delta. The
            // native regional facts still read the settled flags until return.
            ["kills_ruins"] = Get(202),
            ["kills_snowdin"] = Get(203),
            ["kills_waterfall"] = Get(204),
            ["kills_hotland_core"] = Get(205),
            ["murder_level"] = stage,
            ["genocide_stage"] = stage,
            ["genocide_aborted"] = aborted ? 1 : 0,
            ["genocide_requirements_completed"] = stage == 16 && !aborted ? 1 : 0,
            ["snowdrake_killed"] = snowdrakeKilled ? 1 : 0,
            ["snowdrake_lost"] = snowdrakeLost,
            ["doggo_killed"] = Get(52) == 1 ? 1 : 0,
            ["dogi_killed"] = Get(53) == 1 ? 1 : 0,
            ["greater_dog_killed"] = Get(54) == 1 ? 1 : 0,
            ["shyren_killed"] = Get(81) == 1 ? 1 : 0,
            ["glad_dummy_killed"] = Get(252) == 1 ? 1 : 0,
            ["monster_kid_attacked"] = Get(251) == 1 ? 1 : 0,
            ["royal_guards_killed"] = Get(402) == 1 ? 1 : 0,
            ["muffet_killed"] = Get(397) == 1 ? 1 : 0,
            ["neutral_undyne_friendship"] = 0,
            ["neutral_alphys_friendship"] = 0,
            ["hard_mode"] = 0,
            ["world_erased"] = 0,
            ["true_lab_completed"] = 0,
            ["sans_defeated"] = sans ? 1 : 0,
            ["soul_sold"] = sold ? 1 : 0
        };
        foreach (var (boss, flag, deathValue) in new[]
        {
            ("toriel", 45, 4), ("papyrus", 67, 1), ("undyne", 350, 1), ("mettaton", 425, 1)
        })
        {
            int defeated = Get(flag) == deathValue ? 1 : 0;
            facts["neutral_" + boss + "_dead"] = defeated;
            facts[boss + "_resolved"] = defeated;
        }
        facts["mettaton_defeated"] = facts["mettaton_resolved"];
        if (sans) facts["experience"] = 99999;
        return new(facts);
    }
    public static GenocideTransitionModel Witness(bool abandonLate)
    {
        var m=new GenocideTransitionModel();m.Ordinary(19);m.Toriel();
        m.Unique(52,2,1,"Doggo");m.Unique(53,3,2,"Dogi");m.Unique(54,4,1,"GreaterDog");m.Unique(57,5,1,"Snowdrake");m.Ordinary(11);m.Papyrus();
        m.Unique(81,8,1,"Shyren");m.Unique(252,9,1,"GladDummy");m.Ordinary(16);m.Undying();
        m.Unique(402,12,2,"RoyalGuards");m.Unique(397,13,1,"Muffet");m.Ordinary(abandonLate?36:37);m.Neo();m.Settle();
        if(!abandonLate)m.Sans();return m;
    }
}
