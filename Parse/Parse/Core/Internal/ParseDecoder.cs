using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Parse.Core.Internal
{
	// Token: 0x0200011B RID: 283
	public class ParseDecoder : Object
	{
		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06000A5B RID: 2651 RVA: 0x0003666C File Offset: 0x0003486C
		public unsafe static ParseDecoder Instance
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1024868, XrefRangeEnd = 1024872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseDecoder.NativeMethodInfoPtr_get_Instance_Public_Static_get_ParseDecoder_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseDecoder>(intPtr3) : null;
			}
		}

		// Token: 0x06000A5C RID: 2652 RVA: 0x000366B4 File Offset: 0x000348B4
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseDecoder()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseDecoder>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseDecoder.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A5D RID: 2653 RVA: 0x00036700 File Offset: 0x00034900
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1025069, RefRangeEnd = 1025076, XrefRangeStart = 1024872, XrefRangeEnd = 1025069, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object Decode(Object data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseDecoder.NativeMethodInfoPtr_Decode_Public_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06000A5E RID: 2654 RVA: 0x00036770 File Offset: 0x00034970
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1025076, XrefRangeEnd = 1025080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object DecodePointer(string className, string objectId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(className);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(objectId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ParseDecoder.NativeMethodInfoPtr_DecodePointer_Protected_Virtual_New_Object_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000A5F RID: 2655 RVA: 0x00036800 File Offset: 0x00034A00
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1025092, RefRangeEnd = 1025095, XrefRangeStart = 1025080, XrefRangeEnd = 1025092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime ParseDate(string input)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseDecoder.NativeMethodInfoPtr_ParseDate_Public_Static_DateTime_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A60 RID: 2656 RVA: 0x00036858 File Offset: 0x00034A58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1025095, XrefRangeEnd = 1025104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object _Decode_b__4_0(Object item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseDecoder.NativeMethodInfoPtr__Decode_b__4_0_Private_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06000A61 RID: 2657 RVA: 0x000368C8 File Offset: 0x00034AC8
		// Note: this type is marked as 'beforefieldinit'.
		static ParseDecoder()
		{
			Il2CppClassPointerStore<ParseDecoder>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Core.Internal", "ParseDecoder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseDecoder>.NativeClassPtr);
			ParseDecoder.NativeFieldInfoPtr_field_Private_Static_ParseDecoder_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseDecoder>.NativeClassPtr, "<Instance>k__BackingField");
			ParseDecoder.NativeMethodInfoPtr_get_Instance_Public_Static_get_ParseDecoder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseDecoder>.NativeClassPtr, 100664533);
			ParseDecoder.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseDecoder>.NativeClassPtr, 100664534);
			ParseDecoder.NativeMethodInfoPtr_Decode_Public_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseDecoder>.NativeClassPtr, 100664535);
			ParseDecoder.NativeMethodInfoPtr_DecodePointer_Protected_Virtual_New_Object_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseDecoder>.NativeClassPtr, 100664536);
			ParseDecoder.NativeMethodInfoPtr_ParseDate_Public_Static_DateTime_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseDecoder>.NativeClassPtr, 100664537);
			ParseDecoder.NativeMethodInfoPtr__Decode_b__4_0_Private_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseDecoder>.NativeClassPtr, 100664539);
		}

		// Token: 0x06000A62 RID: 2658 RVA: 0x00002409 File Offset: 0x00000609
		public ParseDecoder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06000A63 RID: 2659 RVA: 0x00036984 File Offset: 0x00034B84
		// (set) Token: 0x06000A64 RID: 2660 RVA: 0x000369AF File Offset: 0x00034BAF
		public unsafe static ParseDecoder field_Private_Static_ParseDecoder_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ParseDecoder.NativeFieldInfoPtr_field_Private_Static_ParseDecoder_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseDecoder>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParseDecoder.NativeFieldInfoPtr_field_Private_Static_ParseDecoder_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400070A RID: 1802
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_ParseDecoder_0;

		// Token: 0x0400070B RID: 1803
		private static readonly IntPtr NativeMethodInfoPtr_get_Instance_Public_Static_get_ParseDecoder_0;

		// Token: 0x0400070C RID: 1804
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x0400070D RID: 1805
		private static readonly IntPtr NativeMethodInfoPtr_Decode_Public_Object_Object_0;

		// Token: 0x0400070E RID: 1806
		private static readonly IntPtr NativeMethodInfoPtr_DecodePointer_Protected_Virtual_New_Object_String_String_0;

		// Token: 0x0400070F RID: 1807
		private static readonly IntPtr NativeMethodInfoPtr_ParseDate_Public_Static_DateTime_String_0;

		// Token: 0x04000710 RID: 1808
		private static readonly IntPtr NativeMethodInfoPtr__Decode_b__4_0_Private_Object_Object_0;
	}
}
