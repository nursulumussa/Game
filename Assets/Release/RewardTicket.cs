using System;

// One SDK show callback owns one ticket. Closing the ad never calls Grant.
public sealed class RewardTicket
{
    bool granted;
    public bool Grant(Action apply)
    {
        if(granted)return false;granted=true;apply();return true;
    }
}
