using System.Collections.Generic;
using UnityEngine;

public struct Swap
{
    public int from;
    public int to;
    public CardData card;
}

public static class CardSwapping
{
    public static List<Swap> StartSwap(List<Player> players)
    {
        var swap =  new List<Swap>();
        
        Player pres = players.Find(p => p.title == Titles.President);
        Player vp   = players.Find(p => p.title == Titles.VicePresident);
        Player va   = players.Find(p => p.title == Titles.ViceAsshole);
        Player ass  = players.Find(p => p.title == Titles.Asshole);
        
        SwapCards(players, pres, ass, 2, swap);
        SwapCards(players, vp, va, 1, swap);

        return swap;
    }

    private static void SwapCards(List<Player> players, Player president, Player asshole, int count, List<Swap> swap)
    {
        president.SortHand();
        asshole.SortHand();
        
        // (vice/) asshole player hands over their best cards, (vice/) president hands over their worst
        List<CardData> best  = asshole.hand.GetRange(asshole.hand.Count - count, count);
        List<CardData> worst = president.hand.GetRange(0, count);

        asshole.hand.RemoveRange(asshole.hand.Count - count, count);
        president.hand.RemoveRange(0, count);

        president.hand.AddRange(best);
        asshole.hand.AddRange(worst);

        president.SortHand();
        asshole.SortHand();
        
        int pres = players.IndexOf(president);
        int ass = players.IndexOf(asshole);

        // best cards fly up to the high player, worst cards fly down to the low player
        foreach (var c in best)  swap.Add(new Swap { from = ass, to = pres, card = c });
        foreach (var c in worst) swap.Add(new Swap { from = pres, to = ass, card = c });
    }
}
