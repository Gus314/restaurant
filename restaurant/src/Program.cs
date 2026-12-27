Console.WriteLine("Hello, World!");

Map map = new Map();
map.Display();

var biddingPhase = new BiddingPhase();
var n = 3;
var playerOne = new Player("Player1", n);
var playerTwo = new Player("Player2", n);
var firstBid = new Bid(2, playerOne);
var secondBid = new Bid(-3, playerTwo);
biddingPhase.Run(firstBid, secondBid);
Thread.Sleep(2000);