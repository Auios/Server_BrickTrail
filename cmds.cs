function serverCmdTrailHelp(%client) {
	%client.chatMessage("\c3BrickTrail Information:");
	%client.chatMessage("\c6by \c3Auios");
	%client.chatMessage("\c6Current permission level: " @ $BrickTrail::PN[$BrickTrail::PermissionLevel] @ "(" @ $BrickTrail::PermissionLevel @ ")");
	%client.chatMessage("\c3/BrickTrail Commands:");
	%client.chatMessage("\c2/TrailStart \c6- Start brick trail");
	%client.chatMessage("\c2/TrailStop \c6- Stop brick trail");
	%client.chatMessage("\c2/TrailToggle \c6- Enables/Disables BrickTrail");
	%client.chatMessage("\c2/TrailStopAll \c6- Stops all trails in the server");
	%client.chatMessage("\c2/TrailPermission # \c6- Set BrickTrail server permission level #(0 - 4)");
	%client.chatMessage("\c2/TrailHelp \c6- Display information and usage on BrickTrail");
	%client.chatMessage("\c3/BrickTrail Permission Levels:");

	for(%i = 0; %i < 5; %i++) {
		%client.chatMessage("\c4" @ %i @ "\c6 - " @ $BrickTrail::PN[%i]);
	}
}

function serverCmdTrailStart(%client) {
	%valid = true;

	if($BrickTrail::PermissionLevel == 0)
		%valid = false;
	if($BrickTrail::PermissionLevel == 1 && !%client.isLocalConnection())
		%valid = false;
	if($BrickTrail::PermissionLevel == 2 && !%client.isLocalConnection() && !%client.isSuperAdmin)
		%valid = false;
	if($BrickTrail::PermissionLevel == 3 && !%client.isLocalConnection() && !(%client.isSuperAdmin || %client.isAdmin))
		%valid = false;

	if(!%valid) {
		%client.chatMessage("\c4BrickTrail restricted: \c0" @ $BrickTrail::PN[$BrickTrail::PermissionLevel]);
		return;
	}

	%client.chatMessage("\c3BrickTrail: \c6Enabled");
	BrickTrail_trailLoop(%client);
}

function serverCmdTrailStop(%client) {
	%client.chatMessage("\c3BrickTrail: \c6Disabled");
	cancel(%client.BrickTrail_lp);
}

function serverCmdTrailToggle(%client) {
	if(%client.isSuperAdmin || %client.getBLID() == getNumKeyID() || %client.isLocalConnection() || $Server::LAN) {
		if($BrickTrail::PermissionLevel != 0) {
			BrickTrail_chatMessageAll("\c6Disabled BrickTrail");
			$BrickTrail::PreviousPermissionLevel = $BrickTrail::PermissionLevel;
			$BrickTrail::PermissionLevel = 0; //Disabled for all
			BrickTrail_cancelAllTrails();
		} else {
			$BrickTrail::PermissionLevel = $BrickTrail::PreviousPermissionLevel;
			BrickTrail_chatMessageAll("\c6Enabled BrickTrail: \c2" @ $BrickTrail::PN[$BrickTrail::PermissionLevel]);
		}
	}
}

function serverCmdTrailStopAll(%client) {
	if(%client.isSuperAdmin || %client.getBLID() == getNumKeyID() || %client.isLocalConnection() || $Server::LAN) {
		BrickTrail_chatMessageAll("\c3" @ %client.name @ "\c6 stopped all trails!");
		BrickTrail_cancelAllTrails();
	}
}

function serverCmdTrailPermission(%client, %permissionArg) {
	if(%client.isSuperAdmin || %client.getBLID() == getNumKeyID() || %client.isLocalConnection() || $Server::LAN) {
		if(%permissionArg < 0 || %permissionArg > 4) {
			%client.chatMessage("\c3BrickTrail: \c0Invalid permission level!");
			return;
		}
		BrickTrail_chatMessageAll("\c3" @ %client.name @ "\c6 changed BrickTrail permission level to \c2" @ $BrickTrail::PN[%permissionArg] @ "\c6 (\c4" @ %permissionArg @ "\c6)");
		$BrickTrail::PermissionLevel = %permissionArg;
		BrickTrail_cancelAllTrails();
	}
}