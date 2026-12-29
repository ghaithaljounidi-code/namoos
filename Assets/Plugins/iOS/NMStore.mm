// Direct App Store purchases for Namoos. No third-party code, nothing is sent anywhere except to Apple.
#import <Foundation/Foundation.h>
#import <StoreKit/StoreKit.h>

extern "C" void UnitySendMessage(const char *obj, const char *method, const char *msg);

static void NMSend(NSString *s)
{
    dispatch_async(dispatch_get_main_queue(), ^{ UnitySendMessage("NamoosStore", "OnStoreEvent", [s UTF8String]); });
}

@interface NMStoreObserver : NSObject <SKProductsRequestDelegate, SKPaymentTransactionObserver>
@property (nonatomic, strong) NSSet<NSString *> *ids;
@property (nonatomic, strong) NSMutableDictionary<NSString *, SKProduct *> *products;
@property (nonatomic, strong) NSMutableDictionary<NSString *, SKPaymentTransaction *> *open;
@property (nonatomic, strong) SKProductsRequest *request;
@end

@implementation NMStoreObserver

- (void)load
{
    if (self.request != nil) return;
    self.request = [[SKProductsRequest alloc] initWithProductIdentifiers:self.ids];
    self.request.delegate = self;
    [self.request start];
}

- (void)productsRequest:(SKProductsRequest *)request didReceiveResponse:(SKProductsResponse *)response
{
    dispatch_async(dispatch_get_main_queue(), ^{
        self.request = nil;
        for (SKProduct *p in response.products)
        {
            NSNumberFormatter *f = [[NSNumberFormatter alloc] init];
            f.numberStyle = NSNumberFormatterCurrencyStyle;
            f.locale = p.priceLocale;
            self.products[p.productIdentifier] = p;
            NMSend([NSString stringWithFormat:@"price|%@|%@", p.productIdentifier, [f stringFromNumber:p.price]]);
        }
    });
}

- (void)request:(SKRequest *)request didFailWithError:(NSError *)error
{
    dispatch_async(dispatch_get_main_queue(), ^{ self.request = nil; });
}

- (void)paymentQueue:(SKPaymentQueue *)queue updatedTransactions:(NSArray<SKPaymentTransaction *> *)transactions
{
    for (SKPaymentTransaction *t in transactions)
    {
        NSString *pid = t.payment.productIdentifier;
        switch (t.transactionState)
        {
            case SKPaymentTransactionStatePurchased:
            {
                // Finished only after the game has saved the coins (NMStore_Finish).
                NSString *tid = t.transactionIdentifier ?: @"";
                self.open[tid] = t;
                NMSend([NSString stringWithFormat:@"bought|%@|%@", pid, tid]);
                break;
            }
            case SKPaymentTransactionStateFailed:
                [queue finishTransaction:t];
                NMSend(t.error.code == SKErrorPaymentCancelled ? @"cancel||" : @"failed||");
                break;
            case SKPaymentTransactionStateRestored:
                NMSend([NSString stringWithFormat:@"restored|%@|", pid]);
                [queue finishTransaction:t];
                break;
            case SKPaymentTransactionStateDeferred:
                NMSend(@"wait||"); // Ask to Buy: waiting for a parent
                break;
            default:
                break;
        }
    }
}

- (void)paymentQueueRestoreCompletedTransactionsFinished:(SKPaymentQueue *)queue { NMSend(@"restoredone||"); }
- (void)paymentQueue:(SKPaymentQueue *)queue restoreCompletedTransactionsFailedWithError:(NSError *)error { NMSend(error.code == SKErrorPaymentCancelled ? @"cancel||" : @"notready||"); }

@end

static NMStoreObserver *nm = nil;

extern "C" void NMStore_Init(const char *csv)
{
    if (nm == nil)
    {
        nm = [[NMStoreObserver alloc] init];
        nm.products = [NSMutableDictionary dictionary];
        nm.open = [NSMutableDictionary dictionary];
        nm.ids = [NSSet setWithArray:[[NSString stringWithUTF8String:csv] componentsSeparatedByString:@","]];
        [[SKPaymentQueue defaultQueue] addTransactionObserver:nm];
    }
    [nm load];
}

extern "C" void NMStore_Buy(const char *pid)
{
    SKProduct *p = nm.products[[NSString stringWithUTF8String:pid]];
    if (![SKPaymentQueue canMakePayments]) { NMSend(@"off||"); return; }
    if (p == nil) { [nm load]; NMSend(@"notready||"); return; }
    [[SKPaymentQueue defaultQueue] addPayment:[SKPayment paymentWithProduct:p]];
}

extern "C" void NMStore_Finish(const char *tid)
{
    NSString *k = [NSString stringWithUTF8String:tid];
    SKPaymentTransaction *t = nm.open[k];
    if (t != nil)
    {
        [[SKPaymentQueue defaultQueue] finishTransaction:t];
        [nm.open removeObjectForKey:k];
    }
}

extern "C" void NMStore_Restore() { [[SKPaymentQueue defaultQueue] restoreCompletedTransactions]; }
