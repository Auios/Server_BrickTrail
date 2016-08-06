# BrickTrail

A Blockland server add-on that leaves a trail of bricks behind you as you travel around the world. While your trail is on, it drops a 1x1 flat brick in your current paint color every 60 ms.

First released on Blockland Glass in August 2016.

![Red, yellow and green brick trails circling a player in a jeep](screenshot.webp)

## Commands

| Command | What it does |
| --- | --- |
| `/TrailStart` | Start your brick trail |
| `/TrailStop` | Stop your brick trail |
| `/TrailToggle` | Turn BrickTrail on or off for the whole server |
| `/TrailStopAll` | Stop every trail on the server |
| `/TrailPermission #` | Set who can start a trail (0–4, see below) |
| `/TrailHelp` | Show usage information in chat |

`/TrailToggle`, `/TrailStopAll` and `/TrailPermission` can be used by the host and super admins, or by anyone on a LAN server. Trails also stop when a player dies or leaves.

## Permission levels

| Level | Who can start a trail |
| --- | --- |
| 0 | Nobody (disabled) |
| 1 | Host only (default) |
| 2 | Super admins and up |
| 3 | Admins and up |
| 4 | Everyone |

## Installing

Clone or download this repo into `Blockland/Add-Ons/Server_BrickTrail`, then enable BrickTrail in the add-on list when you start a server.

## Credits

By Auios. Thanks to Eagle517 and Buddy for information, resources and assistance.
