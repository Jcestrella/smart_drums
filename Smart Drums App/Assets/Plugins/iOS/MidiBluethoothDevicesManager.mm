#import <CoreMIDI/CoreMIDI.h>
#import <CoreAudioKit/CoreAudioKit.h>

static MIDIClientRef midiClient = 0;

void MyMIDINotifyProc(const MIDINotification *message, void *refCon) {
    if(message->messageID==kMIDIMsgSetupChanged){
        ItemCount deviceCount=MIDIGetNumberOfDevices();
        bool deviceFound=false;
		static char deviceNameBuffer[128] = "UnknownDevice";

        for(ItemCount i=0;i<deviceCount;i++){
            MIDIDeviceRef dev=MIDIGetDevice(i);
            SInt32 isOffline=0;
            MIDIObjectGetIntegerProperty(dev,kMIDIPropertyOffline,&isOffline);
            if(isOffline==0){
				//Device is online
                deviceFound=true;
				
				//Get device name
				CFStringRef nameRef=NULL;
                OSStatus err=MIDIObjectGetStringProperty(dev,kMIDIPropertyName,&nameRef);
                if (err==noErr&&nameRef != NULL) {
                    //Converting to C string to be compatible with Unity.
                    CFStringGetCString(nameRef,deviceNameBuffer,sizeof(deviceNameBuffer),kCFStringEncodingUTF8);
                    CFRelease(nameRef);
                }
                break;
            }
        }

        if(deviceFound){
            UnitySendMessage("UIFlowController","OnBluetoothMidiConnected",deviceNameBuffer);
            
            dispatch_async(dispatch_get_main_queue(),^{
                [[[UIApplication sharedApplication].keyWindow rootViewController] dismissViewControllerAnimated:YES completion:nil];
            });
        }else{
			//Device is offline
            UnitySendMessage("UIFlowController","OnBluetoothMidiDisconnected",deviceNameBuffer);
        }
    }
}

extern "C" {
    void InitMIDISystem(void){
        if(midiClient == 0){
            MIDIClientCreate(CFSTR("UnityMIDIClient"),MyMIDINotifyProc,NULL,&midiClient);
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
