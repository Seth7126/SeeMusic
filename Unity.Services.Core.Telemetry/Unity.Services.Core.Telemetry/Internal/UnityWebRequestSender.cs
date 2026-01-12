using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;
using UnityEngine.Networking;

namespace Unity.Services.Core.Telemetry.Internal
{
	// Token: 0x02000022 RID: 34
	public class UnityWebRequestSender : global::Il2CppSystem.Object
	{
		// Token: 0x06000112 RID: 274 RVA: 0x000070B8 File Offset: 0x000052B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1169069, XrefRangeEnd = 1169083, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SendRequest(UnityWebRequest request, Action<WebRequest> callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(request);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequestSender.NativeMethodInfoPtr_SendRequest_Public_Virtual_Final_New_Void_UnityWebRequest_Action_1_WebRequest_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000113 RID: 275 RVA: 0x0000712C File Offset: 0x0000532C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1169083, XrefRangeEnd = 1169092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static WebRequest Simplify(UnityWebRequest webRequest)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(webRequest);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequestSender.NativeMethodInfoPtr_Simplify_Private_Static_WebRequest_UnityWebRequest_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new WebRequest(intPtr);
			}
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00007180 File Offset: 0x00005380
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnityWebRequestSender()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityWebRequestSender>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequestSender.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000115 RID: 277 RVA: 0x000071CC File Offset: 0x000053CC
		// Note: this type is marked as 'beforefieldinit'.
		static UnityWebRequestSender()
		{
			Il2CppClassPointerStore<UnityWebRequestSender>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Telemetry.dll", "Unity.Services.Core.Telemetry.Internal", "UnityWebRequestSender");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityWebRequestSender>.NativeClassPtr);
			UnityWebRequestSender.NativeMethodInfoPtr_SendRequest_Public_Virtual_Final_New_Void_UnityWebRequest_Action_1_WebRequest_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequestSender>.NativeClassPtr, 100663401);
			UnityWebRequestSender.NativeMethodInfoPtr_Simplify_Private_Static_WebRequest_UnityWebRequest_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequestSender>.NativeClassPtr, 100663402);
			UnityWebRequestSender.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequestSender>.NativeClassPtr, 100663403);
		}

		// Token: 0x06000116 RID: 278 RVA: 0x000022DB File Offset: 0x000004DB
		public UnityWebRequestSender(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040000A3 RID: 163
		private static readonly IntPtr NativeMethodInfoPtr_SendRequest_Public_Virtual_Final_New_Void_UnityWebRequest_Action_1_WebRequest_0;

		// Token: 0x040000A4 RID: 164
		private static readonly IntPtr NativeMethodInfoPtr_Simplify_Private_Static_WebRequest_UnityWebRequest_0;

		// Token: 0x040000A5 RID: 165
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000023 RID: 35
		[ObfuscatedName("Unity.Services.Core.Telemetry.Internal.UnityWebRequestSender/<>c__DisplayClass0_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedAc1WecaUnique : global::Il2CppSystem.Object
		{
			// Token: 0x06000117 RID: 279 RVA: 0x00007238 File Offset: 0x00005438
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedAc1WecaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityWebRequestSender.ObjectCompilerGeneratedNPrivateSealedAc1WecaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequestSender.ObjectCompilerGeneratedNPrivateSealedAc1WecaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000118 RID: 280 RVA: 0x00007284 File Offset: 0x00005484
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1169046, XrefRangeEnd = 1169069, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _SendRequest_g__OnSendingRequestCompleted_0(AsyncOperation operation)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(operation);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequestSender.ObjectCompilerGeneratedNPrivateSealedAc1WecaUnique.NativeMethodInfoPtr__SendRequest_g__OnSendingRequestCompleted_0_Internal_Void_AsyncOperation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000119 RID: 281 RVA: 0x000072E0 File Offset: 0x000054E0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedAc1WecaUnique()
			{
				Il2CppClassPointerStore<UnityWebRequestSender.ObjectCompilerGeneratedNPrivateSealedAc1WecaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityWebRequestSender>.NativeClassPtr, "<>c__DisplayClass0_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityWebRequestSender.ObjectCompilerGeneratedNPrivateSealedAc1WecaUnique>.NativeClassPtr);
				UnityWebRequestSender.ObjectCompilerGeneratedNPrivateSealedAc1WecaUnique.NativeFieldInfoPtr_callback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityWebRequestSender.ObjectCompilerGeneratedNPrivateSealedAc1WecaUnique>.NativeClassPtr, "callback");
				UnityWebRequestSender.ObjectCompilerGeneratedNPrivateSealedAc1WecaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequestSender.ObjectCompilerGeneratedNPrivateSealedAc1WecaUnique>.NativeClassPtr, 100663404);
				UnityWebRequestSender.ObjectCompilerGeneratedNPrivateSealedAc1WecaUnique.NativeMethodInfoPtr__SendRequest_g__OnSendingRequestCompleted_0_Internal_Void_AsyncOperation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequestSender.ObjectCompilerGeneratedNPrivateSealedAc1WecaUnique>.NativeClassPtr, 100663405);
			}

			// Token: 0x0600011A RID: 282 RVA: 0x000022DB File Offset: 0x000004DB
			public ObjectCompilerGeneratedNPrivateSealedAc1WecaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700004C RID: 76
			// (get) Token: 0x0600011B RID: 283 RVA: 0x00007348 File Offset: 0x00005548
			// (set) Token: 0x0600011C RID: 284 RVA: 0x0000737C File Offset: 0x0000557C
			public unsafe Action<WebRequest> callback
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityWebRequestSender.ObjectCompilerGeneratedNPrivateSealedAc1WecaUnique.NativeFieldInfoPtr_callback);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<WebRequest>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityWebRequestSender.ObjectCompilerGeneratedNPrivateSealedAc1WecaUnique.NativeFieldInfoPtr_callback), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040000A6 RID: 166
			private static readonly IntPtr NativeFieldInfoPtr_callback;

			// Token: 0x040000A7 RID: 167
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040000A8 RID: 168
			private static readonly IntPtr NativeMethodInfoPtr__SendRequest_g__OnSendingRequestCompleted_0_Internal_Void_AsyncOperation_0;
		}
	}
}
