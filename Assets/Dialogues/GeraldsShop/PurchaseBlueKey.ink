What... you want to buy my hand?
#anim GeraldLaugh
How about what's inside my hand instead...
#anim GeraldOpenRightHand
Many years ago when I was still exploring the labyrinth like you are, I had traveled farther out than I'd ever went before.
I was in search of treasures like usual, but I stumbled across something much more interesting...
It was a very dim part of the labyrinth with a blue glow to it.
I could barely see but it felt like the labyrinth was trying to protect something, maybe I was nearing close to riches or a pathway to a new land?
I wasn't sure but knew I needed to come back here when I was more prepared
With a shovel and my two hands I spent the next year digging a tunnel from my shop to this place to make sure I would never lose track of it
This is the key to unlock that door and reach the far blue land, would you like to buy it from me?
The Blue Key is 750 coins. Buy it?
* [Yes] -> TryPurchase
* [No] -> NoPurchase

== TryPurchase ==
#purchase
// Unity checks money here
// and will send players to purchased or notenoughmoney
-> END

== Purchased ==
You bought the blue key
#anim GeraldCloseRightHandEmpty
-> END

== NotEnoughMoney ==
You don’t have enough money to buy the blue key.
#anim GeraldCloseRightHand
-> END

== NoPurchase ==
#anim GeraldCloseRightHand
-> END