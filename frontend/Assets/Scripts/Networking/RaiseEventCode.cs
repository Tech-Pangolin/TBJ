namespace BigJoker.Networking
{
    public enum RaiseEventCode : byte
    {
        JoinFindTeamRoomEventCode = 1,
        PlayerAbandonedGameEventCode,
        InitiateStateChangeEventCode,
        ChangeStateEventCode,
        InitiateStateSyncEventCode,
        SyncStateEventCode,

        // GameData Related
        SendAcknowledgementEventCode,
        SendGameDataEventCode,
        SendSeatTakenEventCode,
        SendTurnSequenceEventCode,
        SendCardsGeneratedEventCode,
        SendCardsDealtEventCode,
        SendBidCountEventCode,
        SendBookCountEventCode,
        SendClickedCardEventCode,
        SendScoreEventCode,
        SendGameplayTypeEventCode,
        SendTeamScoresEventCode,

        // Events
        CollectCardsEventCode,
        PlayerRenegedEventCode,

        // Turn Related
        InitiateTurnEventCode,
        ChangeTurnEventCode,
        ForceTurnEventCode,
        RoundCompletedEventCode,
        MatchCompletedEventCode,

        //Validation Related
        ValidateSeatTakenEventCode,
        ValidateBidCountEventCode,
        ValidateClickedCardEventCode,

        RoomIDCode,

       //BOT
       AcknowlegeBotGamePlay
    }
}