# Changelog

## 1.3.1

### Tweaks

### Miscellaneous

#### Experimental Perks

> **Bleeding Edge**  
> \- Now is able to convert stamina into health

> **The Brink**  
> \- Now inflicts two stacks of Peripheral Whiplash on transmutation

#### Standard Perks

> **Catalytic Membrane**  
> \- Description now correctly lists that it reduces stamina  
> \- Now grants a random permanent buff whenever the player gains a perk  
> \- Fixed it failing to duplicate perks

> **Maladaptive Chitin**  
> \- Now reflects 50% of damage dealt as opposed to dealing flat damage (Enemies in Core were all trivialised by this perk)

#### Combination Perks

> **Augmented Armory**  
> \- Fixed a bug where swapping a firearm between hands or dropping a firearm would reload it for free

#### Debuffs

> **Peripheral Whiplash**  
> \- Severity reduced  
> \- Duration reduced

Updated some descriptions  
Hints will be given for Combination perks  
Changed a lot of names and flavour texts

## 1.3.0

### Additions

**Combination Perks** introduced

> **Polarity Shift** (Perk, Experimental)
> **Proprioceptive Drift** (Perk, Combination)

### Tweaks

#### Experimental Perks

> **The Brink**
> \- Retooled to better fit the theme of Periphery Delta  
> \- Removed the ability to grant perks  
> \- Nicer messages  
> \- More powerful items are now gated behind transmutation using a prerequisite item  
> \- Added more effects  
> \- Items spawned from The Brink have halved buff durations  
> \- No longer kills  
> \- Spawned items have no value at recyclers

#### Standard Perks

> **Streamlining**  
> \- No longer stacks to 3  
> \- Air control buff reduced to 40%.

> **Suppressive Fire**  
> \- Renamed to **Augmented Armory**  
> \- Fully automatic firearms should now work with the Flashgun  
> \- Fixed a bug where automatic fire was far far faster than intended  
> \- Now reduces movement penalties from Weighed Down  
> \- Now increases most projectile weapons' magazine size by 50% (old ammo conservation behaviour can be toggled in the Config)  
> \- Removed from Upgrade Consoles; now is a Combination Perk

#### Debuffs

> **Faustian Backlash**  
> \- Renamed to **Peripheral Whiplash**  
> \- Debuff potency increased  
> \- Now has a limited duration per stack  
> \- Stacks will speed up the Mass  
> \- Severity is reduced if the player has Peripheral Binding or Peripheral Dosing

### Miscellaneous

Removed **Comboed**  
Mod should now mostly work with the Core update  
Most experimental perks are now properly tagged to work with the new Experimental Perk Machine selection method (does not apply if using Dedicated Perk Page)  
Fixed a bug where the Dedicated Perk Page did not exclude already seen perks when rerolling  
Rewrote double jump and jump detection  
Made it more obvious if you synthesized a combination perk  
**Combination Perks** now have special coloured titles and headings

## 1.2.8

### Additions

> **Maladaptive Chitin** (Perk, Standard)

### Tweaks

#### Bindings

> **Comboed**  
> \- Actually works now. Sorry.

#### Standard Perks

> **Suppressive Fire**  
> \- Fixed a bug where ammo conservation was slightly less common than expected

### Miscellaneous

Hopefully fixed more perk descriptions from showing "?%"

## 1.2.7

### Additions

> **Streamlining** (Perk, Standard)

Added a configurable option to generate a dedicated perk choice as opposed to adding the perks to the vanilla pool  
Added a configurable option to offer an additional standard perk at the Upgrade Console in Interlude: Evacuation

### Tweaks

#### Bindings

> **Comboed**  
> \- Most debuffs potency increased

#### Experimental Perks

> **The Brink**  
> \- Switched from subtitles to a far more obvious message  
> \- Death from avarice is delayed slightly  
> \- Channel time reduced  
> \- Can now grant minor Rho perks

#### Standard Perks

> **Deadeye**  
> \- Renamed to **Suppressive Fire**  
> \- Now enables automatic fire on the Handgun  
> \- Fire rate and reload speed increase decreased  
> \- Adjusted ammo conservation chance mechanism to prevent a bug where the gun would appear empty despite still having ammunition

> **Peripheral Dosing**  
> \- Tweaked the overlay effect to be less intense when taking **Cachexic Instinct**

#### Debuffs

> **Faustian Backlash**  
> \- Debuffs per stack increased  
> \- Scaling adjusted  
> \- ~~Now has stats in the description~~ I forgot this! will fix next update

### Miscellaneous

Default perk weight increased to 3  
Cici's Trinket and Binding Framework is now hopefully a proper soft dependency  
Moved all Experimental Perks to the Trinket section to fit all vanilla perks (Trinket & Binding Framework only)

## 1.2.6

### Additions

> **Deadeye** (Perk, Standard)

### Tweaks

#### Bindings

> **Butterfingers**  
> \- Should now actually drop items  
> \- Should now properly exclude the Hammer  
> \- Fixed a bug where it would simply just delete items

> **Osteoporosis**  
> \- Drains less stamina while sprinting

#### Experimental Perks

> **The Brink**  
> \- Tweaked weighting of items to be more generous

#### Standard Perks

> **Cachexic Instinct**  
> \- Cost increased to 10 roaches

> **Dividends**  
> \- Cost increased to 10 roaches  
> \- Scaling adjusted

> **Inhibitor**  
> \- Renamed to **Catalytic Membrane**

> **Peripheral Dosing**  
> \- Base duration of reduced gravity increased

#### Debuffs

> **Faustian Backlash**  
> \- Debuffs per stack increased  
> \- Scaling adjusted

### Miscellaneous

Descriptions should now work properly in Upgrade Consoles  
Fixed a bug where multiple perks were using the same buff IDs

## 1.2.5

### Miscellaneous

Fixed some inaccurate descriptions  
Might have patched a bug preventing the useperk command from running?

## 1.2.4

### Additions

Some perks now have actual numerical descriptions ingame. No more vagueposting!

### Tweaks

#### Bindings

> **Osteoporosis**  
> \- Drains twice as much stamina while sprinting  
> \- Sprinting stamina drain now scales with stacks

#### Experimental Perks

> **Bleeding Edge**  
> \- Health drain now scales with stacks  
> \- Stamina regeneration increased, now scales with stacks

> **Deja Vu**  
> \- Scaling has been altered

> **The Brink**  
> \- Fixed circular dependency that prevented item spawning  
> \- Weighted pool implemented

#### Standard Perks

> **Cachexic Instinct**  
> \- No longer prolongs buffs  
> \- Now slightly reduces buff duration so that it isn't just a better version of **Metabolic Stasis**

> **Dividends**  
> \- Base chance is now configurable (default: 40%)  
> \- Scaling has been altered

> **Inhibitor**  
> \- Now properly only applies the stamina debuff on the first stack

> **Peripheral Dosing**  
> \- Now properly increases its own spawn chance if **Peripheral Binding** is owned, rather than if it was already owned  
> \- Duration of gravity buff is increased with additional stacks

### Miscellaneous

## 1.2.3

### Additions

> **Butterfingers** (Binding)  
> **Peripheral Dosing** (Perk, Standard)

### Tweaks

#### Bindings

> **Comboed**  
> \- Range decrease reduced

> **Osteoporosis**  
> \- Drains twice as much stamina while sprinting

#### Experimental Perks

> **Deja Vu**  
> \- Base consumable duplication chance increased to 33%  
> \- Reduces inventory capacity by 1 per stack

> **The Brink**  
> \- Attempting to extort more than was agreed will forfeit your soul

#### Standard Perks

> **Cachexic Instinct**  
> \- Now costs 8 roaches

> **Dividends**  
> \- Now costs 5 roaches

> **Inhibitor**  
> \- Now costs 10 roaches

#### Debuffs

> **Faustian Backlash**  
> \- Maximum stacks reduced to 5  
> \- Debuffs per stack reduced

### Miscellaneous

Experimental Perks now have coloured text in their descriptions  
Some flavour texts have been updated  
Reformatted this entire changelog

## 1.2.2

### Additions

> **The Brink** (Perk, Experimental)  
> **Faustian Backlash** (Debuff)

Configuration options added for Inhibitor and Deja Vu to modify behaviour  
Config options added for base perk weight in Upgrade Console

### Tweaks

#### Standard Perks

> **Dividends**  
> \- Will no longer spawn in Endless runs with Unlimited Roaches enabled

> **Inhibitor**  
> \- First stack will reduce maximum stamina

## 1.2.1

### Tweaks

#### Standard Perks

> **Dividends**  
> \- Now refunds a portion of roaches spent at vending machines  
> \- Maximum stacks reduced to 5  
> \- Now costs 3 roaches

> **Inhibitor**  
> \- Fixed issues regarding spawning

## 1.2.0

### Tweaks

#### Bindings

> **Comboed**  
> \- Taking damage will now reduce your reach  
> \- Taking damage will throw you into the air  
> \- Removed the damage threshold required for the effect to trigger

> **Osteoporosis**  
> \- Most stats have been reduced  
> \- Original penalties have been moved to a new variant (Unnerfed)  
> \- Gives two pill bottles at the start of a run

#### Experimental Perks

> **Deja Vu**  
> \- No longer consumes itself when creating duplicate consumables  
> \- No longer guarantees duplication of an object  
> \- Maximum stacks reduced to 3

#### Standard Perks

> **Cachexic Instinct**  
> \- Now slightly increases buff duration when held

> **Inhibitor**  
> \- Maximum stacks increased to 3  
> \- Gaining additional stacks will repeat the initial effect  
> \- Can no longer duplicate Trinkets or Bindings by default  
> \- Will no longer spawn if you have less than one valid perk, trinket or binding to duplicate  
> \- Will appear more often if you have precisely one non-trinket, non-binding perk
> \- Price tag removed

### Miscellaneous

Perk descriptions slightly updated

## 1.1.2

### Miscellaneous

Some perks now have costs  
Perks can show up in Upgrade Consoles

## 1.1.1

### Additions

> **Cachexic Instinct** (Perk, Standard)  
> **Inhibitor** (Perk, Standard)

## 1.1.0

### Additions

> **Comboed** (Binding)  
> **Bleeding Edge** (Perk, Experimental)  
> **False Memory** (Perk, Experimental)  
> **Dividends** (Perk, Standard)

### Tweaks

#### Bindings

> **Osteoporosis**  
> \- No longer drains health when jumping  
> \- Causes sprinting to drain stamina

### Miscellaneous

Spent a bunch of time doing markdown editing because I'm incompetent and my formatter keeps erasing all the whitespace.

## 1.0.1

### Miscellaneous

Fixed an incorrect description. I am a fool...

## 1.0.0

### Miscellaneous

Initial release.
