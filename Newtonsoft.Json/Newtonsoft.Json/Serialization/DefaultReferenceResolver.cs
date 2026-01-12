using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x020000C8 RID: 200
	public class DefaultReferenceResolver : Object
	{
		// Token: 0x060008F5 RID: 2293 RVA: 0x00031CE8 File Offset: 0x0002FEE8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 889551, RefRangeEnd = 889555, XrefRangeStart = 889528, XrefRangeEnd = 889551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BidirectionalDictionary<string, Object> GetMappings(Object context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultReferenceResolver.NativeMethodInfoPtr_GetMappings_Private_BidirectionalDictionary_2_String_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<BidirectionalDictionary<string, Object>>(intPtr3) : null;
			}
		}

		// Token: 0x060008F6 RID: 2294 RVA: 0x00031D58 File Offset: 0x0002FF58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 889555, XrefRangeEnd = 889559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object ResolveReference(Object context, string reference)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(reference);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultReferenceResolver.NativeMethodInfoPtr_ResolveReference_Public_Virtual_Final_New_Object_Object_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060008F7 RID: 2295 RVA: 0x00031DE0 File Offset: 0x0002FFE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 889559, XrefRangeEnd = 889571, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetReference(Object context, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultReferenceResolver.NativeMethodInfoPtr_GetReference_Public_Virtual_Final_New_String_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060008F8 RID: 2296 RVA: 0x00031E5C File Offset: 0x0003005C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 889571, XrefRangeEnd = 889576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void AddReference(Object context, string reference, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(reference);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultReferenceResolver.NativeMethodInfoPtr_AddReference_Public_Virtual_Final_New_Void_Object_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008F9 RID: 2297 RVA: 0x00031EE8 File Offset: 0x000300E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 889576, XrefRangeEnd = 889580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsReferenced(Object context, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultReferenceResolver.NativeMethodInfoPtr_IsReferenced_Public_Virtual_Final_New_Boolean_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060008FA RID: 2298 RVA: 0x00031F68 File Offset: 0x00030168
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DefaultReferenceResolver()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DefaultReferenceResolver>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultReferenceResolver.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008FB RID: 2299 RVA: 0x00031FB4 File Offset: 0x000301B4
		// Note: this type is marked as 'beforefieldinit'.
		static DefaultReferenceResolver()
		{
			Il2CppClassPointerStore<DefaultReferenceResolver>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Serialization", "DefaultReferenceResolver");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DefaultReferenceResolver>.NativeClassPtr);
			DefaultReferenceResolver.NativeFieldInfoPtr__referenceCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultReferenceResolver>.NativeClassPtr, "_referenceCount");
			DefaultReferenceResolver.NativeMethodInfoPtr_GetMappings_Private_BidirectionalDictionary_2_String_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultReferenceResolver>.NativeClassPtr, 100664435);
			DefaultReferenceResolver.NativeMethodInfoPtr_ResolveReference_Public_Virtual_Final_New_Object_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultReferenceResolver>.NativeClassPtr, 100664436);
			DefaultReferenceResolver.NativeMethodInfoPtr_GetReference_Public_Virtual_Final_New_String_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultReferenceResolver>.NativeClassPtr, 100664437);
			DefaultReferenceResolver.NativeMethodInfoPtr_AddReference_Public_Virtual_Final_New_Void_Object_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultReferenceResolver>.NativeClassPtr, 100664438);
			DefaultReferenceResolver.NativeMethodInfoPtr_IsReferenced_Public_Virtual_Final_New_Boolean_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultReferenceResolver>.NativeClassPtr, 100664439);
			DefaultReferenceResolver.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultReferenceResolver>.NativeClassPtr, 100664440);
		}

		// Token: 0x060008FC RID: 2300 RVA: 0x00002B3B File Offset: 0x00000D3B
		public DefaultReferenceResolver(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x060008FD RID: 2301 RVA: 0x00032070 File Offset: 0x00030270
		// (set) Token: 0x060008FE RID: 2302 RVA: 0x00032098 File Offset: 0x00030298
		public unsafe int _referenceCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultReferenceResolver.NativeFieldInfoPtr__referenceCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultReferenceResolver.NativeFieldInfoPtr__referenceCount)) = value;
			}
		}

		// Token: 0x040006F0 RID: 1776
		private static readonly IntPtr NativeFieldInfoPtr__referenceCount;

		// Token: 0x040006F1 RID: 1777
		private static readonly IntPtr NativeMethodInfoPtr_GetMappings_Private_BidirectionalDictionary_2_String_Object_Object_0;

		// Token: 0x040006F2 RID: 1778
		private static readonly IntPtr NativeMethodInfoPtr_ResolveReference_Public_Virtual_Final_New_Object_Object_String_0;

		// Token: 0x040006F3 RID: 1779
		private static readonly IntPtr NativeMethodInfoPtr_GetReference_Public_Virtual_Final_New_String_Object_Object_0;

		// Token: 0x040006F4 RID: 1780
		private static readonly IntPtr NativeMethodInfoPtr_AddReference_Public_Virtual_Final_New_Void_Object_String_Object_0;

		// Token: 0x040006F5 RID: 1781
		private static readonly IntPtr NativeMethodInfoPtr_IsReferenced_Public_Virtual_Final_New_Boolean_Object_Object_0;

		// Token: 0x040006F6 RID: 1782
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
