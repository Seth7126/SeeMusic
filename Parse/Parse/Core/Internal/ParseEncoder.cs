using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Parse.Core.Internal
{
	// Token: 0x0200011C RID: 284
	public class ParseEncoder : Object
	{
		// Token: 0x06000A65 RID: 2661 RVA: 0x000369C4 File Offset: 0x00034BC4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1025132, RefRangeEnd = 1025135, XrefRangeStart = 1025104, XrefRangeEnd = 1025132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsValidType(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseEncoder.NativeMethodInfoPtr_IsValidType_Public_Static_Boolean_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A66 RID: 2662 RVA: 0x00036A1C File Offset: 0x00034C1C
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 1025206, RefRangeEnd = 1025222, XrefRangeStart = 1025135, XrefRangeEnd = 1025206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object Encode(Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseEncoder.NativeMethodInfoPtr_Encode_Public_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06000A67 RID: 2663 RVA: 0x00036A8C File Offset: 0x00034C8C
		[CallerCount(0)]
		public unsafe virtual IDictionary<string, Object> EncodeParseObject(ParseObject value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ParseEncoder.NativeMethodInfoPtr_EncodeParseObject_Protected_Abstract_Virtual_New_IDictionary_2_String_Object_ParseObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, Object>>(intPtr3) : null;
			}
		}

		// Token: 0x06000A68 RID: 2664 RVA: 0x00036B04 File Offset: 0x00034D04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1025222, XrefRangeEnd = 1025259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object EncodeList(IList<Object> list)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseEncoder.NativeMethodInfoPtr_EncodeList_Private_Object_IList_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06000A69 RID: 2665 RVA: 0x00036B74 File Offset: 0x00034D74
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseEncoder()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseEncoder>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseEncoder.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A6A RID: 2666 RVA: 0x00036BC0 File Offset: 0x00034DC0
		// Note: this type is marked as 'beforefieldinit'.
		static ParseEncoder()
		{
			Il2CppClassPointerStore<ParseEncoder>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Core.Internal", "ParseEncoder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseEncoder>.NativeClassPtr);
			ParseEncoder.NativeFieldInfoPtr_isCompiledByIL2CPP = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseEncoder>.NativeClassPtr, "isCompiledByIL2CPP");
			ParseEncoder.NativeMethodInfoPtr_IsValidType_Public_Static_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseEncoder>.NativeClassPtr, 100664540);
			ParseEncoder.NativeMethodInfoPtr_Encode_Public_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseEncoder>.NativeClassPtr, 100664541);
			ParseEncoder.NativeMethodInfoPtr_EncodeParseObject_Protected_Abstract_Virtual_New_IDictionary_2_String_Object_ParseObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseEncoder>.NativeClassPtr, 100664542);
			ParseEncoder.NativeMethodInfoPtr_EncodeList_Private_Object_IList_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseEncoder>.NativeClassPtr, 100664543);
			ParseEncoder.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseEncoder>.NativeClassPtr, 100664544);
		}

		// Token: 0x06000A6B RID: 2667 RVA: 0x00002409 File Offset: 0x00000609
		public ParseEncoder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x06000A6C RID: 2668 RVA: 0x00036C68 File Offset: 0x00034E68
		// (set) Token: 0x06000A6D RID: 2669 RVA: 0x00036C86 File Offset: 0x00034E86
		public unsafe static bool isCompiledByIL2CPP
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(ParseEncoder.NativeFieldInfoPtr_isCompiledByIL2CPP, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParseEncoder.NativeFieldInfoPtr_isCompiledByIL2CPP, (void*)(&value));
			}
		}

		// Token: 0x04000711 RID: 1809
		private static readonly IntPtr NativeFieldInfoPtr_isCompiledByIL2CPP;

		// Token: 0x04000712 RID: 1810
		private static readonly IntPtr NativeMethodInfoPtr_IsValidType_Public_Static_Boolean_Object_0;

		// Token: 0x04000713 RID: 1811
		private static readonly IntPtr NativeMethodInfoPtr_Encode_Public_Object_Object_0;

		// Token: 0x04000714 RID: 1812
		private static readonly IntPtr NativeMethodInfoPtr_EncodeParseObject_Protected_Abstract_Virtual_New_IDictionary_2_String_Object_ParseObject_0;

		// Token: 0x04000715 RID: 1813
		private static readonly IntPtr NativeMethodInfoPtr_EncodeList_Private_Object_IList_1_Object_0;

		// Token: 0x04000716 RID: 1814
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
