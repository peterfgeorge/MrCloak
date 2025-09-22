What... you want to buy my hand?
#anim GeraldLaugh
How about what's inside my hand instead...
#anim GeraldOpenLeftHand
Many years ago when I was still exploring the labyrinth like you are, I had traveled farther out than I'd ever went before.
I was in search of treasures like usual, but I stumbled across something much more interesting...
It was a very dim part of the labyrinth with a red glow to it.
I could barely see but it felt like the labyrinth was trying to protect something, maybe I was nearing close to riches or a pathway to a new land?
I wasn't sure but knew I needed to come back here when I was more prepared
With a shovel and my two hands I spent the next six months digging a tunnel from my shop to this place to make sure I would never lose track of it
This is the key to unlock that door and reach the far red land, would you like to buy it from me?
The Red Key is 500 coins. Buy it?
* [Yes] -> TryPurchase
* [No] -> NoPurchase

== TryPurchase ==
#purchase
// Unity checks money here
// and will send players to purchased or notenoughmoney
-> END

== Purchased ==
You bought the red key
#anim GeraldCloseLeftHandEmpty
-> END

== NotEnoughMoney ==
You don’t have enough money to buy the red key.
#anim GeraldCloseLeftHand
-> END

== NoPurchase ==
#anim GeraldCloseLeftHand
-> END