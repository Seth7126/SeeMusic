using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x02000082 RID: 130
	[Serializable]
	public sealed class HttpHeader : ValueType
	{
		// Token: 0x060008E8 RID: 2280 RVA: 0x0002F3F8 File Offset: 0x0002D5F8
		[CallerCount(141)]
		[CachedScanResults(RefRangeStart = 4319, RefRangeEnd = 4460, XrefRangeStart = 4319, XrefRangeEnd = 4460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HttpHeader(string name, string value)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HttpHeader>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpHeader.NativeMethodInfoPtr__ctor_Public_Void_String_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008E9 RID: 2281 RVA: 0x0002F478 File Offset: 0x0002D678
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060609, XrefRangeEnd = 1060610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsComplete()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpHeader.NativeMethodInfoPtr_IsComplete_Public_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060008EA RID: 2282 RVA: 0x0002F4D0 File Offset: 0x0002D6D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1060617, RefRangeEnd = 1060618, XrefRangeStart = 1060610, XrefRangeEnd = 1060617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToValidatedString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpHeader.NativeMethodInfoPtr_ToValidatedString_Public_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060008EB RID: 2283 RVA: 0x0002F520 File Offset: 0x0002D720
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1060627, RefRangeEnd = 1060631, XrefRangeStart = 1060618, XrefRangeEnd = 1060627, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsValid(string text)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpHeader.NativeMethodInfoPtr_IsValid_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060008EC RID: 2284 RVA: 0x0002F578 File Offset: 0x0002D778
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060631, XrefRangeEnd = 1060633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsAscii(string text)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpHeader.NativeMethodInfoPtr_IsAscii_Private_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060008ED RID: 2285 RVA: 0x0002F5D0 File Offset: 0x0002D7D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060633, XrefRangeEnd = 1060635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsValid()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpHeader.NativeMethodInfoPtr_IsValid_Private_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060008EE RID: 2286 RVA: 0x0002F628 File Offset: 0x0002D828
		// Note: this type is marked as 'beforefieldinit'.
		static HttpHeader()
		{
			Il2CppClassPointerStore<HttpHeader>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "HttpHeader");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HttpHeader>.NativeClassPtr);
			HttpHeader.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpHeader>.NativeClassPtr, "name");
			HttpHeader.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpHeader>.NativeClassPtr, "value");
			HttpHeader.NativeMethodInfoPtr__ctor_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpHeader>.NativeClassPtr, 100664520);
			HttpHeader.NativeMethodInfoPtr_IsComplete_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpHeader>.NativeClassPtr, 100664521);
			HttpHeader.NativeMethodInfoPtr_ToValidatedString_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpHeader>.NativeClassPtr, 100664522);
			HttpHeader.NativeMethodInfoPtr_IsValid_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpHeader>.NativeClassPtr, 100664523);
			HttpHeader.NativeMethodInfoPtr_IsAscii_Private_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpHeader>.NativeClassPtr, 100664524);
			HttpHeader.NativeMethodInfoPtr_IsValid_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpHeader>.NativeClassPtr, 100664525);
		}

		// Token: 0x060008EF RID: 2287 RVA: 0x0002C977 File Offset: 0x0002AB77
		public HttpHeader(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060008F0 RID: 2288 RVA: 0x0002F6F8 File Offset: 0x0002D8F8
		public HttpHeader()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HttpHeader>.NativeClassPtr))
		{
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x060008F1 RID: 2289 RVA: 0x0002F70C File Offset: 0x0002D90C
		// (set) Token: 0x060008F2 RID: 2290 RVA: 0x0002F735 File Offset: 0x0002D935
		public unsafe string name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpHeader.NativeFieldInfoPtr_name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpHeader.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x060008F3 RID: 2291 RVA: 0x0002F75C File Offset: 0x0002D95C
		// (set) Token: 0x060008F4 RID: 2292 RVA: 0x0002F785 File Offset: 0x0002D985
		public unsafe string value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpHeader.NativeFieldInfoPtr_value);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HttpHeader.NativeFieldInfoPtr_value), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400082B RID: 2091
		private static readonly IntPtr NativeFieldInfoPtr_name;

		// Token: 0x0400082C RID: 2092
		private static readonly IntPtr NativeFieldInfoPtr_value;

		// Token: 0x0400082D RID: 2093
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_0;

		// Token: 0x0400082E RID: 2094
		private static readonly IntPtr NativeMethodInfoPtr_IsComplete_Public_Boolean_0;

		// Token: 0x0400082F RID: 2095
		private static readonly IntPtr NativeMethodInfoPtr_ToValidatedString_Public_String_0;

		// Token: 0x04000830 RID: 2096
		private static readonly IntPtr NativeMethodInfoPtr_IsValid_Public_Static_Boolean_String_0;

		// Token: 0x04000831 RID: 2097
		private static readonly IntPtr NativeMethodInfoPtr_IsAscii_Private_Static_Boolean_String_0;

		// Token: 0x04000832 RID: 2098
		private static readonly IntPtr NativeMethodInfoPtr_IsValid_Private_Boolean_0;
	}
}
