# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
The most involved technical problems I ran into during this project involved my implementation of the KickAttack and Kickable GameObjects. The problems I initially ran into simply involved how my colliders and triggers were set up, but the biggest issue involved the code behind moving kicked objects. No matter how I altered the Vector3 variable responsible for moving my Kickable objects via the AddForce method, objects seemed to just fly straight up into the air. I was able to modify the strength of the force with a multiplier variable I made, but for whatever reason I could not modify the force's direction. I ultimately tried utilizing a Vector2 variable instead, which the AddForce method was compatible with and got me the results I was looking for. I'm still not sure why a Vector3 variable could be applied to the velocity of a 2D object nor why it had the effect it did, but my Kickable objects seem to be behaving as expected now.

### Milestone 2
TODO.

## Playtesting Reports
### Milestone 1
#### Report 1
I really like the way you implemented the horizontal movement, it feels very snappy and responsive. I also thought that your one-way platforms worked very well, and I liked the proportions you used for the game's UI.
Bugs:
-When walking straight into a wall (as one does), the player and the camera jitter back and forth.
-The final score text in the game over GUI does not display a number.

#### Report 2
The overall game seems to work pretty well, I like the level layout and even though the explosion animation loops, it's a good sign that you've already got it somewhat implemented.
Bugs:
-At one point I got stuck in one of the platforms when coming at it from the side, though I was only stuck for a few seconds
-Not necessarily a bug, but the camera seems very far to the right, which makes moving to the left somewhat difficult.

### Milestone 2
#### Report 1
TODO.

#### Report 2
TODO.

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)