namespace RouteKeeper.Core;

public enum ReachabilityVerdict { ReachableInSourceModel, Impossible, Unknown }
public sealed record SoSorryHit(int Turn,int Hitpoints,int Hits,int PeaceTurns,int DeathPhase);
public sealed record ReachabilityResult(ReachabilityVerdict Verdict,string Evidence,IReadOnlyList<string> Events,GameState? FinalState=null);

/// <summary>Ordered, source-bounded witness model. Not a VM, RNG proof or runtime approval.
/// Normal route witnesses deliberately use available pre-boss encounters. Unknown
/// zero-EXP scripted kills are not generalized into ordinary kills.</summary>
public sealed class RunTransitionModel
{
    private sealed record RunCheckpoint(Dictionary<string, int?> Facts, int[] Regional, bool[] Resolved,
        int Region, int Location, int Experience, int Kills, int Friendship,
        bool Water, bool WaterGiven, bool JerryUnlocked, bool HangoutAllowed);

    Dictionary<string,int?> facts=new(StringComparer.Ordinal);
    int[] regional=new int[4];
    bool[] resolved=new bool[4];
    readonly List<string> events=[];
    int region,location,experience,kills,pending,friendship;
    bool water,waterGiven,jerryUnlocked,hangoutAllowed=true;
    bool priorNeutralCompletion;
    RunCheckpoint? checkpoint;
    public static int LevelForExperience(int xp)=>xp<0?throw new ArgumentOutOfRangeException(nameof(xp)):1+new[]{10,30,70,120,200,300,500,800,1200,1700,2500,3500,5000,7000,10000,15000,25000,50000,99999}.Count(x=>xp>=x);
    public static bool? EncountersSuppressed(int area,int count,int plot10)=>area switch {1=>count==0&&plot10>1000,2=>count==0&&plot10>1210,_=>null};
    public IReadOnlyList<string> Events=>events.AsReadOnly();
    public RunTransitionModel(bool soulSold=false,bool priorNeutral=false)
    {
        facts["soul_sold"]=soulSold?1:0;priorNeutralCompletion=priorNeutral;
        facts["hard_mode"]=facts["world_erased"]=facts["water_opportunity_missed"]=facts["true_lab_completed"]=facts["barrier_broken"]=0;
        facts["neutral_alphys_friendship"]=0;facts["equipped_armor"]=4;facts["healing_items_used"]=0;
        facts["snowman_piece_carried"]=facts["snowman_piece_stored"]=0;facts["keepsake_recoverable"]=1;
        foreach(string boss in new[]{"toriel","papyrus","undyne","mettaton"}) {facts["neutral_"+boss+"_dead"]=0;facts[boss+"_resolved"]=0;}
    }
    public void KillOrdinary(int count=1)
    {
        if(location<region&&regional[location]==0)throw new InvalidOperationException("Cleared zero-kill-region encounters are suppressed after the plot deadline.");
        if(location!=region)throw new InvalidOperationException("Backtracking encounters outside the verified witness subset.");
        if(count<1||pending!=0||region>3||resolved[region])throw new InvalidOperationException("No modeled encounter available.");
        int capacity=new[]{20,16,18,40}[region];
        if((long)regional[region]+count>capacity)throw new InvalidOperationException("Population exhausted.");
        // Source-pinned Loox basic reward7; Hotland Vulkin reward70. These
        // witnesses need no manipulated reward, optional encounter or backtracking.
        if(region is 1 or 2)throw new InvalidOperationException("This witness subset does not certify these ordinary encounter rewards.");
        int reward=region==0?7:70;
        for(int i=0;i<count;i++){experience+=reward;kills++;pending++;events.Add($"kill-ordinary:enemy={(region==0?"Loox":"Vulkin")}:region={region}:reward={reward}");ReturnFromBattle();}
    }
    public void KillJerry(int count=1)
    {
        // Original Jerry encounterer can remain on backtracking only if this
        // region was seeded before plot100; Bandage makes ordinary FLEE succeed.
        if(location!=1||region<1||pending!=0||count<1||(long)regional[1]+count>16||
            (region>1&&regional[1]==0)||facts["barrier_broken"]==1||facts["neutral_alphys_friendship"]>=10)
            throw new InvalidOperationException("No source-bounded Jerry encounter path.");
        if(!jerryUnlocked){events.Add("spare-initial-Snowdrake;Jerry-group-available");jerryUnlocked=true;}
        for(int i=0;i<count;i++) {
            experience++;kills++;pending++;
            events.Add("Jerry-defeat:EXP+1;kills+1;Bandage-FLEE-banks-rewards");
            ReturnFromBattle();
        }
    }
    public void ReturnFromBattle()
    {
        regional[location]+=pending;pending=0;events.Add("settle-regional-kill-delta:region="+location);
    }
    public void ResolveBoss(bool defeat)
    {
        if(region>3||location!=region||resolved[region]||pending!=0)throw new InvalidOperationException("Boss event order invalid.");
        string boss=new[]{"toriel","papyrus","undyne","mettaton"}[region];
        if(defeat){kills++;pending++;experience+=new[]{150,200,500,800}[region];facts["neutral_"+boss+"_dead"]=1;}
        facts[boss+"_resolved"]=1;resolved[region]=true;
        if(region==2){water=!defeat;facts["water_opportunity_missed"]=0;}
        events.Add($"boss:{boss}:{(defeat?"defeat":"spare")}");ReturnFromBattle();
    }
    public void Advance()
    {
        if(region>=3||location!=region||!resolved[region]||pending!=0)throw new InvalidOperationException("Cannot leave before boss and counter settlement.");
        if(region==2&&water)MissWater();
        region++;location=region;events.Add("advance-region:"+region);
    }
    public void BacktrackTo(int area)
    {
        if(area<1||area>=region)throw new InvalidOperationException("Ruins backtracking is not available.");
        if(water)MissWater();
        location=area;events.Add("backtrack-to:"+area);
    }
    public void ReturnToFrontier(){location=region;events.Add("return-to-frontier:"+region);}
    public void GiveWater()
    {
        if(location!=2||!resolved[2]||!water)throw new InvalidOperationException("Water deadline unavailable.");
        water=false;waterGiven=true;events.Add("give-Undyne-water");
    }
    public void BefriendUndyne()
    {
        if(!resolved[2]||!waterGiven||kills!=0||!hangoutAllowed||friendship>=3||facts["neutral_papyrus_dead"]!=0)throw new InvalidOperationException("Friendship prerequisites lost or already completed.");
        BacktrackTo(1);facts["papyrus_friendship"]=1;events.Add("Papyrus-hangout-completed");ReturnToFrontier();
        facts["undyne_friendship"]=1;friendship=4;events.Add("undyne-hangout-completed");
    }
    public void MissWater()
    {
        if(!resolved[2]||!water)throw new InvalidOperationException("No water opportunity.");
        water=false;hangoutAllowed=false;facts["water_opportunity_missed"]=1;events.Add("leave-without-water");
    }
    public static IReadOnlyList<SoSorryHit> SoSorryHitWitness()
    {
        // Original LV1 AT10 + Stick0 against DEF-6: a perfect hit has
        // damage35..40. Choose35; all eleven remain below totalHP1100.
        // Alarm6 advances peaceful myplot only if HP did not change.
        int hp=1100,previous=1100,hits=0,peace=0;
        var result=new List<SoSorryHit>();
        for(int turn=1;turn<=11;turn++) {
            hp-=35;if(hits>=10)hp=0; // Original hurt Step.
            if(previous==hp)peace++;else hits++; // Original Alarm6.
            previous=hp;
            result.Add(new(turn,hp,hits,peace,hits==11?1:0));
        }
        return result.AsReadOnly();
    }
    public static bool ArtClubAvailable(int stage,int resolved,bool barrier,bool letter,int month,int day,int hour)=>
        stage<12 && resolved is not (1 or 2) && !barrier && !letter && month==10 && day==10 && hour is 8 or 20;
    public void ResolveSoSorry(int month,int day,int hour)
    {
        // Original artclass_sign Step: no weekday predicate (Alarm0 has a
        // separate legacy check). Flags7/8 and281, not regional population,
        // disable this one-time encounter. Victory/movement remain assumptions.
        if(region!=3||location!=3||facts.GetValueOrDefault("so_sorry_resolved")==1||
            facts["barrier_broken"]==1||facts["neutral_alphys_friendship"]>=10||
            month!=10||day!=10||hour is not (8 or 20))
            throw new InvalidOperationException("Art Club encounter is unavailable.");
        events.Add("art-club:October-10:hour="+hour+":enter-So-Sorry");
        foreach(var hit in SoSorryHitWitness())events.Add($"So-Sorry:Step->Alarm6:turn={hit.Turn}:HP={hit.Hitpoints}:hitplot={hit.Hits}:myplot={hit.PeaceTurns}");
        events.Add("writer-complete;death-Step;Alarm10;death-Step;Alarm10;death-Step:killed1;Destroy;bank-reward");
        kills++;pending++;experience++;facts["so_sorry_resolved"]=1;
        events.Add("So-Sorry-defeat:EXP+1:kills+1");
        ReturnFromBattle();
    }
    public void Save()
    {
        if (pending != 0) throw new InvalidOperationException("Cannot save before regional kill settlement.");

        checkpoint = new(new(facts, StringComparer.Ordinal), (int[])regional.Clone(), (bool[])resolved.Clone(),
            region, location, experience, kills, friendship, water, waterGiven, jerryUnlocked, hangoutAllowed);
        events.Add("save-file0");
    }
    public void AcquireKeepsake(){if(region!=1||facts.GetValueOrDefault("snowman_piece_carried")==1||facts.GetValueOrDefault("snowman_piece_stored")==1)throw new InvalidOperationException("First Snowman piece not available in this witness.");facts["snowman_piece_carried"]=1;events.Add("ask-snowman-first-piece");}
    public void StoreKeepsake(){if(facts["snowman_piece_carried"]!=1)throw new InvalidOperationException();facts["snowman_piece_carried"]=0;facts["snowman_piece_stored"]=1;events.Add("store-piece");}
    public void RetrieveKeepsake(){if(facts["snowman_piece_stored"]!=1)throw new InvalidOperationException();facts["snowman_piece_carried"]=1;facts["snowman_piece_stored"]=0;events.Add("retrieve-piece");}
    public void CompleteNeutralAndReload()
    {
        if (checkpoint is not { } saved || region != 3 || location != region || pending != 0 ||
            !resolved.All(x => x) || facts["true_lab_completed"] == 1)
            throw new InvalidOperationException("Neutral completion requires a saved run at the final frontier after all four bosses resolve.");

        facts = new(saved.Facts, StringComparer.Ordinal);
        regional = (int[])saved.Regional.Clone();
        resolved = (bool[])saved.Resolved.Clone();
        (region, location, experience, kills, friendship) =
            (saved.Region, saved.Location, saved.Experience, saved.Kills, saved.Friendship);
        (water, waterGiven, jerryUnlocked, hangoutAllowed) =
            (saved.Water, saved.WaterGiven, saved.JerryUnlocked, saved.HangoutAllowed);
        // The credits' Won marker outlives file0, as does the witness trace.
        priorNeutralCompletion = true;
        events.Add("spare-Asgore;Omega-Flowey;spare-Flowey;neutral-call;credits-Won;reload-pre-barrier-save");
    }
    public void LetterAndDate()
    {
        if(!resolved[3]||friendship<3||kills!=0||!priorNeutralCompletion||facts["neutral_alphys_friendship"]>=8)throw new InvalidOperationException("Original letter gate unavailable.");
        facts["neutral_alphys_friendship"]=10;facts["alphys_friendship"]=1;events.Add("prior-neutral-reload;letter;alphys-date");
    }
    public void TrueLabAndFinale(int epilogue)
    {
        if(facts["neutral_alphys_friendship"]!=10||facts.GetValueOrDefault("epilogue_resolved")==1||epilogue is <1 or >2)throw new InvalidOperationException("Finale unavailable or already committed.");
        facts["true_lab_completed"]=facts["barrier_broken"]=facts["epilogue_resolved"]=facts["epilogue_matches"]=1;facts["epilogue_choice"]=epilogue;
        facts["neutral_alphys_friendship"]=12; // Same original flag493 phase as the native true-lab observation.
        events.Add("true-lab-power;final-intro-special-end;asriel;barrier;epilogue:"+epilogue);
    }
    public GameState Snapshot()
    {
        var copy=new Dictionary<string,int?>(facts){["kills_ruins"]=regional[0],["kills_snowdin"]=regional[1],["kills_waterfall"]=regional[2],["kills_hotland_core"]=regional[3],["experience"]=experience,["kills"]=kills,["kills_total"]=kills,["level"]=LevelForExperience(experience),["murder_level"]=0,["neutral_undyne_friendship"]=friendship,["papyrus_alive"]=facts["neutral_papyrus_dead"]==0?1:0,["undyne_alive"]=facts["neutral_undyne_dead"]==0?1:0,
            ["area"] = location, ["prior_neutral_completion"] = priorNeutralCompletion ? 1 : 0, ["save_exists"] = checkpoint is null ? 0 : 1};
        return new(copy);
    }
}

public static class EndingReachability
{
    public static ReachabilityResult Neutral(int target,int goal=0)
    {
        var choice=NeutralCatalog.Get(target);var extra=NeutralGoals.Get(goal);
        if(!extra.CompatibleTargets.Contains(target))return new(ReachabilityVerdict.Impossible,"Source-backed boss/friendship/goal contradiction.",[]);
        // Do not treat minimum ordinary EXP as a proof about every scripted
        // 0-EXP outcome or every optional encounter available after friendship.
        if(goal==8 && target==6)return new(ReachabilityVerdict.Unknown,"LV1/high-kill Exile remains unproved: zero-EXP actor death and mixed-battle scripted-return/reward paths need a closed event graph. Jerry/So Sorry each give1EXP; no global impossibility is inferred.",[]);
        if(target==18) { var g=Genocide(true,false); return g with {Evidence="Ordered late quota abandonment and NEO resolution; not a normal EX battle."}; }
        if(goal is 2 or 3 && target==0)return Neutral(6,goal);
        if(target==0)return Neutral(1,goal);
        var model=new RunTransitionModel(priorNeutral:goal==1);
        bool friend=target is 1 or 4 or 5||goal==1;
        int extraKills=target==17?16:target==16?1:target==6?10:0;
        if(extraKills>0)model.KillOrdinary(extraKills);
        model.ResolveBoss(choice.TorielDead==1);model.Advance();
        if(goal==4){model.AcquireKeepsake();model.StoreKeepsake();model.RetrieveKeepsake();}
        model.ResolveBoss(choice.PapyrusDead==1);model.Advance();model.ResolveBoss(choice.UndyneDead==1);
        if(friend){model.GiveWater();model.BefriendUndyne();}model.Advance();
        if(target==4) { if(goal==8)model.ResolveSoSorry(10,10,20);else model.KillOrdinary(); }
        bool mettaton=choice.MettatonDead==1||goal==3;
        model.ResolveBoss(mettaton);
        if(goal==1)model.LetterAndDate();
        var final=model.Snapshot();var outcome=NeutralCatalog.Classify(final);
        bool type=target==0||(int)outcome.Ending==target;
        if(!type||NeutralGoals.Evaluate(goal,target,final).Status!=RouteStatus.ON_TRACK)
            return new(ReachabilityVerdict.Unknown,"The bounded transition witness did not establish all conditions.",model.Events,final);
        return new(ReachabilityVerdict.ReachableInSourceModel,"Ordered pre-boss encounters, actual boss EXP/counts and friendship order; not gameplay execution.",model.Events,final);
    }
    public static ReachabilityResult Pacifist(bool sold,int epilogue)
    {
        var m=new RunTransitionModel(sold,false);
        for(int r=0;r<4;r++){m.ResolveBoss(false);if(r==2){m.GiveWater();m.BefriendUndyne();}if(r<3)m.Advance();}
        m.Save();m.CompleteNeutralAndReload();m.LetterAndDate();m.TrueLabAndFinale(epilogue);
        return new(ReachabilityVerdict.ReachableInSourceModel,"Ordered clean-run/letter/finale subset; permanent history is an input, never modified.",m.Events,m.Snapshot());
    }
    public static ReachabilityResult Genocide(bool abandonLate,bool sold)
    {
        var m=GenocideTransitionModel.Witness(abandonLate);
        return new(ReachabilityVerdict.ReachableInSourceModel,"Ordered quota/unique/boss events and delayed settlement; no combat/RNG execution.",m.Events,m.Snapshot(sold));
    }
}
