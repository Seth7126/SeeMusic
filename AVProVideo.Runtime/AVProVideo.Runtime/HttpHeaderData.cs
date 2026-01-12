using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x02000083 RID: 131
	[Serializable]
	public class HttpHeaderData : Object
	{
		// Token: 0x060008F5 RID: 2293 RVA: 0x0002F7AC File Offset: 0x0002D9AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060635, XrefRangeEnd = 1060641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpHeaderData.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x17000273 RID: 627
		public unsafe HttpHeader this[int index]
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060641, XrefRangeEnd = 1060644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpHeaderData.NativeMethodInfoPtr_get_Item_Public_get_HttpHeader_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new HttpHeader(intPtr);
				}
			}
		}

		// Token: 0x060008F7 RID: 2295 RVA: 0x0002F864 File Offset: 0x0002DA64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060644, XrefRangeEnd = 1060646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpHeaderData.NativeMethodInfoPtr_Clear_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008F8 RID: 2296 RVA: 0x0002F8A8 File Offset: 0x0002DAA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060646, XrefRangeEnd = 1060650, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Add(string name, string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpHeaderData.NativeMethodInfoPtr_Add_Public_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008F9 RID: 2297 RVA: 0x0002F91C File Offset: 0x0002DB1C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1060651, RefRangeEnd = 1060657, XrefRangeStart = 1060650, XrefRangeEnd = 1060651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsModified()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpHeaderData.NativeMethodInfoPtr_IsModified_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060008FA RID: 2298 RVA: 0x0002F96C File Offset: 0x0002DB6C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1060685, RefRangeEnd = 1060687, XrefRangeStart = 1060657, XrefRangeEnd = 1060685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToValidatedString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpHeaderData.NativeMethodInfoPtr_ToValidatedString_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060008FB RID: 2299 RVA: 0x0002F9B8 File Offset: 0x0002DBB8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1060696, RefRangeEnd = 1060698, XrefRangeStart = 1060687, XrefRangeEnd = 1060696, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HttpHeaderData()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HttpHeaderData>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpHeaderData.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008FC RID: 2300 RVA: 0x0002FA04 File Offset: 0x0002DC04
		// Note: this type is marked as 'beforefieldinit'.
		static HttpHeaderData()
		{
			Il2CppClassPointerStore<HttpHeaderData>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "HttpHeaderData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HttpHeaderData>.NativeClassPtr);
			HttpHeaderData.NativeFieldInfoPtr_httpHeaders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpHeaderData>.NativeClassPtr, "httpHeaders");
			HttpHeaderData.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpHeaderData>.NativeClassPtr, 100664526);
			HttpHeaderData.NativeMethodInfoPtr_get_Item_Public_get_HttpHeader_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpHeaderData>.NativeClassPtr, 100664527);
			HttpHeaderData.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpHeaderData>.NativeClassPtr, 100664528);
			HttpHeaderData.NativeMethodInfoPtr_Add_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpHeaderData>.NativeClassPtr, 100664529);
			HttpHeaderData.NativeMethodInfoPtr_IsModified_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpHeaderData>.NativeClassPtr, 100664530);
			HttpHeaderData.NativeMethodInfoPtr_ToValidatedString_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpHeaderData>.NativeClassPtr, 100664531);
			HttpHeaderData.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpHeaderData>.NativeClassPtr, 100664532);
		}

		// Token: 0x060008FD RID: 2301 RVA: 0x0000C5A7 File Offset: 0x0000A7A7
		public HttpHeaderData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x060008FE RID: 2302 RVA: 0x0002FAD4 File Offset: 0x0002DCD4
		// (set) Token: 0x060008FF RID: 2303 RVA: 0x0002FB08 File Offset: 0x0002DD08
		public unsafe List<HttpHeader> httpHeaders
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpHeaderData.NativeFieldInfoPtr_httpHeaders);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<HttpHeader>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpHeaderData.NativeFieldInfoPtr_httpHeaders), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000833 RID: 2099
		private static readonly IntPtr NativeFieldInfoPtr_httpHeaders;

		// Token: 0x04000834 RID: 2100
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_0;

		// Token: 0x04000835 RID: 2101
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_HttpHeader_Int32_0;

		// Token: 0x04000836 RID: 2102
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;

		// Token: 0x04000837 RID: 2103
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Void_String_String_0;

		// Token: 0x04000838 RID: 2104
		private static readonly IntPtr NativeMethodInfoPtr_IsModified_Public_Boolean_0;

		// Token: 0x04000839 RID: 2105
		private static readonly IntPtr NativeMethodInfoPtr_ToValidatedString_Public_String_0;

		// Token: 0x0400083A RID: 2106
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
