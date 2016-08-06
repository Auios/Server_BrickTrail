function BrickTrail_chatMessageAll(%message) {
	for(%i = 0; %i < clientGroup.getCount(); %i++) {
		%client = clientGroup.getObject(%i);
		%client.chatMessage(%message);
	}
}

function BrickTrail_cancelAllTrails() {
	for(%i = 0; %i < clientGroup.getCount(); %i++) {
		%client = clientGroup.getObject(%i);
		cancel(%client.BrickTrail_lp);
	}
}

function BrickTrail_createBrick(%this, %clr) {
	%pos = %this.player.getPosition();
	%blid = %this.getBLID();
	%brick = new fxDtsBrick() {
		datablock = brick1x1fdata;
		position = %pos;
		scale = "1 1 1";
		colorID = %clr;
		isPlanted=1;
		stackBL_ID = %blid;
	};
	%err = %brick.plant();
	if(%err > 0 && %err != 2) {
		%brick.delete();
		return;
	}
	%BrickG = "BrickGroup_" @ %blid; //BLID
	%BrickG.add(%brick);
	%brick.setTrusted(1);
	%brick.setColliding(false);
	%brick.setRayCasting(false);
}

function BrickTrail_trailLoop(%client) {
	BrickTrail_createBrick(%client, %client.currentColor);
	%client.BrickTrail_lp = schedule(60,0,BrickTrail_trailLoop,%client);
}

if(isPackage("BrickTrail"))
	deactivatePackage("BrickTrail");
package BrickTrail {
	function GameConnection::onDrop(%client) {
		cancel(%client.BrickTrail_lp);
		return parent::onDrop(%client);
	}

	function gameConnection::onDeath(%this,%obj,%killer,%type,%area) {
		cancel(%this.BrickTrail_lp);
		return parent::onDeath(%this,%obj,%killer,%type,%area);
	}
};
activatePackage(BrickTrail);
