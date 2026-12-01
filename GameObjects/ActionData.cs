using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GameObjects
{
    public class ActionData
    {
        public class RentRequest
        {
            public string RenterName;
            public List<Player> Rentees;
            public int RentAmount;
            public int JustSayNoCount;

            public RentRequest( string renterName, List<Player> rentees, int rentAmount, int justSayNoCount = 0 )
            {
                this.RenterName = renterName;
                this.Rentees = rentees;
                this.RentAmount = rentAmount;
                this.JustSayNoCount = justSayNoCount;
            }
        }

        // The response should contain the name of the player collecting the rent and the list of assets given.
        public class RentResponse
        {
            public string RenterName;
            public string RenteeName;
            public List<Card> AssetsGiven;
            public bool AcceptedDeal;
            public int JustSayNoCount;

            public RentResponse( string renterName, string renteeName, List<Card> assetsGiven, bool acceptedDeal, int justSayNoCount )
            {
                this.RenterName = renterName;
                this.RenteeName = renteeName;
                this.AssetsGiven = assetsGiven;
                this.AcceptedDeal = acceptedDeal;
                this.JustSayNoCount = justSayNoCount;
            }
        }

        // The request should contain the name of the thief, the name of the victim, the property the thief is giving,
        // and the list of properties that the thief wants to take.
        public class TheftRequest
        {
            public string ThiefName;
            public string VictimName;
            public int ActionID;
            public Card PropertyToGive;
            public List<Card> PropertiesToTake;
            public int JustSayNoCount;

            public TheftRequest( string thiefName, string victimName, int actionID, Card propertyToGive, List<Card> propertyToTake, int justSayNoCount = 0 )
            {
                this.ThiefName = thiefName;
                this.VictimName = victimName;
                this.ActionID = actionID;
                this.PropertyToGive = propertyToGive;
                this.PropertiesToTake = propertyToTake;
                this.JustSayNoCount = justSayNoCount;
            }
        }

        // The response should contain the name of the thief, the name of the victim, and the victim's answer (true if allowing the theft,
        // false if used "Just Say No".
        public class TheftResponse
        {
            public string ThiefName;
            public string VictimName;
            public bool AcceptedDeal;
            public int JustSayNoCount;

            public TheftResponse( string thiefName, string victimName, bool acceptedDeal, int justSayNoCount )
            {
                this.ThiefName = thiefName;
                this.VictimName = victimName;
                this.AcceptedDeal = acceptedDeal;
                this.JustSayNoCount = justSayNoCount;
            }
        }
    }
}
