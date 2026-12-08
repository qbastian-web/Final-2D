# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
The most involved technical problems I ran into during this project involved my implementation of the KickAttack and Kickable GameObjects. The problems I initially ran into simply involved how my colliders and triggers were set up, but the biggest issue involved the code behind moving kicked objects. No matter how I altered the Vector3 variable responsible for moving my Kickable objects via the AddForce method, objects seemed to just fly straight up into the air. I was able to modify the strength of the force with a multiplier variable I made, but for whatever reason I could not modify the force's direction. I ultimately tried utilizing a Vector2 variable instead, which the AddForce method was compatible with and got me the results I was looking for. I'm still not sure why a Vector3 variable could be applied to the velocity of a 2D object nor why it had the effect it did, but my Kickable objects seem to be behaving as expected now.

## Playtesting Reports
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
One technical problem I encountered during this milestone concerned the ExplosionVFX prefab, specifically the ParticleSystem component that it contained. I set up my particle system within the same prefab that contained the explosion animation triggered upon a Kickable item hitting a wall, but while the explosion animation had no problem drawing on top of the TileMap background, the Particle System particles continually drew behind both the background and the animation. I combed over the code surrounding the prefab's instantiation and determined that the problem was likely not related to its script; disabling the renderers for both the explosion animation and background showed that the particles were spawning in, but configured in the wrong layer. After messing around with the rendering layers of each object and creating new sorting layers to no avail, I looked into the rendering mode of the particle material itself. By simply changing the rendering mode of the material from "Cutout" to "Transparent", I was able to resolve the layering problem.

## Playtesting Reports
#### Report 1
I like the distribution of items you used and the game is overall very stable, but I ran into a few issues with the ball interacting with the environment. Every item and environmental detail lacks collision with the player, and there were times when the ball did not seem anchored to the player, orbiting in place.

#### Report 2
I really like the layout you used for your UI, and your player movement overall feels very solid and responsive. I also liked the design of your level, though I felt some of the pieces of bacon were a bit difficult to see against the background. 
Bugs encountered:
-Upon reloading the game, the bagel/donut kickable was rolling around before the game started.
-When the player is close to certain platforms, such as the one in the top left, the ability to jump is momentarily lost. 

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)