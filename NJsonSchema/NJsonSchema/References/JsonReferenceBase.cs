using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace NJsonSchema.References
{
	// Token: 0x02000039 RID: 57
	public class JsonReferenceBase<T> : Object where T : class
	{
		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x0600026E RID: 622 RVA: 0x0000D498 File Offset: 0x0000B698
		public unsafe virtual string DocumentPath
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReferenceBase<T>.NativeMethodInfoPtr_get_DocumentPath_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x0600026F RID: 623 RVA: 0x0000D4E4 File Offset: 0x0000B6E4
		// (set) Token: 0x06000270 RID: 624 RVA: 0x0000D530 File Offset: 0x0000B730
		public unsafe virtual string NJsonSchema.References.IJsonReferenceBase.ReferencePath
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReferenceBase<T>.NativeMethodInfoPtr_NJsonSchema_References_IJsonReferenceBase_get_ReferencePath_Private_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReferenceBase<T>.NativeMethodInfoPtr_NJsonSchema_References_IJsonReferenceBase_set_ReferencePath_Private_Virtual_Final_New_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000271 RID: 625 RVA: 0x0000D58C File Offset: 0x0000B78C
		// (set) Token: 0x06000272 RID: 626 RVA: 0x0000D5E4 File Offset: 0x0000B7E4
		public unsafe virtual T Reference
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonReferenceBase<T>.NativeMethodInfoPtr_get_Reference_Public_Virtual_New_get_T_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1072695, RefRangeEnd = 1072696, XrefRangeStart = 1072691, XrefRangeEnd = 1072695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(T).IsValueType)
					{
						T t = value;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref value;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonReferenceBase<T>.NativeMethodInfoPtr_set_Reference_Public_Virtual_New_set_Void_T_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				}
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000273 RID: 627 RVA: 0x0000D688 File Offset: 0x0000B888
		public unsafe virtual IJsonReference NJsonSchema.References.IJsonReferenceBase.Reference
		{
			[CallerCount(40)]
			[CachedScanResults(RefRangeStart = 512309, RefRangeEnd = 512349, XrefRangeStart = 512309, XrefRangeEnd = 512349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReferenceBase<T>.NativeMethodInfoPtr_NJsonSchema_References_IJsonReferenceBase_get_Reference_Private_Virtual_Final_New_get_IJsonReference_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IJsonReference>(intPtr3) : null;
			}
		}

		// Token: 0x06000274 RID: 628 RVA: 0x0000D6E0 File Offset: 0x0000B8E0
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonReferenceBase()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonReferenceBase<T>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReferenceBase<T>.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0000D72C File Offset: 0x0000B92C
		// Note: this type is marked as 'beforefieldinit'.
		static JsonReferenceBase()
		{
			Il2CppClassPointerStore<JsonReferenceBase<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("NJsonSchema.dll", "NJsonSchema.References", "JsonReferenceBase`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonReferenceBase<T>>.NativeClassPtr);
			JsonReferenceBase<T>.NativeFieldInfoPtr__reference = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReferenceBase<T>>.NativeClassPtr, "_reference");
			JsonReferenceBase<T>.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReferenceBase<T>>.NativeClassPtr, "<DocumentPath>k__BackingField");
			JsonReferenceBase<T>.NativeFieldInfoPtr_field_Private_String_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReferenceBase<T>>.NativeClassPtr, "<NJsonSchema.References.IJsonReferenceBase.ReferencePath>k__BackingField");
			JsonReferenceBase<T>.NativeMethodInfoPtr_get_DocumentPath_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceBase<T>>.NativeClassPtr, 100663560);
			JsonReferenceBase<T>.NativeMethodInfoPtr_NJsonSchema_References_IJsonReferenceBase_get_ReferencePath_Private_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceBase<T>>.NativeClassPtr, 100663561);
			JsonReferenceBase<T>.NativeMethodInfoPtr_NJsonSchema_References_IJsonReferenceBase_set_ReferencePath_Private_Virtual_Final_New_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceBase<T>>.NativeClassPtr, 100663562);
			JsonReferenceBase<T>.NativeMethodInfoPtr_get_Reference_Public_Virtual_New_get_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceBase<T>>.NativeClassPtr, 100663563);
			JsonReferenceBase<T>.NativeMethodInfoPtr_set_Reference_Public_Virtual_New_set_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceBase<T>>.NativeClassPtr, 100663564);
			JsonReferenceBase<T>.NativeMethodInfoPtr_NJsonSchema_References_IJsonReferenceBase_get_Reference_Private_Virtual_Final_New_get_IJsonReference_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceBase<T>>.NativeClassPtr, 100663565);
			JsonReferenceBase<T>.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceBase<T>>.NativeClassPtr, 100663566);
		}

		// Token: 0x06000276 RID: 630 RVA: 0x00002344 File Offset: 0x00000544
		public JsonReferenceBase(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000277 RID: 631 RVA: 0x0000D860 File Offset: 0x0000BA60
		// (set) Token: 0x06000278 RID: 632 RVA: 0x0000D88C File Offset: 0x0000BA8C
		public unsafe T _reference
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceBase<T>.NativeFieldInfoPtr__reference);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, true, false);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceBase<T>.NativeFieldInfoPtr__reference);
				Type typeFromHandle = typeof(T);
				if (!typeFromHandle.IsValueType)
				{
					if (!string.Equals(typeFromHandle.FullName, "System.String"))
					{
						IntPtr intPtr4;
						IntPtr intPtr3 = (intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(value as Il2CppObjectBase));
						if (intPtr3 != 0)
						{
							intPtr4 = intPtr3;
							if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(intPtr3)))
							{
								IntPtr intPtr5 = intPtr3;
								cpblk(intPtr2, IL2CPP.il2cpp_object_unbox(intPtr3), IL2CPP.il2cpp_class_value_size(IL2CPP.il2cpp_object_get_class(intPtr5), (UIntPtr)0));
								return;
							}
						}
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, intPtr4);
					}
					else
					{
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, IL2CPP.ManagedStringToIl2Cpp(value as string));
					}
				}
				else
				{
					*intPtr2 = value;
				}
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000279 RID: 633 RVA: 0x0000D948 File Offset: 0x0000BB48
		// (set) Token: 0x0600027A RID: 634 RVA: 0x0000D971 File Offset: 0x0000BB71
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceBase<T>.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceBase<T>.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x0600027B RID: 635 RVA: 0x0000D998 File Offset: 0x0000BB98
		// (set) Token: 0x0600027C RID: 636 RVA: 0x0000D9C1 File Offset: 0x0000BBC1
		public unsafe string field_Private_String_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceBase<T>.NativeFieldInfoPtr_field_Private_String_1);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReferenceBase<T>.NativeFieldInfoPtr_field_Private_String_1), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040001A0 RID: 416
		private static readonly IntPtr NativeFieldInfoPtr__reference;

		// Token: 0x040001A1 RID: 417
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x040001A2 RID: 418
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_1;

		// Token: 0x040001A3 RID: 419
		private static readonly IntPtr NativeMethodInfoPtr_get_DocumentPath_Public_Virtual_Final_New_get_String_0;

		// Token: 0x040001A4 RID: 420
		private static readonly IntPtr NativeMethodInfoPtr_NJsonSchema_References_IJsonReferenceBase_get_ReferencePath_Private_Virtual_Final_New_get_String_0;

		// Token: 0x040001A5 RID: 421
		private static readonly IntPtr NativeMethodInfoPtr_NJsonSchema_References_IJsonReferenceBase_set_ReferencePath_Private_Virtual_Final_New_set_Void_String_0;

		// Token: 0x040001A6 RID: 422
		private static readonly IntPtr NativeMethodInfoPtr_get_Reference_Public_Virtual_New_get_T_0;

		// Token: 0x040001A7 RID: 423
		private static readonly IntPtr NativeMethodInfoPtr_set_Reference_Public_Virtual_New_set_Void_T_0;

		// Token: 0x040001A8 RID: 424
		private static readonly IntPtr NativeMethodInfoPtr_NJsonSchema_References_IJsonReferenceBase_get_Reference_Private_Virtual_Final_New_get_IJsonReference_0;

		// Token: 0x040001A9 RID: 425
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
