using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem
{
	// Token: 0x0200021F RID: 543
	public class ByteMatcher : Object
	{
		// Token: 0x06001B4D RID: 6989 RVA: 0x000A4710 File Offset: 0x000A2910
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1286899, RefRangeEnd = 1286901, XrefRangeStart = 1286890, XrefRangeEnd = 1286899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddMapping(TermInfoStrings key, Il2CppStructArray<byte> val)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref key;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(val);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ByteMatcher.NativeMethodInfoPtr_AddMapping_Public_Void_TermInfoStrings_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001B4E RID: 6990 RVA: 0x000A477C File Offset: 0x000A297C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Sort()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ByteMatcher.NativeMethodInfoPtr_Sort_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001B4F RID: 6991 RVA: 0x000A47C0 File Offset: 0x000A29C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1286901, XrefRangeEnd = 1286904, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool StartsWith(int c)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ByteMatcher.NativeMethodInfoPtr_StartsWith_Public_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001B50 RID: 6992 RVA: 0x000A4824 File Offset: 0x000A2A24
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1286925, RefRangeEnd = 1286926, XrefRangeStart = 1286904, XrefRangeEnd = 1286925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TermInfoStrings Match(Il2CppStructArray<char> buffer, int offset, int length, out int used)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &used;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ByteMatcher.NativeMethodInfoPtr_Match_Public_TermInfoStrings_Il2CppStructArray_1_Char_Int32_Int32_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001B51 RID: 6993 RVA: 0x000A48C8 File Offset: 0x000A2AC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1286926, XrefRangeEnd = 1286936, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ByteMatcher()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ByteMatcher>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ByteMatcher.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001B52 RID: 6994 RVA: 0x000A4914 File Offset: 0x000A2B14
		// Note: this type is marked as 'beforefieldinit'.
		static ByteMatcher()
		{
			Il2CppClassPointerStore<ByteMatcher>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "ByteMatcher");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ByteMatcher>.NativeClassPtr);
			ByteMatcher.NativeFieldInfoPtr_map = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ByteMatcher>.NativeClassPtr, "map");
			ByteMatcher.NativeFieldInfoPtr_starts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ByteMatcher>.NativeClassPtr, "starts");
			ByteMatcher.NativeMethodInfoPtr_AddMapping_Public_Void_TermInfoStrings_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ByteMatcher>.NativeClassPtr, 100667522);
			ByteMatcher.NativeMethodInfoPtr_Sort_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ByteMatcher>.NativeClassPtr, 100667523);
			ByteMatcher.NativeMethodInfoPtr_StartsWith_Public_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ByteMatcher>.NativeClassPtr, 100667524);
			ByteMatcher.NativeMethodInfoPtr_Match_Public_TermInfoStrings_Il2CppStructArray_1_Char_Int32_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ByteMatcher>.NativeClassPtr, 100667525);
			ByteMatcher.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ByteMatcher>.NativeClassPtr, 100667526);
		}

		// Token: 0x06001B53 RID: 6995 RVA: 0x0000215C File Offset: 0x0000035C
		public ByteMatcher(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x06001B54 RID: 6996 RVA: 0x000A49D0 File Offset: 0x000A2BD0
		// (set) Token: 0x06001B55 RID: 6997 RVA: 0x000A4A04 File Offset: 0x000A2C04
		public unsafe Hashtable map
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ByteMatcher.NativeFieldInfoPtr_map);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ByteMatcher.NativeFieldInfoPtr_map), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x06001B56 RID: 6998 RVA: 0x000A4A2C File Offset: 0x000A2C2C
		// (set) Token: 0x06001B57 RID: 6999 RVA: 0x000A4A60 File Offset: 0x000A2C60
		public unsafe Hashtable starts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ByteMatcher.NativeFieldInfoPtr_starts);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ByteMatcher.NativeFieldInfoPtr_starts), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001900 RID: 6400
		private static readonly IntPtr NativeFieldInfoPtr_map;

		// Token: 0x04001901 RID: 6401
		private static readonly IntPtr NativeFieldInfoPtr_starts;

		// Token: 0x04001902 RID: 6402
		private static readonly IntPtr NativeMethodInfoPtr_AddMapping_Public_Void_TermInfoStrings_Il2CppStructArray_1_Byte_0;

		// Token: 0x04001903 RID: 6403
		private static readonly IntPtr NativeMethodInfoPtr_Sort_Public_Void_0;

		// Token: 0x04001904 RID: 6404
		private static readonly IntPtr NativeMethodInfoPtr_StartsWith_Public_Boolean_Int32_0;

		// Token: 0x04001905 RID: 6405
		private static readonly IntPtr NativeMethodInfoPtr_Match_Public_TermInfoStrings_Il2CppStructArray_1_Char_Int32_Int32_byref_Int32_0;

		// Token: 0x04001906 RID: 6406
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
