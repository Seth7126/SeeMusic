using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;
using Il2CppSystem.Threading.Tasks;
using Unity.Services.Core.Internal.Serialization;
using Unity.Services.Core.Scheduler.Internal;
using UnityEngine.Networking;

namespace Unity.Services.Core.Telemetry.Internal
{
	// Token: 0x0200001E RID: 30
	public class TelemetrySender : Object
	{
		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x000066B8 File Offset: 0x000048B8
		public unsafe string TargetUrl
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetrySender.NativeMethodInfoPtr_get_TargetUrl_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x00006704 File Offset: 0x00004904
		public unsafe IJsonSerializer Serializer
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetrySender.NativeMethodInfoPtr_get_Serializer_Internal_get_IJsonSerializer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IJsonSerializer>(intPtr3) : null;
			}
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x0000675C File Offset: 0x0000495C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1169000, RefRangeEnd = 1169002, XrefRangeStart = 1168991, XrefRangeEnd = 1169000, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TelemetrySender(string targetUrl, string servicePath, IActionScheduler scheduler, ExponentialBackOffRetryPolicy retryPolicy, IUnityWebRequestSender requestSender, IJsonSerializer serializer)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TelemetrySender>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(targetUrl);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(servicePath);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(scheduler);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(retryPolicy);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(requestSender);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(serializer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetrySender.NativeMethodInfoPtr__ctor_Public_Void_String_String_IActionScheduler_ExponentialBackOffRetryPolicy_IUnityWebRequestSender_IJsonSerializer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00006838 File Offset: 0x00004A38
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1169017, RefRangeEnd = 1169019, XrefRangeStart = 1169002, XrefRangeEnd = 1169017, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task SendAsync<TPayload>(TPayload payload)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TPayload).IsValueType)
				{
					TPayload tpayload = payload;
					intPtr = ((tpayload is string) ? IL2CPP.ManagedStringToIl2Cpp(tpayload as string) : IL2CPP.Il2CppObjectBaseToPtr(tpayload as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref payload;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(TelemetrySender.MethodInfoStoreGeneric_SendAsync_Public_Task_TPayload_0<TPayload>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr2;
				return (intPtr4 != 0) ? Il2CppObjectPool.Get<Task>(intPtr4) : null;
			}
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x000068E4 File Offset: 0x00004AE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1169019, XrefRangeEnd = 1169022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<byte> SerializePayload<TPayload>(TPayload payload)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TPayload).IsValueType)
				{
					TPayload tpayload = payload;
					intPtr = ((tpayload is string) ? IL2CPP.ManagedStringToIl2Cpp(tpayload as string) : IL2CPP.Il2CppObjectBaseToPtr(tpayload as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref payload;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(TelemetrySender.MethodInfoStoreGeneric_SerializePayload_Internal_Il2CppStructArray_1_Byte_TPayload_0<TPayload>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr2;
				return (intPtr4 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr4) : null;
			}
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00006990 File Offset: 0x00004B90
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1169045, RefRangeEnd = 1169046, XrefRangeStart = 1169022, XrefRangeEnd = 1169045, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnityWebRequest CreateRequest(Il2CppStructArray<byte> serializedPayload)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(serializedPayload);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetrySender.NativeMethodInfoPtr_CreateRequest_Internal_UnityWebRequest_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityWebRequest>(intPtr3) : null;
			}
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00006A00 File Offset: 0x00004C00
		// Note: this type is marked as 'beforefieldinit'.
		static TelemetrySender()
		{
			Il2CppClassPointerStore<TelemetrySender>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Telemetry.dll", "Unity.Services.Core.Telemetry.Internal", "TelemetrySender");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TelemetrySender>.NativeClassPtr);
			TelemetrySender.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetrySender>.NativeClassPtr, "<TargetUrl>k__BackingField");
			TelemetrySender.NativeFieldInfoPtr_m_RetryPolicy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetrySender>.NativeClassPtr, "m_RetryPolicy");
			TelemetrySender.NativeFieldInfoPtr_m_Scheduler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetrySender>.NativeClassPtr, "m_Scheduler");
			TelemetrySender.NativeFieldInfoPtr_m_RequestSender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetrySender>.NativeClassPtr, "m_RequestSender");
			TelemetrySender.NativeFieldInfoPtr_field_Private_IJsonSerializer_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetrySender>.NativeClassPtr, "<Serializer>k__BackingField");
			TelemetrySender.NativeMethodInfoPtr_get_TargetUrl_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetrySender>.NativeClassPtr, 100663392);
			TelemetrySender.NativeMethodInfoPtr_get_Serializer_Internal_get_IJsonSerializer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetrySender>.NativeClassPtr, 100663393);
			TelemetrySender.NativeMethodInfoPtr__ctor_Public_Void_String_String_IActionScheduler_ExponentialBackOffRetryPolicy_IUnityWebRequestSender_IJsonSerializer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetrySender>.NativeClassPtr, 100663394);
			TelemetrySender.NativeMethodInfoPtr_SendAsync_Public_Task_TPayload_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetrySender>.NativeClassPtr, 100663395);
			TelemetrySender.NativeMethodInfoPtr_SerializePayload_Internal_Il2CppStructArray_1_Byte_TPayload_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetrySender>.NativeClassPtr, 100663396);
			TelemetrySender.NativeMethodInfoPtr_CreateRequest_Internal_UnityWebRequest_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetrySender>.NativeClassPtr, 100663397);
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x000022DB File Offset: 0x000004DB
		public TelemetrySender(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x00006B0C File Offset: 0x00004D0C
		// (set) Token: 0x060000FA RID: 250 RVA: 0x00006B35 File Offset: 0x00004D35
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetrySender.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetrySender.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000FB RID: 251 RVA: 0x00006B5C File Offset: 0x00004D5C
		// (set) Token: 0x060000FC RID: 252 RVA: 0x00006B90 File Offset: 0x00004D90
		public unsafe ExponentialBackOffRetryPolicy m_RetryPolicy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetrySender.NativeFieldInfoPtr_m_RetryPolicy);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExponentialBackOffRetryPolicy>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetrySender.NativeFieldInfoPtr_m_RetryPolicy), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000FD RID: 253 RVA: 0x00006BB8 File Offset: 0x00004DB8
		// (set) Token: 0x060000FE RID: 254 RVA: 0x00006BEC File Offset: 0x00004DEC
		public unsafe IActionScheduler m_Scheduler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetrySender.NativeFieldInfoPtr_m_Scheduler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IActionScheduler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetrySender.NativeFieldInfoPtr_m_Scheduler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000FF RID: 255 RVA: 0x00006C14 File Offset: 0x00004E14
		// (set) Token: 0x06000100 RID: 256 RVA: 0x00006C48 File Offset: 0x00004E48
		public unsafe IUnityWebRequestSender m_RequestSender
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetrySender.NativeFieldInfoPtr_m_RequestSender);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IUnityWebRequestSender>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetrySender.NativeFieldInfoPtr_m_RequestSender), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000101 RID: 257 RVA: 0x00006C70 File Offset: 0x00004E70
		// (set) Token: 0x06000102 RID: 258 RVA: 0x00006CA4 File Offset: 0x00004EA4
		public unsafe IJsonSerializer field_Private_IJsonSerializer_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetrySender.NativeFieldInfoPtr_field_Private_IJsonSerializer_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IJsonSerializer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetrySender.NativeFieldInfoPtr_field_Private_IJsonSerializer_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400008F RID: 143
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04000090 RID: 144
		private static readonly IntPtr NativeFieldInfoPtr_m_RetryPolicy;

		// Token: 0x04000091 RID: 145
		private static readonly IntPtr NativeFieldInfoPtr_m_Scheduler;

		// Token: 0x04000092 RID: 146
		private static readonly IntPtr NativeFieldInfoPtr_m_RequestSender;

		// Token: 0x04000093 RID: 147
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IJsonSerializer_0;

		// Token: 0x04000094 RID: 148
		private static readonly IntPtr NativeMethodInfoPtr_get_TargetUrl_Public_get_String_0;

		// Token: 0x04000095 RID: 149
		private static readonly IntPtr NativeMethodInfoPtr_get_Serializer_Internal_get_IJsonSerializer_0;

		// Token: 0x04000096 RID: 150
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_IActionScheduler_ExponentialBackOffRetryPolicy_IUnityWebRequestSender_IJsonSerializer_0;

		// Token: 0x04000097 RID: 151
		private static readonly IntPtr NativeMethodInfoPtr_SendAsync_Public_Task_TPayload_0;

		// Token: 0x04000098 RID: 152
		private static readonly IntPtr NativeMethodInfoPtr_SerializePayload_Internal_Il2CppStructArray_1_Byte_TPayload_0;

		// Token: 0x04000099 RID: 153
		private static readonly IntPtr NativeMethodInfoPtr_CreateRequest_Internal_UnityWebRequest_Il2CppStructArray_1_Byte_0;

		// Token: 0x0200001F RID: 31
		[ObfuscatedName("Unity.Services.Core.Telemetry.Internal.TelemetrySender/<>c__DisplayClass10_0`1")]
		public sealed class __c__DisplayClass10_0<TPayload> : Object
		{
			// Token: 0x06000103 RID: 259 RVA: 0x00006CCC File Offset: 0x00004ECC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass10_0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TelemetrySender.__c__DisplayClass10_0<TPayload>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetrySender.__c__DisplayClass10_0<TPayload>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000104 RID: 260 RVA: 0x00006D18 File Offset: 0x00004F18
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168950, XrefRangeEnd = 1168958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _SendAsync_g__SendWebRequest_0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetrySender.__c__DisplayClass10_0<TPayload>.NativeMethodInfoPtr__SendAsync_g__SendWebRequest_0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000105 RID: 261 RVA: 0x00006D5C File Offset: 0x00004F5C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168958, XrefRangeEnd = 1168991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _SendAsync_g__OnRequestCompleted_1(WebRequest webRequest)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(webRequest));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetrySender.__c__DisplayClass10_0<TPayload>.NativeMethodInfoPtr__SendAsync_g__OnRequestCompleted_1_Internal_Void_WebRequest_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000106 RID: 262 RVA: 0x00006DBC File Offset: 0x00004FBC
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass10_0()
			{
				Il2CppClassPointerStore<TelemetrySender.__c__DisplayClass10_0<TPayload>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TelemetrySender>.NativeClassPtr, "<>c__DisplayClass10_0`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TPayload>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TelemetrySender.__c__DisplayClass10_0<TPayload>>.NativeClassPtr);
				TelemetrySender.__c__DisplayClass10_0<TPayload>.NativeFieldInfoPtr_field_Public_TelemetrySender_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetrySender.__c__DisplayClass10_0<TPayload>>.NativeClassPtr, "<>4__this");
				TelemetrySender.__c__DisplayClass10_0<TPayload>.NativeFieldInfoPtr_serializedPayload = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetrySender.__c__DisplayClass10_0<TPayload>>.NativeClassPtr, "serializedPayload");
				TelemetrySender.__c__DisplayClass10_0<TPayload>.NativeFieldInfoPtr_sendCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetrySender.__c__DisplayClass10_0<TPayload>>.NativeClassPtr, "sendCount");
				TelemetrySender.__c__DisplayClass10_0<TPayload>.NativeFieldInfoPtr_completionSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetrySender.__c__DisplayClass10_0<TPayload>>.NativeClassPtr, "completionSource");
				TelemetrySender.__c__DisplayClass10_0<TPayload>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetrySender.__c__DisplayClass10_0<TPayload>>.NativeClassPtr, 100663398);
				TelemetrySender.__c__DisplayClass10_0<TPayload>.NativeMethodInfoPtr__SendAsync_g__SendWebRequest_0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetrySender.__c__DisplayClass10_0<TPayload>>.NativeClassPtr, 100663399);
				TelemetrySender.__c__DisplayClass10_0<TPayload>.NativeMethodInfoPtr__SendAsync_g__OnRequestCompleted_1_Internal_Void_WebRequest_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetrySender.__c__DisplayClass10_0<TPayload>>.NativeClassPtr, 100663400);
			}

			// Token: 0x06000107 RID: 263 RVA: 0x000022DB File Offset: 0x000004DB
			public __c__DisplayClass10_0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000048 RID: 72
			// (get) Token: 0x06000108 RID: 264 RVA: 0x00006EB0 File Offset: 0x000050B0
			// (set) Token: 0x06000109 RID: 265 RVA: 0x00006EE4 File Offset: 0x000050E4
			public unsafe TelemetrySender field_Public_TelemetrySender_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetrySender.__c__DisplayClass10_0<TPayload>.NativeFieldInfoPtr_field_Public_TelemetrySender_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TelemetrySender>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetrySender.__c__DisplayClass10_0<TPayload>.NativeFieldInfoPtr_field_Public_TelemetrySender_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000049 RID: 73
			// (get) Token: 0x0600010A RID: 266 RVA: 0x00006F0C File Offset: 0x0000510C
			// (set) Token: 0x0600010B RID: 267 RVA: 0x00006F40 File Offset: 0x00005140
			public unsafe Il2CppStructArray<byte> serializedPayload
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetrySender.__c__DisplayClass10_0<TPayload>.NativeFieldInfoPtr_serializedPayload);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetrySender.__c__DisplayClass10_0<TPayload>.NativeFieldInfoPtr_serializedPayload), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700004A RID: 74
			// (get) Token: 0x0600010C RID: 268 RVA: 0x00006F68 File Offset: 0x00005168
			// (set) Token: 0x0600010D RID: 269 RVA: 0x00006F90 File Offset: 0x00005190
			public unsafe int sendCount
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetrySender.__c__DisplayClass10_0<TPayload>.NativeFieldInfoPtr_sendCount);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetrySender.__c__DisplayClass10_0<TPayload>.NativeFieldInfoPtr_sendCount)) = value;
				}
			}

			// Token: 0x1700004B RID: 75
			// (get) Token: 0x0600010E RID: 270 RVA: 0x00006FB4 File Offset: 0x000051B4
			// (set) Token: 0x0600010F RID: 271 RVA: 0x00006FE8 File Offset: 0x000051E8
			public unsafe TaskCompletionSource<Object> completionSource
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetrySender.__c__DisplayClass10_0<TPayload>.NativeFieldInfoPtr_completionSource);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskCompletionSource<Object>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetrySender.__c__DisplayClass10_0<TPayload>.NativeFieldInfoPtr_completionSource), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400009A RID: 154
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_TelemetrySender_0;

			// Token: 0x0400009B RID: 155
			private static readonly IntPtr NativeFieldInfoPtr_serializedPayload;

			// Token: 0x0400009C RID: 156
			private static readonly IntPtr NativeFieldInfoPtr_sendCount;

			// Token: 0x0400009D RID: 157
			private static readonly IntPtr NativeFieldInfoPtr_completionSource;

			// Token: 0x0400009E RID: 158
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400009F RID: 159
			private static readonly IntPtr NativeMethodInfoPtr__SendAsync_g__SendWebRequest_0_Internal_Void_0;

			// Token: 0x040000A0 RID: 160
			private static readonly IntPtr NativeMethodInfoPtr__SendAsync_g__OnRequestCompleted_1_Internal_Void_WebRequest_0;
		}

		// Token: 0x02000020 RID: 32
		private sealed class MethodInfoStoreGeneric_SendAsync_Public_Task_TPayload_0<TPayload>
		{
			// Token: 0x040000A1 RID: 161
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(TelemetrySender.NativeMethodInfoPtr_SendAsync_Public_Task_TPayload_0, Il2CppClassPointerStore<TelemetrySender>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TPayload>.NativeClassPtr)) }))));
		}

		// Token: 0x02000021 RID: 33
		private sealed class MethodInfoStoreGeneric_SerializePayload_Internal_Il2CppStructArray_1_Byte_TPayload_0<TPayload>
		{
			// Token: 0x040000A2 RID: 162
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(TelemetrySender.NativeMethodInfoPtr_SerializePayload_Internal_Il2CppStructArray_1_Byte_TPayload_0, Il2CppClassPointerStore<TelemetrySender>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TPayload>.NativeClassPtr)) }))));
		}
	}
}
