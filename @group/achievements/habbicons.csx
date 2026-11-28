/// @name Habbicons AFK
/// @group Achievements
/// @desc Automatically trigger Habbicons for achievement progression.
/// @author 976mrtn
/// @scripter 1.0.0-beta.133

// Achievement: ACH_HabbiconUsed

// Set your Habbicon ID (default: 28).
// Use the packet logger to find TriggerHabbicon.
int habbiconId = 28;

// Delay between each trigger (milliseconds).
int delay = 250;

long count = 0;
var trigger = Out["TriggerHabbicon"];

while (Run) {
  Send(trigger, habbiconId);

  if (++count % 10 == 0) {
    Status(count);
  }

  Delay(delay);
}
