string signal = "CRIMSON";
string response = "";

// TODO: Lag switch med kombinerte case-labels.
switch (signal)
{
    case "RED" or "CRIMSON" or "SCARLET":
        response = "Evacuate deck";
        break;

    case "AMBER" or "YELLOW":
        response = "Prepare crew";
        break;

    case "GREEN":
        response = "No emergency";
        break;

    default:
        response = "Unknown signal";
        break;

}

System.Console.WriteLine(response);