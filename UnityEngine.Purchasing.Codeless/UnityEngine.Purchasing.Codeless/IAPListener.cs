using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine.Events;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000017 RID: 23
	public class IAPListener : MonoBehaviour
	{
		// Token: 0x060000D2 RID: 210 RVA: 0x00005BB4 File Offset: 0x00003DB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177566, XrefRangeEnd = 1177579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IAPListener.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00005BF8 File Offset: 0x00003DF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177579, XrefRangeEnd = 1177587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IAPListener.NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00005C3C File Offset: 0x00003E3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177587, XrefRangeEnd = 1177590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IAPListener.NativeMethodInfoPtr_ProcessPurchase_Public_PurchaseProcessingResult_PurchaseEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00005CA4 File Offset: 0x00003EA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177590, XrefRangeEnd = 1177594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPurchaseFailed(Product product, PurchaseFailureReason reason)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref reason;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IAPListener.NativeMethodInfoPtr_OnPurchaseFailed_Public_Void_Product_PurchaseFailureReason_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00005D10 File Offset: 0x00003F10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177594, XrefRangeEnd = 1177598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPurchaseFailed(Product product, PurchaseFailureDescription description)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(description);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IAPListener.NativeMethodInfoPtr_OnPurchaseFailed_Public_Void_Product_PurchaseFailureDescription_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00005D84 File Offset: 0x00003F84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177598, XrefRangeEnd = 1177599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IAPListener()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IAPListener>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IAPListener.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00005DD0 File Offset: 0x00003FD0
		// Note: this type is marked as 'beforefieldinit'.
		static IAPListener()
		{
			Il2CppClassPointerStore<IAPListener>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Codeless.dll", "UnityEngine.Purchasing", "IAPListener");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IAPListener>.NativeClassPtr);
			IAPListener.NativeFieldInfoPtr_consumePurchase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IAPListener>.NativeClassPtr, "consumePurchase");
			IAPListener.NativeFieldInfoPtr_dontDestroyOnLoad = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IAPListener>.NativeClassPtr, "dontDestroyOnLoad");
			IAPListener.NativeFieldInfoPtr_onProductsFetched = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IAPListener>.NativeClassPtr, "onProductsFetched");
			IAPListener.NativeFieldInfoPtr_onPurchaseComplete = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IAPListener>.NativeClassPtr, "onPurchaseComplete");
			IAPListener.NativeFieldInfoPtr_onPurchaseFailed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IAPListener>.NativeClassPtr, "onPurchaseFailed");
			IAPListener.NativeFieldInfoPtr_onPurchaseDetailedFailedEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IAPListener>.NativeClassPtr, "onPurchaseDetailedFailedEvent");
			IAPListener.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAPListener>.NativeClassPtr, 100663389);
			IAPListener.NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAPListener>.NativeClassPtr, 100663390);
			IAPListener.NativeMethodInfoPtr_ProcessPurchase_Public_PurchaseProcessingResult_PurchaseEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAPListener>.NativeClassPtr, 100663391);
			IAPListener.NativeMethodInfoPtr_OnPurchaseFailed_Public_Void_Product_PurchaseFailureReason_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAPListener>.NativeClassPtr, 100663392);
			IAPListener.NativeMethodInfoPtr_OnPurchaseFailed_Public_Void_Product_PurchaseFailureDescription_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAPListener>.NativeClassPtr, 100663393);
			IAPListener.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAPListener>.NativeClassPtr, 100663394);
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00002778 File Offset: 0x00000978
		public IAPListener(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000DA RID: 218 RVA: 0x00005EF0 File Offset: 0x000040F0
		// (set) Token: 0x060000DB RID: 219 RVA: 0x00005F18 File Offset: 0x00004118
		public unsafe bool consumePurchase
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IAPListener.NativeFieldInfoPtr_consumePurchase);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IAPListener.NativeFieldInfoPtr_consumePurchase)) = value;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000DC RID: 220 RVA: 0x00005F3C File Offset: 0x0000413C
		// (set) Token: 0x060000DD RID: 221 RVA: 0x00005F64 File Offset: 0x00004164
		public unsafe bool dontDestroyOnLoad
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IAPListener.NativeFieldInfoPtr_dontDestroyOnLoad);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IAPListener.NativeFieldInfoPtr_dontDestroyOnLoad)) = value;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000DE RID: 222 RVA: 0x00005F88 File Offset: 0x00004188
		// (set) Token: 0x060000DF RID: 223 RVA: 0x00005FBC File Offset: 0x000041BC
		public unsafe IAPListener.OnProductsFetchedEvent onProductsFetched
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IAPListener.NativeFieldInfoPtr_onProductsFetched);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IAPListener.OnProductsFetchedEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IAPListener.NativeFieldInfoPtr_onProductsFetched), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000E0 RID: 224 RVA: 0x00005FE4 File Offset: 0x000041E4
		// (set) Token: 0x060000E1 RID: 225 RVA: 0x00006018 File Offset: 0x00004218
		public unsafe IAPListener.OnPurchaseCompletedEvent onPurchaseComplete
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IAPListener.NativeFieldInfoPtr_onPurchaseComplete);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IAPListener.OnPurchaseCompletedEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IAPListener.NativeFieldInfoPtr_onPurchaseComplete), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000E2 RID: 226 RVA: 0x00006040 File Offset: 0x00004240
		// (set) Token: 0x060000E3 RID: 227 RVA: 0x00006074 File Offset: 0x00004274
		public unsafe IAPListener.OnPurchaseFailedEvent onPurchaseFailed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IAPListener.NativeFieldInfoPtr_onPurchaseFailed);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IAPListener.OnPurchaseFailedEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IAPListener.NativeFieldInfoPtr_onPurchaseFailed), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000E4 RID: 228 RVA: 0x0000609C File Offset: 0x0000429C
		// (set) Token: 0x060000E5 RID: 229 RVA: 0x000060D0 File Offset: 0x000042D0
		public unsafe IAPListener.OnPurchaseDetailedFailedEvent onPurchaseDetailedFailedEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IAPListener.NativeFieldInfoPtr_onPurchaseDetailedFailedEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IAPListener.OnPurchaseDetailedFailedEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IAPListener.NativeFieldInfoPtr_onPurchaseDetailedFailedEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400008D RID: 141
		private static readonly IntPtr NativeFieldInfoPtr_consumePurchase;

		// Token: 0x0400008E RID: 142
		private static readonly IntPtr NativeFieldInfoPtr_dontDestroyOnLoad;

		// Token: 0x0400008F RID: 143
		private static readonly IntPtr NativeFieldInfoPtr_onProductsFetched;

		// Token: 0x04000090 RID: 144
		private static readonly IntPtr NativeFieldInfoPtr_onPurchaseComplete;

		// Token: 0x04000091 RID: 145
		private static readonly IntPtr NativeFieldInfoPtr_onPurchaseFailed;

		// Token: 0x04000092 RID: 146
		private static readonly IntPtr NativeFieldInfoPtr_onPurchaseDetailedFailedEvent;

		// Token: 0x04000093 RID: 147
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x04000094 RID: 148
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

		// Token: 0x04000095 RID: 149
		private static readonly IntPtr NativeMethodInfoPtr_ProcessPurchase_Public_PurchaseProcessingResult_PurchaseEventArgs_0;

		// Token: 0x04000096 RID: 150
		private static readonly IntPtr NativeMethodInfoPtr_OnPurchaseFailed_Public_Void_Product_PurchaseFailureReason_0;

		// Token: 0x04000097 RID: 151
		private static readonly IntPtr NativeMethodInfoPtr_OnPurchaseFailed_Public_Void_Product_PurchaseFailureDescription_0;

		// Token: 0x04000098 RID: 152
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000018 RID: 24
		[Serializable]
		public class OnProductsFetchedEvent : UnityEvent<ProductCollection>
		{
			// Token: 0x060000E6 RID: 230 RVA: 0x000060F8 File Offset: 0x000042F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177554, XrefRangeEnd = 1177557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnProductsFetchedEvent()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IAPListener.OnProductsFetchedEvent>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IAPListener.OnProductsFetchedEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000E7 RID: 231 RVA: 0x00006143 File Offset: 0x00004343
			// Note: this type is marked as 'beforefieldinit'.
			static OnProductsFetchedEvent()
			{
				Il2CppClassPointerStore<IAPListener.OnProductsFetchedEvent>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<IAPListener>.NativeClassPtr, "OnProductsFetchedEvent");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IAPListener.OnProductsFetchedEvent>.NativeClassPtr);
				IAPListener.OnProductsFetchedEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAPListener.OnProductsFetchedEvent>.NativeClassPtr, 100663395);
			}

			// Token: 0x060000E8 RID: 232 RVA: 0x00006177 File Offset: 0x00004377
			public OnProductsFetchedEvent(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000099 RID: 153
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000019 RID: 25
		[Serializable]
		public class OnPurchaseCompletedEvent : UnityEvent<Product>
		{
			// Token: 0x060000E9 RID: 233 RVA: 0x00006180 File Offset: 0x00004380
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177557, XrefRangeEnd = 1177560, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnPurchaseCompletedEvent()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IAPListener.OnPurchaseCompletedEvent>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IAPListener.OnPurchaseCompletedEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000EA RID: 234 RVA: 0x000061CB File Offset: 0x000043CB
			// Note: this type is marked as 'beforefieldinit'.
			static OnPurchaseCompletedEvent()
			{
				Il2CppClassPointerStore<IAPListener.OnPurchaseCompletedEvent>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<IAPListener>.NativeClassPtr, "OnPurchaseCompletedEvent");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IAPListener.OnPurchaseCompletedEvent>.NativeClassPtr);
				IAPListener.OnPurchaseCompletedEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAPListener.OnPurchaseCompletedEvent>.NativeClassPtr, 100663396);
			}

			// Token: 0x060000EB RID: 235 RVA: 0x0000315B File Offset: 0x0000135B
			public OnPurchaseCompletedEvent(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400009A RID: 154
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200001A RID: 26
		[Serializable]
		public class OnPurchaseFailedEvent : UnityEvent<Product, PurchaseFailureReason>
		{
			// Token: 0x060000EC RID: 236 RVA: 0x00006200 File Offset: 0x00004400
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177560, XrefRangeEnd = 1177563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnPurchaseFailedEvent()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IAPListener.OnPurchaseFailedEvent>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IAPListener.OnPurchaseFailedEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000ED RID: 237 RVA: 0x0000624B File Offset: 0x0000444B
			// Note: this type is marked as 'beforefieldinit'.
			static OnPurchaseFailedEvent()
			{
				Il2CppClassPointerStore<IAPListener.OnPurchaseFailedEvent>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<IAPListener>.NativeClassPtr, "OnPurchaseFailedEvent");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IAPListener.OnPurchaseFailedEvent>.NativeClassPtr);
				IAPListener.OnPurchaseFailedEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAPListener.OnPurchaseFailedEvent>.NativeClassPtr, 100663397);
			}

			// Token: 0x060000EE RID: 238 RVA: 0x00005A6F File Offset: 0x00003C6F
			public OnPurchaseFailedEvent(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400009B RID: 155
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200001B RID: 27
		[Serializable]
		public class OnPurchaseDetailedFailedEvent : UnityEvent<Product, PurchaseFailureDescription>
		{
			// Token: 0x060000EF RID: 239 RVA: 0x00006280 File Offset: 0x00004480
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177563, XrefRangeEnd = 1177566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnPurchaseDetailedFailedEvent()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IAPListener.OnPurchaseDetailedFailedEvent>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IAPListener.OnPurchaseDetailedFailedEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000F0 RID: 240 RVA: 0x000062CB File Offset: 0x000044CB
			// Note: this type is marked as 'beforefieldinit'.
			static OnPurchaseDetailedFailedEvent()
			{
				Il2CppClassPointerStore<IAPListener.OnPurchaseDetailedFailedEvent>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<IAPListener>.NativeClassPtr, "OnPurchaseDetailedFailedEvent");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IAPListener.OnPurchaseDetailedFailedEvent>.NativeClassPtr);
				IAPListener.OnPurchaseDetailedFailedEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAPListener.OnPurchaseDetailedFailedEvent>.NativeClassPtr, 100663398);
			}

			// Token: 0x060000F1 RID: 241 RVA: 0x00003263 File Offset: 0x00001463
			public OnPurchaseDetailedFailedEvent(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400009C RID: 156
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
