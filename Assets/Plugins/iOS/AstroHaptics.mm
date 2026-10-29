// Taptic Engine feedback for Haptics.cs. 0 = light, 1 = medium, 2 = heavy.
#import <UIKit/UIKit.h>

static UIImpactFeedbackGenerator *astroGenerators[3];

extern "C" void _AstroHaptic(int strength) {
	if (strength < 0) strength = 0;
	if (strength > 2) strength = 2;

	if (astroGenerators[strength] == nil) {
		UIImpactFeedbackStyle style = strength == 0 ? UIImpactFeedbackStyleLight
			: strength == 1 ? UIImpactFeedbackStyleMedium
			: UIImpactFeedbackStyleHeavy;
		astroGenerators[strength] = [[UIImpactFeedbackGenerator alloc] initWithStyle:style];
	}
	[astroGenerators[strength] impactOccurred];
	[astroGenerators[strength] prepare];
}
