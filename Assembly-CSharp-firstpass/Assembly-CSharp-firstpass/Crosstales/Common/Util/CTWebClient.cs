using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Net;

namespace Crosstales.Common.Util
{
	// Token: 0x0200008B RID: 139
	public class CTWebClient : WebClient
	{
		// Token: 0x17000342 RID: 834
		// (get) Token: 0x060009A1 RID: 2465 RVA: 0x0002CED4 File Offset: 0x0002B0D4
		// (set) Token: 0x060009A2 RID: 2466 RVA: 0x0002CF24 File Offset: 0x0002B124
		public unsafe int Timeout
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTWebClient.NativeMethodInfoPtr_get_Timeout_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 521105, RefRangeEnd = 521116, XrefRangeStart = 521105, XrefRangeEnd = 521116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTWebClient.NativeMethodInfoPtr_set_Timeout_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x060009A3 RID: 2467 RVA: 0x0002CF78 File Offset: 0x0002B178
		// (set) Token: 0x060009A4 RID: 2468 RVA: 0x0002CFC8 File Offset: 0x0002B1C8
		public unsafe int ConnectionLimit
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTWebClient.NativeMethodInfoPtr_get_ConnectionLimit_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTWebClient.NativeMethodInfoPtr_set_ConnectionLimit_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060009A5 RID: 2469 RVA: 0x0002D01C File Offset: 0x0002B21C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1037661, XrefRangeEnd = 1037665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CTWebClient()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CTWebClient>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTWebClient.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009A6 RID: 2470 RVA: 0x0002D068 File Offset: 0x0002B268
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1037665, XrefRangeEnd = 1037669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CTWebClient(int timeout, int connectionLimit = 20)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CTWebClient>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref timeout;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref connectionLimit;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTWebClient.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009A7 RID: 2471 RVA: 0x0002D0D8 File Offset: 0x0002B2D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1037669, XrefRangeEnd = 1037674, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WebRequest CTGetWebRequest(string uri)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(uri);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CTWebClient.NativeMethodInfoPtr_CTGetWebRequest_Public_WebRequest_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<WebRequest>(intPtr3) : null;
			}
		}

		// Token: 0x060009A8 RID: 2472 RVA: 0x0002D148 File Offset: 0x0002B348
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1037674, XrefRangeEnd = 1037689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override WebRequest GetWebRequest(Uri uri)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(uri);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CTWebClient.NativeMethodInfoPtr_GetWebRequest_Protected_Virtual_WebRequest_Uri_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<WebRequest>(intPtr3) : null;
			}
		}

		// Token: 0x060009A9 RID: 2473 RVA: 0x0002D1C0 File Offset: 0x0002B3C0
		// Note: this type is marked as 'beforefieldinit'.
		static CTWebClient()
		{
			Il2CppClassPointerStore<CTWebClient>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Crosstales.Common.Util", "CTWebClient");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CTWebClient>.NativeClassPtr);
			CTWebClient.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CTWebClient>.NativeClassPtr, "<Timeout>k__BackingField");
			CTWebClient.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CTWebClient>.NativeClassPtr, "<ConnectionLimit>k__BackingField");
			CTWebClient.NativeMethodInfoPtr_get_Timeout_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTWebClient>.NativeClassPtr, 100664285);
			CTWebClient.NativeMethodInfoPtr_set_Timeout_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTWebClient>.NativeClassPtr, 100664286);
			CTWebClient.NativeMethodInfoPtr_get_ConnectionLimit_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTWebClient>.NativeClassPtr, 100664287);
			CTWebClient.NativeMethodInfoPtr_set_ConnectionLimit_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTWebClient>.NativeClassPtr, 100664288);
			CTWebClient.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTWebClient>.NativeClassPtr, 100664289);
			CTWebClient.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTWebClient>.NativeClassPtr, 100664290);
			CTWebClient.NativeMethodInfoPtr_CTGetWebRequest_Public_WebRequest_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTWebClient>.NativeClassPtr, 100664291);
			CTWebClient.NativeMethodInfoPtr_GetWebRequest_Protected_Virtual_WebRequest_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CTWebClient>.NativeClassPtr, 100664292);
		}

		// Token: 0x060009AA RID: 2474 RVA: 0x0002D2B8 File Offset: 0x0002B4B8
		public CTWebClient(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x060009AB RID: 2475 RVA: 0x0002D2C4 File Offset: 0x0002B4C4
		// (set) Token: 0x060009AC RID: 2476 RVA: 0x0002D2EC File Offset: 0x0002B4EC
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTWebClient.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTWebClient.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x060009AD RID: 2477 RVA: 0x0002D310 File Offset: 0x0002B510
		// (set) Token: 0x060009AE RID: 2478 RVA: 0x0002D338 File Offset: 0x0002B538
		public unsafe int field_Private_Int32_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTWebClient.NativeFieldInfoPtr_field_Private_Int32_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CTWebClient.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
			}
		}

		// Token: 0x040006BF RID: 1727
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x040006C0 RID: 1728
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

		// Token: 0x040006C1 RID: 1729
		private static readonly IntPtr NativeMethodInfoPtr_get_Timeout_Public_get_Int32_0;

		// Token: 0x040006C2 RID: 1730
		private static readonly IntPtr NativeMethodInfoPtr_set_Timeout_Public_set_Void_Int32_0;

		// Token: 0x040006C3 RID: 1731
		private static readonly IntPtr NativeMethodInfoPtr_get_ConnectionLimit_Public_get_Int32_0;

		// Token: 0x040006C4 RID: 1732
		private static readonly IntPtr NativeMethodInfoPtr_set_ConnectionLimit_Public_set_Void_Int32_0;

		// Token: 0x040006C5 RID: 1733
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040006C6 RID: 1734
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0;

		// Token: 0x040006C7 RID: 1735
		private static readonly IntPtr NativeMethodInfoPtr_CTGetWebRequest_Public_WebRequest_String_0;

		// Token: 0x040006C8 RID: 1736
		private static readonly IntPtr NativeMethodInfoPtr_GetWebRequest_Protected_Virtual_WebRequest_Uri_0;
	}
}
