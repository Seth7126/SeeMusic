using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Net.Sockets
{
	// Token: 0x02000257 RID: 599
	[OriginalName("System.dll", "System.Net.Sockets", "IOControlCode")]
	public enum IOControlCode : long
	{
		// Token: 0x04001CB7 RID: 7351
		AsyncIO = 2147772029L,
		// Token: 0x04001CB8 RID: 7352
		NonBlockingIO,
		// Token: 0x04001CB9 RID: 7353
		DataToRead = 1074030207L,
		// Token: 0x04001CBA RID: 7354
		OobDataRead = 1074033415L,
		// Token: 0x04001CBB RID: 7355
		AssociateHandle = 2281701377L,
		// Token: 0x04001CBC RID: 7356
		EnableCircularQueuing = 671088642L,
		// Token: 0x04001CBD RID: 7357
		Flush = 671088644L,
		// Token: 0x04001CBE RID: 7358
		GetBroadcastAddress = 1207959557L,
		// Token: 0x04001CBF RID: 7359
		GetExtensionFunctionPointer = 3355443206L,
		// Token: 0x04001CC0 RID: 7360
		GetQos,
		// Token: 0x04001CC1 RID: 7361
		GetGroupQos,
		// Token: 0x04001CC2 RID: 7362
		MultipointLoopback = 2281701385L,
		// Token: 0x04001CC3 RID: 7363
		MulticastScope,
		// Token: 0x04001CC4 RID: 7364
		SetQos,
		// Token: 0x04001CC5 RID: 7365
		SetGroupQos,
		// Token: 0x04001CC6 RID: 7366
		TranslateHandle = 3355443213L,
		// Token: 0x04001CC7 RID: 7367
		RoutingInterfaceQuery = 3355443220L,
		// Token: 0x04001CC8 RID: 7368
		RoutingInterfaceChange = 2281701397L,
		// Token: 0x04001CC9 RID: 7369
		AddressListQuery = 1207959574L,
		// Token: 0x04001CCA RID: 7370
		AddressListChange = 671088663L,
		// Token: 0x04001CCB RID: 7371
		QueryTargetPnpHandle = 1207959576L,
		// Token: 0x04001CCC RID: 7372
		NamespaceChange = 2281701401L,
		// Token: 0x04001CCD RID: 7373
		AddressListSort = 3355443225L,
		// Token: 0x04001CCE RID: 7374
		ReceiveAll = 2550136833L,
		// Token: 0x04001CCF RID: 7375
		ReceiveAllMulticast,
		// Token: 0x04001CD0 RID: 7376
		ReceiveAllIgmpMulticast,
		// Token: 0x04001CD1 RID: 7377
		KeepAliveValues,
		// Token: 0x04001CD2 RID: 7378
		AbsorbRouterAlert,
		// Token: 0x04001CD3 RID: 7379
		UnicastInterface,
		// Token: 0x04001CD4 RID: 7380
		LimitBroadcasts,
		// Token: 0x04001CD5 RID: 7381
		BindToInterface,
		// Token: 0x04001CD6 RID: 7382
		MulticastInterface,
		// Token: 0x04001CD7 RID: 7383
		AddMulticastGroupOnInterface,
		// Token: 0x04001CD8 RID: 7384
		DeleteMulticastGroupFromInterface
	}
}
