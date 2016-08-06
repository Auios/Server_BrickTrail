//BrickTrailReload
$BrickTrail::Path = filePath(ExpandFilename("./server.cs"))@"/";

//Permission levels:
$BrickTrail::PN[0] = "Disabled for all";	//0		Disabled for all
$BrickTrail::PN[1] = "Host only";			//1		Host only
$BrickTrail::PN[2] = "Super Admin+ only";	//2		SA+ only
$BrickTrail::PN[3] = "Admin+ only";		//3		A+ only
$BrickTrail::PN[4] = "Everyone";			//4		Everyone

if(!$BrickTrail::PermissionLevel)
	$BrickTrail::PermissionLevel = 1;

if(!$BrickTrail::PreviousPermissionLevel)
	$BrickTrail::PreviousPermissionLevel = 1;

exec("./core.cs");
exec("./cmds.cs");

//Reload command for debugging purposes
function serverCmdBrickTrailReload(%client) {
	if(%client.getBLID() == getNumKeyID() || %client.isLocalConnection() || $Server::LAN) {
		messageAll('', '\c3Reloading BrickTrail');
		exec("./server.cs");
		
		%patt = $BrickTrail::Path@"*.cs";
		%file = findFirstFile(%patt);
		while(%file !$= "") {
			%succ = compile(%file);
			if(!%succ)
				messageAll('', '\c0Bad \c6| %1', %file);
			
			%file = findNextFile(%patt);
		}

		BrickTrail_cancelAllTrails();
	}
}