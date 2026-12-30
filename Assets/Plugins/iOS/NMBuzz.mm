// Short vibrations. 0 soft, 1 light, 2 strong (two heavy taps, like a grab).
#import <UIKit/UIKit.h>

static void NMTap(UIImpactFeedbackStyle s, CGFloat power)
{
    UIImpactFeedbackGenerator *g = [[UIImpactFeedbackGenerator alloc] initWithStyle:s];
    [g prepare]; [g impactOccurredWithIntensity:power];
}

extern "C" void NMBuzz(int kind)
{
    dispatch_async(dispatch_get_main_queue(), ^{
        if (kind == 0) { NMTap(UIImpactFeedbackStyleMedium, 0.8); return; }
        if (kind == 1) { NMTap(UIImpactFeedbackStyleLight, 1.0); return; }
        NMTap(UIImpactFeedbackStyleHeavy, 1.0);
        for (int i = 1; i < 3; i++) dispatch_after(dispatch_time(DISPATCH_TIME_NOW, (int64_t)(i * 0.09 * NSEC_PER_SEC)), dispatch_get_main_queue(), ^{ NMTap(UIImpactFeedbackStyleHeavy, 1.0); });
    });
}
