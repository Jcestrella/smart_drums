#import <CoreMIDI/CoreMIDI.h>
#import <CoreAudioKit/CoreAudioKit.h>

static MIDIClientRef midiClient = 0;

extern "C" {
    void InitMIDISystem(void){
        if(midiClient == 0){
            MIDIClientCreate(CFSTR("UnityMIDIClient"), NULL, NULL, &midiClient);
        }
    }

    void OpenBluetoothPairing(void) {
        dispatch_async(dispatch_get_main_queue(), ^{
            UIViewController *rootVC=[UIApplication sharedApplication].keyWindow.rootViewController;
            if(rootVC){
                CABTMIDICentralViewController *btVC=[[CABTMIDICentralViewController alloc] init];
                [rootVC presentViewController:btVC animated:YES completion:nil];
            }
        });
    }
}
