Console.WriteLine("Hello, World!");

Map map = new Map();
map.Display();

var n = 3;
var playerOne = new Player("Player1", n);
var playerTwo = new Player("Player2", n);
var turnManager = new TurnManager(playerOne, playerTwo, n);
var biddingPhase = new BiddingPhase();
var placingPhase = new PlacingPhase(turnManager);
var firstBid = new Bid(2, playerOne);
var secondBid = new Bid(-3, playerTwo);
biddingPhase.Run(firstBid, secondBid);
turnManager.NextTurn();
var rand = new Random();
while (turnManager.CurrentPhase == Phases.Placing)
{

    var pos = new Position(rand.Next(Map.width), rand.Next(Map.height));
    // Placing phase.
    placingPhase.ProcessPlacement(new PlaceFactoryParams(map, turnManager, pos));
}

map.Display();
Thread.Sleep(3000);