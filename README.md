To Download:
Go To https://jaxon8165.itch.io/survialgame-roughdraft
Click Download: 
<img width="126" height="56" alt="image" src="https://github.com/user-attachments/assets/40f1bad4-dda5-4f72-b3b4-69125622d06f" />
Extract Folder
<img width="370" height="284" alt="image" src="https://github.com/user-attachments/assets/65db9b25-f29e-47d5-bca6-dfb50369f0da" />
open Extracted folder and double click the SurvivalGame.exe File
<img width="470" height="711" alt="image" src="https://github.com/user-attachments/assets/43317acd-a4c4-4f4e-a313-12a1943107da" />


Week 4:

I added A TON of features (Its winter break). 

Before ANything I started the week wth this stupid bug where the animations wern't working propley, and after an hour of debggung I found out 

This week I 
-    Added More features to my NPC
-    Made a health script
-    Made a fully working dialogue system for my game
-    Made a grabbing script (like Karlson)
-    Added More assets
-    Better Map Creation
-    Sliding/crouching Mechanic
-    Made my player controller fully humanoid to work with ragdolls
-    Made my movement script better
-    Made the player health and Death Script work

First lets talk about the NPC: For my NPC I added it able to attack the player. It works by playing the attack animation, and I made it so that a sphere cast is attached to it. When the sphere cast collides with the player, then deduct the set amount of health from the player. It also works on a cooldown systtem that waits the set amount of time until it can attack again once it has hit the player.
<img width="1026" height="782" alt="image" src="https://github.com/user-attachments/assets/6655353c-4256-4d3a-8154-aa9d21675bcd" />


My health script was pretty simple. All I had to do was add a float that states the health and add some functions to it 
<img width="373" height="323" alt="image" src="https://github.com/user-attachments/assets/ac5f2595-8230-4b9b-9ac2-7e68427f83de" />

Next For my dialogue system, I did watch a tutorial however How I did it did differ, First instead of using separate scripts Im using scriptable objects for the types of dialouge. I also made the dialouge work with triggers, colliders, and  keys on the keyboard instead of just buttons. 
<img width="759" height="53" alt="image" src="https://github.com/user-attachments/assets/2b79f341-d932-4083-967d-7de5313f55e3" />


Now the grabbing script. For the grabbing script I have made this before However I tried to make it differnt. I first tried to make it work with the spring joint but the physcis were too good kinda and it would float arouind it too much. So instead I programmed it like how I used too and just added a force in the directoin divided the linear velocity times 15f.
<img width="700" height="495" alt="image" src="https://github.com/user-attachments/assets/151d4e1d-b757-4d42-a372-aed790bc9373" />

Next I added a three more assets. A cube, a door that opens when pressed, and a button. The cube works with the grab script, and the button was very cooL! It works by having a spring joint making it go up and then I turned of the colliders for the buttons and its base so it appears like the button actialy has tension. And for the script it works by sending a raycast down and if the raycast touches the floor then it will activate the door to go up.

I also updated the map to look more like a horror game with the lighting 
<img width="1029" height="728" alt="image" src="https://github.com/user-attachments/assets/71dccf38-c354-4a94-b14f-15b8fdfe5211" />

Next I added a slidnig/crouching mechanic that works by adding to a player state, also while doing my movment controller I realized just how unorganized my old code was. So I did ask ChagGPT what was wrong with it and while it did tell me what to do I DID NOT copy and p[aste and made some changes of what it told me to do. for organization Anyways I added the sliding/crouching mechanic and then added a extra raycast that fires off when crouching to check if you can uncrouch and if you are are sliding then it will automaticly put you into crouching mode. 

And Finally I added a death and health script so that when the health script goes below 0 for the float of the player's health, then the die() function gets activated. The die() function basically turns off all of the scripts on the player, including the animator (This is where the humanoid player comes in) which activates the ragdoll (You need a humainoid avatar player for this) and then parents the camera to the player and I will soon add a death screen.


*AI DECLARATION* AI was used in this game however I did ask it for some parts of the gamne such as debugging, and learning new features.
*Art/asset Declaration* 90 percent of the animations I got off of Mixamo or replicated from somewhere else.


Week 3:

A little bit of learning and mostly just optimizing code.

This week, to summarize: I added a few more features but mostly worked on optimizations for the game.

These topics include
- Refining My navmesh system
- Made working ragdolls
- REworked the Animations
First the Navmesh system:

My current Navmesh system was pretty wonky. It was wierd because it worked on a bases of the Update which is
1. Bad for the preformance
2. Checks to fast.

First preformance Wise it wasnt good becasue with 50+ zombies it would do 2000+ Detections every SECOND!
And for it going to fast was a problem becasue if it didnt work, even for one frame, them it would ruin the entire point of the system. 

I fixed the second one first, after a LONG time of narrowing down and debugging the problem I settled on a desgin that the enemy has to have a timer and after that set peroid it will go into its patrolling state.
For the preformance I did had to use AI for this one, however It wasnt that big, I know theres a way to call a function outside of the update or the fixed update loop  to make it run a set perioid of time. However I didnt know what name it was called. (For exmample IO wanted to run the ray cast system every .4 seconds instead of 50 times a second) and all it did was give me the function.

Next for the working Ragdolls,

The ragdoll system is NOW my favorite system I made. Ragdolls are SO cool it makes the game WAY More immersive and much more fun. It works by having a raycast (Which I later changed into a box Cast) detect if it hit one of the colliders if it did then turn all the other scripts off, what was even more amazing was that it does that so fast that the bullet actually INTERACTS with the Zombie and makes it look like it got shot!

And finally, for the animations, I just had to rework some aspects because of the reworked navmesh system (Since it relies on the Navmesh system)

Today was overall a MEH week, mostly because it was finals week and I had absolutely NO time.

Week 2:
Less Learning but more sharpening my skills this week.
This week I made/Learned.

A state machine for Enemy AI

Using Navmesh to make an AI

Make A working Gun

A working Graphics Menu.


First My pride and joy is my state machine for the enemy AI. IT has 3 states: Patrol, Idle, and Chasing. Each one has its separarte features
First the Patroll. It works by having it alterntate through the idle and the patroll, First It Bevcomes idle, Sets a random time between 3 and 6 seconds; once that time is up, it moves onto patrol. This then sets a destination and moves back onto Idle.
However the animation Works by checking if the navmesh (More info On that soon) Has a destination NOT the actual state which I made and found very interesting. 

Next We have my favorite feature EVER programmed and that is a visual system. I like it the most because I designed it myself and it was VERY scalable. I first started out with a single raycast that looks foward to detect the player however this raises 2 issues
1. It will look at the player through walls.
2. It wont LOOK at the player.
   For Problem 1. I made TWO raycasts Shoot out, first one uses the normal vision length to detect any walls. If it does, then get the hit. point and the raycast's starting point, find the distance and make the raycast THAT DISTANCE. Which is AWESOME because not only does it look professional when looking at it from the Debug.drawRay, but it also Creates a fully working vision system. Thats not even the best part. But by making some variables in the function temporary, it allows me to be able to make MULTIPLE raycasts, and with a simple for each loop I have a system that simultaneously checks for a wall, adjusts the Length of the raycast and Controll the Zombie from ONE function.
   And then for the Look at the player problem all I had to do was parent it to the zombie armiture since the navmesh got me covered (Navmesh is THE GOAT).

   After that I Made an actual Working gun. While at first I thought I could just add a force to a bullet and then spawn it at the gun point I was SO wrong. This is becasue The Bullets Trajectory changes with distance. So instead I set out a raycast if it does not detect anything the bullt just does the normal
   add force (Its not like it was going to hit anything anyway) But if it DOES hit something then you find the Direction from the bulllet to the Hit.Point which is basically Hit.point - Gun.position. and then add a force in THAT direction and it WORKS!
   I also use Scriptable Objects so when I get to making more guns I just have to change the varibles like damage and Bullet speed.

   Next I made a working Menu for the graphics. While I made this kinda to dip my toes into the world of postprocessing It does work really well. In the menu it pauses the game and then you can adjust either the chromatic abbaration or the lense distortion and you can return.

   And lastly I learned how to use navmesh. While I have been avoiding it for a while it turns out that it wasnt that hard to learn. All you have to do is paint the surface and then make the agent the zombie and then do some coding and your done! Above explains how I incorporated it but its was very cool!

   That's about it, However somethings I didnt mention was just how optimized and clean my code is, that is why I was able to learn many things, it is becasue My code is so much better than before that now I just add to either add a new enum and it works.

   Anyways I will be working on it for week 3 too so stay tuned!

Week 1:

  I have learned MANY things this week.

My main goal for this week was to write, neat, and easily scaleable code. Why? Becasue the last game I did the code was so bad that I couldn't add anything, and the animations I added were just terrible. 

This week (coding-wise), I learned how to use

State Machines
Enums

shortcuts like => and ? And : operator and var.

Better Use of new Input System

ScriptAble Objects 

Unity's HDRP and Post Processing
And animation-wise, I learned:

To create Actual HumanISH Models instead of Cartoonish people

To use Mixamo for rigging

And the fundamental BASICS of Inverse Kinematics.

First, let's start with state machines. Last week my code was terrible; I was WAYYYY too comfortable with using IF/ELSE statements and used the fact that I was using functions as an excuse. Take a look at a snippet of my new and improved code! For my movement script 
<img width="1163" height="768" alt="image" src="https://github.com/user-attachments/assets/21e8d121-ddf9-4725-9c5c-8b6f7a25b468" />

It works by having an enum work as a state machine so I dont have to use bools and turn one off or on each time. This makes everything much easier because it allows me to not worry about each condition individually.
This was one of the parts that AI told me to do (No Code was copied and pasted; AI taught me enums and what made good code, and I took it from there).

Next I also Learred how to use the => and the ? Functions. 

The ? IS for conditionals to equal someting for example:
lineardamping = Isgrounded? 10f : 2f; (Along those lines)
<img width="1007" height="44" alt="image" src="https://github.com/user-attachments/assets/5bc6668b-eb99-401f-bdaf-49272c99d1c6" />


=> is used for functions like private float ReturnNumber() => 5f;
<img width="586" height="57" alt="image" src="https://github.com/user-attachments/assets/779e7fbb-ab22-43e3-9845-5f5b3b4a15e6" />


And lastly, I learned VAR, which is a great shortcut for not having to specify the variable.
<img width="278" height="35" alt="image" src="https://github.com/user-attachments/assets/772ec8df-49b0-4dc4-abb9-66b8547255ba" />


I also learned how to use the input system better!
  For my last game, I kinda cheated, instead of using the actual Input Reference, I used either Keyboard. current or made an input without a reference, which is terrible. Also, Unity came with a BUNCH of controls in the Input Reference, which made things SO much easier! Infact its so good that you can play the game WITH a controller*  (Walk Run, and I think Grab, although I dont know the controls sooo uhhh Kinda But it works!).
  <img width="764" height="394" alt="image" src="https://github.com/user-attachments/assets/cc8567da-9f9d-4fec-845c-f90a76bc5e11" />

I also started To learn how to use scriptable Obejcts!
  Its bascilly a way of attching values to an item. What Was hard was actually getting it to work. How O managed was the Make a Monobehavior script HOLD the Scriptable Object and have other scripts reference it. 
  <img width="305" height="207" alt="image" src="https://github.com/user-attachments/assets/6d4a6b3d-5584-4900-ab36-422ba8fe73b5" />
  <img width="308" height="542" alt="image" src="https://github.com/user-attachments/assets/66df2dd5-18cb-405b-969d-922254f49ea6" />
  <img width="527" height="189" alt="image" src="https://github.com/user-attachments/assets/a986e353-48d1-4f93-ba33-cba38215695b" />


And finally, I made the game using Unity's HDRP!
This allows for Stunning Graphics Compared to the normal URP.
With that I also learned how to add visual effects such as motion and bloom and later into the development I want to add Things like lense distortion.
Look at the graphics and Motion Blur.
  <img width="548" height="310" alt="image" src="https://github.com/user-attachments/assets/39fe4b5c-0517-4143-90cd-2e3b2332059f" />

Finally on the animation side:

  I Started out with this Bad charcerr and almost used him until It turns out I rigged it terribly. So I created a new model and instead of trying to manualy Rig It I used Miximo. This was the biggest Game Changer EVER I used to spend hours rigging and animation and Miximo did it in 5 MINUTES. 
  <img width="576" height="473" alt="image" src="https://github.com/user-attachments/assets/2f68531e-00cb-444c-bf8b-36bcd80b6da0" />
  ![Uploading image.png…]()

(This is what he looks like I know its amazing).

And Finnaly I learned INverse Kinematics with the animation rigging add on in unity It works by getting a postion and then the hand movs to that position.

This week was a great week for coding, Im pretty sure this is the best learning week I have ever delt with ever and a week where I learned the most.



*Disclaimer* AI was used. This is becasue I wanted it to teach me all of these concepts. For example ENUMS, I didnt know  how to use them until now, I did use some tutorials however, I found that using AI to teach me and tell me what to do better with my code was best. No Code was AI Generated/Copy and pasted, (Other than the debugging feature in Visual studio where it says ASK... To solve. 
